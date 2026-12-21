using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MusicStore.Domain.Common;

namespace MusicStore.Domain.Entities;

public class Product : BaseEntity
{
    public string Title { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public decimal? DiscountPrice { get; set; }

    public int Stock { get; set; }

    public List<string> ImageIds { get; set; } = new();

    [BsonRepresentation(BsonType.ObjectId)]
    public string CategoryId { get; set; } = string.Empty;


    // ویژگی‌های اختصاصی هر ساز یا لوازم جانبی (مثلاً جنس چوب، تعداد خرک، کوک یا نوع مضراب)
    [BsonDictionaryOptions(MongoDB.Bson.Serialization.Options.DictionaryRepresentation.Document)]
    public Dictionary<string, string> Attributes { get; set; } = new();

    public bool IsActive { get; set; } = true;
}