using MusicStore.Domain.Common;

namespace MusicStore.Domain.Entities;

public class OrderItem : BaseEntity
{
    // شناسه سفارش
    public int OrderId { get; set; }

    // ارتباط با سفارش
    public Order Order { get; set; } = null!;

    // شناسه دوره
    public int CourseId { get; set; }

    // ارتباط با دوره
    public Course Course { get; set; } = null!;

    // قیمت دوره هنگام خرید
    public decimal Price { get; set; }
}