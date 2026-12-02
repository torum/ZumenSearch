namespace ZumenSearch.Tests;

[TestClass]
public sealed class TestBlobDirectoryTests
{
    [TestMethod]
    public void Dispose_RemovesOwnedNestedFilesWithoutTouchingOtherDirectories()
    {
        using var other = new TestBlobDirectory();
        using var owned = new TestBlobDirectory();
        var nested = Path.Combine(owned.Path, "listing");
        Directory.CreateDirectory(nested);
        Directory.CreateDirectory(other.Path);
        File.WriteAllText(Path.Combine(nested, "picture.jpg"), "test media");
        var otherFile = Path.Combine(other.Path, "untouched.txt");
        File.WriteAllText(otherFile, "other test data");

        Assert.AreNotEqual(other.Id, owned.Id);
        owned.Dispose();

        Assert.IsFalse(Directory.Exists(owned.Path));
        Assert.AreEqual("other test data", File.ReadAllText(otherFile));
    }
}
