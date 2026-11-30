using Microsoft.UI.Xaml.Controls;
using ZumenSearch;
using ZumenSearch.Domain.Enums;
using ZumenSearch.Presentation.Services.Contracts;
using RD = ZumenSearch.Domain.Entities.Rent.Residentials;
using CD = ZumenSearch.Domain.Entities.Rent.Commercials.Listing;
using RE = ZumenSearch.Domain.Enums.Rent.Residentials;
using CE = ZumenSearch.Domain.Enums.Rent.Commercials;
using RV = ZumenSearch.Presentation.Features.Rent.Residentials.ViewModels;
using CV = ZumenSearch.Presentation.Features.Rent.Commercials.ViewModels;

namespace ZumenSearch.Tests;

[TestClass]
public sealed class EditorPopulationFallbackTests
{
    [TestMethod]
    public void ResidentialProperty_InvalidFacilityKeysUseDefaultsAndPopulationContinues()
    {
        var id = $"fallback-{Guid.NewGuid():N}";
        var directory = Path.Combine(App.PropertyBlobDataFolder, id);
        var property = new RD.Property(id, EntityStatus.Saved)
        {
            GasType = (RD.FacilityGasType)999,
            TapWaterType = RD.FacilityTapWaterType.Public,
            ParkingContractType = (RD.FacilityParkingContractType)999,
            MotorcycleParkingNotes = "after invalid keys"
        };
        try
        {
            using var editor = new RV.PropertyViewModel(property, false, new NavigationStub(), null!, null!, null!, null!, null!, null!, null!);
            Assert.AreEqual(RD.FacilityGasType.Unspecified, editor.SelectedGasType.Key);
            Assert.AreEqual(RD.FacilityTapWaterType.Public, editor.SelectedTapWaterType.Key);
            Assert.AreEqual(RD.FacilityParkingContractType.Optional, editor.SelectedParkingContractType.Key);
            Assert.AreEqual("after invalid keys", editor.MotorcycleParkingNotes);
            Assert.IsFalse(editor.IsInfoBarErrorOpen);
        }
        finally
        {
            if (Directory.Exists(directory)) Directory.Delete(directory);
        }
    }

    [TestMethod]
    public void ListingEditors_InvalidKeysUseFieldDefaultsAndPopulationContinues()
    {
        var id = $"fallback-{Guid.NewGuid():N}";
        var parentDirectory = Path.Combine(App.PropertyBlobDataFolder, id);
        var residentialDirectory = Path.Combine(parentDirectory, "residential");
        var commercialDirectory = Path.Combine(parentDirectory, "commercial");
        try
        {
            var residential = new RD.Listing("residential", EntityStatus.Saved, id, EntityStatus.Saved, false, "Building", string.Empty);
            residential.SetFloorPlanTypeLabel((RD.FloorPlanType)999);
            residential.SetManagementFeeUnitTypeLabel((RD.FeeUnitType)999);
            residential.SetSecurityDepositUnitTypeLabel(RD.FeeUnitType.Yen);
            residential.SetRemarks("residential remarks");
            using var residentialEditor = new RV.ListingViewModel(residential, false, new NavigationStub(), null!, null!, null!, null!);
            Assert.AreEqual(RD.FloorPlanType.Unspecified, residentialEditor.SelectedFloorPlanType.Key);
            Assert.AreEqual(RD.FeeUnitType.Yen, residentialEditor.SelectedManagementFeeUnit.Key);
            Assert.AreEqual(RD.FeeUnitType.Yen, residentialEditor.SelectedSecurityDepositUnit.Key);
            Assert.AreEqual("residential remarks", residentialEditor.Remarks);
            Assert.IsFalse(residentialEditor.IsInfoBarErrorOpen);

            var commercial = new CD.Listing("commercial", EntityStatus.Saved, id, EntityStatus.Saved, false, "Building", string.Empty);
            commercial.SetUseTypeLabel((CD.ListingUseType)999);
            commercial.SetRecontractFeeUnitTypeLabel((CD.ListingFeeUnitType)999);
            commercial.SetCurrentStatusTypeLabel(CD.ListingAvailabilityStatusType.Vacant);
            commercial.SetRemarks("commercial remarks");
            using var commercialEditor = new CV.ListingViewModel(commercial, false, new NavigationStub(), null!, null!, null!, null!);
            Assert.AreEqual(CD.ListingUseType.Unspecified, commercialEditor.SelectedUseType.Key);
            Assert.AreEqual(CD.ListingFeeUnitType.Yen, commercialEditor.SelectedRecontractFeeUnit.Key);
            Assert.AreEqual(CD.ListingAvailabilityStatusType.Vacant, commercialEditor.SelectedCurrentStatusType.Key);
            Assert.AreEqual("commercial remarks", commercialEditor.Remarks);
            Assert.IsFalse(commercialEditor.IsInfoBarErrorOpen);
        }
        finally
        {
            if (Directory.Exists(residentialDirectory)) Directory.Delete(residentialDirectory);
            if (Directory.Exists(commercialDirectory)) Directory.Delete(commercialDirectory);
            if (Directory.Exists(parentDirectory)) Directory.Delete(parentDirectory);
        }
    }

    [TestMethod]
    public void MediaEditors_InvalidTypesUseUnspecifiedAndValidTypesRemainUnchanged()
    {
        var rp = new RD.PropertyPicture("rp", "rp.jpg", EntityStatus.Saved) { PictureType = (RE.PropertyPictureType)999 };
        var rl = new RD.ListingPicture("rl", "rl.jpg", EntityStatus.Saved) { PictureType = (RE.ListingPictureType)999 };
        var rpdf = new RD.PropertyPdf("rpdf", "r.pdf", "r.png", EntityStatus.Saved) { PdfType = (RE.PropertyPdfType)999 };
        var rlpdf = new RD.ListingPdf("rlpdf", "rl.pdf", "rl.png", EntityStatus.Saved) { PdfType = (RE.ListingPdfType)999 };
        Assert.AreEqual(RE.PropertyPictureType.Unspecified, new RV.PropertyPictureViewModel(rp, null!).PictureType.Key);
        Assert.AreEqual(RE.ListingPictureType.Unspecified, new RV.ListingPictureViewModel(rl, null!).PictureType.Key);
        Assert.AreEqual(RE.PropertyPdfType.Unspecified, new RV.PropertyPdfViewModel(rpdf, null!).PdfType.Key);
        Assert.AreEqual(RE.ListingPdfType.Unspecified, new RV.ListingPdfViewModel(rlpdf, null!).PdfType.Key);
        Assert.AreEqual(RE.PropertyPictureType.Unspecified, rp.PictureType);
        Assert.AreEqual(RE.ListingPictureType.Unspecified, rl.PictureType);
        Assert.AreEqual(RE.PropertyPdfType.Unspecified, rpdf.PdfType);
        Assert.AreEqual(RE.ListingPdfType.Unspecified, rlpdf.PdfType);

        var cp = new ZumenSearch.Domain.Entities.Rent.Commercials.PropertyPicture("cp", "cp.jpg", EntityStatus.Saved) { PictureType = (CE.PropertyPictureType)999 };
        var cl = new CD.ListingPicture("cl", "cl.jpg", EntityStatus.Saved) { PictureType = (CE.ListingPictureType)999 };
        var cpdf = new ZumenSearch.Domain.Entities.Rent.Commercials.PropertyPdf("cpdf", "c.pdf", "c.png", EntityStatus.Saved) { PdfType = (CE.PropertyPdfType)999 };
        var clpdf = new CD.ListingPdf("clpdf", "cl.pdf", "cl.png", EntityStatus.Saved) { PdfType = (CE.ListingPdfType)999 };
        Assert.AreEqual(CE.PropertyPictureType.Unspecified, new CV.PropertyPictureViewModel(cp, null!).PictureType.Key);
        Assert.AreEqual(CE.ListingPictureType.Unspecified, new CV.ListingPictureViewModel(cl, null!).PictureType.Key);
        Assert.AreEqual(CE.PropertyPdfType.Unspecified, new CV.PropertyPdfViewModel(cpdf, null!).PdfType.Key);
        Assert.AreEqual(CE.ListingPdfType.Unspecified, new CV.ListingPdfViewModel(clpdf, null!).PdfType.Key);
        Assert.AreEqual(CE.PropertyPictureType.Unspecified, cp.PictureType);
        Assert.AreEqual(CE.ListingPictureType.Unspecified, cl.PictureType);
        Assert.AreEqual(CE.PropertyPdfType.Unspecified, cpdf.PdfType);
        Assert.AreEqual(CE.ListingPdfType.Unspecified, clpdf.PdfType);

        cp.PictureType = CE.PropertyPictureType.Exterior;
        clpdf.PdfType = CE.ListingPdfType.Architectural;
        Assert.AreEqual(CE.PropertyPictureType.Exterior, new CV.PropertyPictureViewModel(cp, null!).PictureType.Key);
        Assert.AreEqual(CE.ListingPdfType.Architectural, new CV.ListingPdfViewModel(clpdf, null!).PdfType.Key);
    }

    private sealed class NavigationStub : INavigationGenericService
    {
        public void Initialize(Frame frame, List<(string Tag, string Label, Type? Page)> pages) { }
        public Frame? GetFrame() => null;
        public bool NavigateTo(object? selectedPage, object? param) => true;
        public bool IsCurrentPageSameAs(object? selectedPage) => true;
    }
}
