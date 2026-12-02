using System;
using System.Collections.Generic;
using System.Text;
using ZumenSearch.Domain.Enums.Rent.Parkings;

namespace ZumenSearch.Presentation.Features.Rent.Parkings.Models;

public sealed class PropertyPictureTypeLabel(PropertyPictureType key)
{
    private Dictionary<PropertyPictureType, string> PropertyPictureTypeDictionary
    {
        get;
    } = new Dictionary<PropertyPictureType, string>()
    {
                {PropertyPictureType.Unspecified, "未指定"},
                //{EnumParkingPictureType.Madori, "間取り図"},
                {PropertyPictureType.Gaikan, "外観"},
                //{EnumParkingPictureType.Situnai, "室内"},
                //{EnumParkingPictureType.LivingDining, "リビング・ダイニング"},
                //{EnumParkingPictureType.Bedroom, "寝室"},
                //{EnumParkingPictureType.Kitchen, "キッチン"},
                //{EnumParkingPictureType.Bathroom, "浴室"},
                //{EnumParkingPictureType.Restroom, "トイレ"},
                //{EnumParkingPictureType.Washroom, "洗面"},
                //{EnumParkingPictureType.StorageSpace, "収納"},
                //{EnumParkingPictureType.Appliance, "設備"},
                //{EnumParkingPictureType.Balcony, "バルコニー"},
                //{EnumParkingPictureType.FrontDoor, "玄関"},
                {PropertyPictureType.Entrance, "エントランス"},
                {PropertyPictureType.Neighborhood, "周辺"},
                {PropertyPictureType.Other, "その他"},
            };

    public string Label => PropertyPictureTypeDictionary[Key];

    public PropertyPictureType Key => key;
};
