using System;
using System.Collections.Generic;
using System.Text;
using ZumenSearch.Domain.Enums.Rent.Parkings;

namespace ZumenSearch.Presentation.Features.Rent.Parkings.Models;

public sealed class ListingPictureTypeLabel(ListingPictureType key)
{
    private Dictionary<ListingPictureType, string> ListingPictureTypeDictionary
    {
        get;
    } = new Dictionary<ListingPictureType, string>()
    {
                {ListingPictureType.Unspecified, "未指定"},
                        {ListingPictureType.ParkingSpace, "駐車スペース"},
                        {ListingPictureType.Entrance, "出入口"},
                        {ListingPictureType.Equipment, "設備"},
                        {ListingPictureType.Neighborhood, "周辺"},
                        {ListingPictureType.Other, "その他"},
            };

    public string Label => ListingPictureTypeDictionary[Key];

    public ListingPictureType Key => key;
};
