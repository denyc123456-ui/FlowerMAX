// =============================================
// FlowerMAX.DataModels - Data Models
// Моделі даних для курсового проекту
// =============================================

using System;
using System.Collections.Generic;

namespace FlowerMAX.DataModels
{
    // =============================================
    // ДОВІДНИКОВІ МОДЕЛІ
    // =============================================

    public class Category
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class Color
    {
        public int ColorID { get; set; }
        public string ColorName { get; set; }
        public string HexCode { get; set; }
        public bool IsActive { get; set; }
    }

    public class Size
    {
        public int SizeID { get; set; }
        public string SizeName { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
    }

    public class Print
    {
        public int PrintID { get; set; }
        public string PrintName { get; set; }
        public string Description { get; set; }
        public string DesignFile { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // =============================================
    // ТОВАРНІ МОДЕЛІ
    // =============================================

    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public decimal BasePrice { get; set; }
        public string SKU { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class ProductItem
    {
        public int ProductItemID { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int ColorID { get; set; }
        public string ColorName { get; set; }
        public int SizeID { get; set; }
        public string SizeName { get; set; }
        public int PrintID { get; set; }
        public string PrintName { get; set; }
        public string CategoryName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int ReservedQuantity { get; set; }
        public int AvailableQuantity { get; set; }
        public string SKU { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    // =============================================
    // КЛІЄНТИ
    // =============================================

    public class Client
    {
        public int ClientID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public DateTime RegistrationDate { get; set; }
        public bool IsActive { get; set; }

        // Обчислювана властивість
        public string FullName => $"{FirstName} {LastName}";
    }

    // =============================================
    // ЗАМОВЛЕННЯ
    // =============================================

    public class Order
    {
        public int OrderID { get; set; }
        public string OrderNumber { get; set; }
        public int ClientID { get; set; }
        public string ClientName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string DeliveryAddress { get; set; }
        public string DeliveryCity { get; set; }
        public string DeliveryPostalCode { get; set; }
        public string Status { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Деталі замовлення (заповнюються окремо)
        public List<OrderDetail> Details { get; set; }
    }

    public class OrderDetail
    {
        public int OrderDetailID { get; set; }
        public int OrderID { get; set; }
        public int ProductItemID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Subtotal { get; set; }
        public DateTime CreatedAt { get; set; }

        // Додаткові дані про товар
        public string ProductName { get; set; }
        public string ColorName { get; set; }
        public string SizeName { get; set; }
        public string PrintName { get; set; }
    }

    // =============================================
    // REQUEST MODELS (DTO для SP)
    // =============================================

    public class CreateOrderRequest
    {
        public int ClientID { get; set; }
        public string DeliveryAddress { get; set; }
        public string DeliveryCity { get; set; }
        public string DeliveryPostalCode { get; set; }
        public string PaymentMethod { get; set; }
        public string Notes { get; set; }
    }

    public class AddOrderItemRequest
    {
        public int OrderID { get; set; }
        public int ProductItemID { get; set; }
        public int Quantity { get; set; }
    }

    public class UpdateOrderStatusRequest
    {
        public int OrderID { get; set; }
        public string NewStatus { get; set; }
        public string Notes { get; set; }
    }

    public class AddInventoryRequest
    {
        public int ProductItemID { get; set; }
        public int QuantityToAdd { get; set; }
        public string Notes { get; set; }
        public string ChangedBy { get; set; }
    }

    // =============================================
    // ІСТОРІЯ ЗАЛИШКІВ
    // =============================================

    public class InventoryHistory
    {
        public int HistoryID { get; set; }
        public int ProductItemID { get; set; }
        public string ChangeType { get; set; }
        public int QuantityBefore { get; set; }
        public int QuantityChange { get; set; }
        public int QuantityAfter { get; set; }
        public int? RelatedOrderID { get; set; }
        public string Notes { get; set; }
        public string ChangedBy { get; set; }
        public DateTime ChangedAt { get; set; }
    }

    // =============================================
    // КОНСТАНТИ ДЛЯ СТАТУСІВ
    // =============================================

    public static class OrderStatuses
    {
        public const string New = "New";
        public const string Confirmed = "Confirmed";
        public const string Packing = "Packing";
        public const string Shipping = "Shipping";
        public const string Delivered = "Delivered";
        public const string Cancelled = "Cancelled";
        public const string Returned = "Returned";

        public static string[] All => new[]
        {
            New, Confirmed, Packing, Shipping,
            Delivered, Cancelled, Returned
        };
    }

    public static class PaymentStatuses
    {
        public const string Pending = "Pending";
        public const string Paid = "Paid";
        public const string Refunded = "Refunded";
        public const string Failed = "Failed";

        public static string[] All => new[] { Pending, Paid, Refunded, Failed };
    }

    public static class InventoryChangeTypes
    {
        public const string Receipt = "Receipt";
        public const string Sale = "Sale";
        public const string Return = "Return";
        public const string Adjustment = "Adjustment";
        public const string Reservation = "Reservation";
        public const string Release = "Release";

        public static string[] All => new[]
        {
            Receipt, Sale, Return, Adjustment, Reservation, Release
        };
    }
}