using MusicStore.Domain.Common;
using MusicStore.Domain.Enums;

namespace MusicStore.Domain.Entities;

public class Order : BaseEntity
{
    // شناسه کاربری که سفارش را ثبت کرده
    public string UserId { get; set; } = string.Empty;

    // مبلغ کل سفارش
    public decimal TotalAmount { get; set; }

    // وضعیت سفارش
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    // آیتم‌های داخل سفارش
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}