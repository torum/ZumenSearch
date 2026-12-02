using Microsoft.Data.Sqlite;
using ZumenSearch.Application.SearchResults;
using ZumenSearch.Domain.Entities.Person;
using ZumenSearch.Domain.Enums;
using ZumenSearch.Infrastructure.DataAccess;

namespace ZumenSearch.Tests;

[TestClass]
public sealed class RentLessorSearchTests
{
    [TestMethod]
    public void Search_FiltersBothPersonKindsAndPreservesKeywordSelection()
    {
        var databasePath = Path.Combine(Path.GetTempPath(), $"ZumenSearch.Tests-{Guid.NewGuid():N}.db");
        Assert.IsFalse(File.Exists(databasePath));

        try
        {
            using var dataAccess = new DataAccessService();
            var initialized = dataAccess.InitializeDatabase(databasePath);
            Assert.IsFalse(initialized.IsError, initialized.Error.FullDump);

            var natural = new PersonNatural("natural", EntityStatus.New)
            {
                NameLast = "山田",
                NameFirst = "太郎",
                PhoneNumber = "03-1111",
                MobilePhoneNumber = "090-2222",
                PostalCode = "123-4567",
                Address = "東京都千代田区",
                Remarks = "個人備考"
            };
            var legal = new PersonLegal("legal", EntityStatus.New)
            {
                NameCompany = "青空不動産",
                NameCompanyType = "株式会社",
                PhoneNumber = "06-3333",
                ContactName = "佐藤",
                PostalCode = "555-1234",
                Address = "大阪府大阪市",
                Remarks = "法人備考"
            };
            var special = new PersonNatural("special", EntityStatus.New) { NameLast = "O'Brien_100%" };
            Assert.IsFalse(dataAccess.UpsertRentLessor(natural).IsError);
            Assert.IsFalse(dataAccess.UpsertRentLessor(legal).IsError);
            Assert.IsFalse(dataAccess.UpsertRentLessor(special).IsError);

            AssertSearch(dataAccess, new(), "natural", "legal", "special");
            AssertSearch(dataAccess, new() { Keyword = "*" }, "natural", "legal", "special");
            AssertSearch(dataAccess, new() { PersonKind = PersonKindType.Natural }, "natural", "special");
            AssertSearch(dataAccess, new() { PersonKind = PersonKindType.Legal }, "legal");
            AssertSearch(dataAccess, new() { PersonKind = PersonKindType.Natural, NameLast = "山田", NameFirst = "太郎", MobilePhoneNumber = "090", NameCompany = "ignored" }, "natural");
            AssertSearch(dataAccess, new() { PersonKind = PersonKindType.Legal, NameCompany = "青空", NameCompanyType = "株式会社", ContactName = "佐藤", NameLast = "ignored" }, "legal");
            AssertSearch(dataAccess, new() { PersonKind = PersonKindType.Natural, NameLast = "山田", NameFirst = "wrong" });
            AssertSearch(dataAccess, new() { PersonKind = PersonKindType.Natural, MobilePhoneNumber = "wrong" });
            AssertSearch(dataAccess, new() { PersonKind = PersonKindType.Legal, NameCompany = "wrong" });
            AssertSearch(dataAccess, new() { PersonKind = PersonKindType.Legal, NameCompanyType = "wrong" });
            AssertSearch(dataAccess, new() { PersonKind = PersonKindType.Legal, NameCompany = "青空", ContactName = "wrong" });
            AssertSearch(dataAccess, new() { NameLast = "ignored", NameCompany = "ignored" }, "natural", "legal", "special");
            AssertSearch(dataAccess, new() { PhoneNumber = "03-1111", PostalCode = "123-4567", Address = "千代田", Remarks = "個人備考" }, "natural");
            AssertSearch(dataAccess, new() { PhoneNumber = "wrong" });
            AssertSearch(dataAccess, new() { PostalCode = "wrong" });
            AssertSearch(dataAccess, new() { Remarks = "wrong" });
            AssertSearch(dataAccess, new() { PhoneNumber = "03-1111", Address = "大阪" });
            AssertSearch(dataAccess, new() { Keyword = "佐藤" }, "legal");
            AssertSearch(dataAccess, new() { Keyword = "090-2222" }, "natural");
            AssertSearch(dataAccess, new() { Keyword = "大阪" }, "legal");
            AssertSearch(dataAccess, new() { PersonKind = PersonKindType.Natural, NameLast = "O'Brien_100%" }, "special");
            AssertSearch(dataAccess, new() { PersonKind = PersonKindType.Natural, NameLast = "%" }, "special");
            AssertSearch(dataAccess, new() { Keyword = "' OR 1=1 --" });

            var nameSearch = dataAccess.SelectRentLessorsByKeyword("山田太郎");
            Assert.IsFalse(nameSearch.IsError, nameSearch.Error.FullDump);
            CollectionAssert.AreEquivalent(new[] { "natural" }, nameSearch.PersonSearchResult.Select(item => item.Id).ToArray());
            var quoteSearch = dataAccess.SelectRentLessorsByKeyword("O'Brien");
            Assert.IsFalse(quoteSearch.IsError, quoteSearch.Error.FullDump);
            CollectionAssert.AreEquivalent(new[] { "special" }, quoteSearch.PersonSearchResult.Select(item => item.Id).ToArray());
            var all = dataAccess.SelectRentLessorsByKeyword("*");
            Assert.IsFalse(all.IsError, all.Error.FullDump);
            CollectionAssert.AreEquivalent(new[] { "natural", "legal", "special" }, all.PersonSearchResult.Select(item => item.Id).ToArray());
        }
        finally
        {
            var builder = new SqliteConnectionStringBuilder { DataSource = databasePath, ForeignKeys = true };
            using var connection = new SqliteConnection(builder.ConnectionString);
            SqliteConnection.ClearPool(connection);
            File.Delete(databasePath);
        }
    }

    private static void AssertSearch(DataAccessService dataAccess, RentLessorSearchCriteria criteria, params string[] expectedIds)
    {
        var result = dataAccess.SelectRentLessors(criteria);
        Assert.IsFalse(result.IsError, result.Error.FullDump);
        CollectionAssert.AreEquivalent(expectedIds, result.PersonSearchResult.Select(item => item.Id).ToArray());
    }
}
