namespace FlowerShop.Models;
public static class OrderStatusExtensions
{
    public static string ToUkrainian(this OrderStatus status) => status switch
    {
        OrderStatus.New => "Нове",
        OrderStatus.InProgress => "У роботі",
        OrderStatus.Delivered => "Виконане",
        OrderStatus.Cancelled => "Скасоване",
        _ => status.ToString()
    };

    public static string ToColor(this OrderStatus status) => status switch
    {
        OrderStatus.New => "is-info",
        OrderStatus.InProgress => "is-warning",
        OrderStatus.Delivered => "is-success",
        OrderStatus.Cancelled => "is-danger",
        _ => ""
    };
}