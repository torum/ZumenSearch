using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using ZumenSearch.Domain.Entities.Rent.Residentials;
using ZumenSearch.Domain.Enums.Rent.Residentials;
using ZumenSearch.Presentation.Features.Rent.Residentials.Models;

namespace ZumenSearch.Presentation.Features.Rent.Residentials.ViewModels;

public sealed partial class PropertyPdfViewModel : ObservableObject
{
    private readonly PropertyPdf _model;
    private PropertyPdfTypeLabel _pdfType;

    public PropertyPdfViewModel(PropertyPdf model, PropertyViewModel parentViewModel)
    {
        _model = model;
        ParentViewModel = parentViewModel;
        _pdfType = ResidentialPdfTypes.FirstOrDefault(item => item.Key == model.PdfType) ?? ResidentialPdfTypes[0];
        if (model.PdfType != _pdfType.Key) model.PdfType = _pdfType.Key;
    }

    public PropertyPdf Model => _model;
    public PropertyViewModel ParentViewModel { get; }
    public string Id => _model.Id;
    public string PdfFilename => _model.PdfFilename;
    public string ThumbnailFilename => _model.ThumbnailFilename;
    public bool IsModified => _model.IsModified;

    public string? ThumbImagePath
    {
        get
        {
            if (string.IsNullOrWhiteSpace(_model.BasePath) || string.IsNullOrWhiteSpace(ThumbnailFilename)) return null;
            var path = Path.Combine(_model.BasePath, ThumbnailFilename);
            return Path.Exists(path) ? path : null;
        }
    }

    public ObservableCollection<PropertyPdfTypeLabel> ResidentialPdfTypes { get; } =
    [
        new(PropertyPdfType.Unspecified),
        new(PropertyPdfType.Maisoku),
        new(PropertyPdfType.Architectural),
        new(PropertyPdfType.Toukibo),
        new(PropertyPdfType.Kouzu),
        new(PropertyPdfType.Other)
    ];

    public PropertyPdfTypeLabel PdfType
    {
        get => _pdfType;
        set
        {
            if (value is null || _pdfType == value) return;
            _model.PdfType = value.Key;
            SetProperty(ref _pdfType, value);
        }
    }

    public string Description
    {
        get => _model.Description;
        set => SetProperty(_model.Description, value ?? string.Empty, _model, static (pdf, description) => pdf.Description = description);
    }

    public bool IsMain
    {
        get => _model.IsMain;
        set => SetProperty(_model.IsMain, value, _model, static (pdf, isMain) => pdf.IsMain = isMain);
    }
}
