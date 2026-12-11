namespace BookstoreManagementSystem.Models;

public sealed class PagedResult<T>
{
    public List<T> Items { get; init; } = new();
    public int TotalCount { get; init; }
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalPages => PageSize <= 0 ? 1 : Math.Max(1, (int)Math.Ceiling((double)TotalCount / PageSize));
}

public sealed class UserSession
{
    public int UserId { get; init; }
    public string Username { get; init; } = string.Empty;
    public int RoleId { get; init; }
    public string RoleName { get; init; } = string.Empty;
    public int? StaffId { get; init; }
    public string FullName { get; init; } = string.Empty;
}

public sealed class RoleItem
{
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public sealed class StaffMember
{
    public int StaffId { get; set; }
    public string StaffCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Gender { get; set; } = "Nữ";
    public DateTime? DateOfBirth { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string Position { get; set; } = string.Empty;
    public DateTime HireDate { get; set; } = DateTime.Today;
    public bool IsActive { get; set; } = true;
}

public sealed class UserAccount
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public int? StaffId { get; set; }
    public string? StaffName { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }
    public DateTime CreatedAt { get; set; }
}

public sealed class Category
{
    public int CategoryId { get; set; }
    public string CategoryCode { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int BookCount { get; set; }
}

public sealed class Book
{
    public int BookId { get; set; }
    public string BookCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? ISBN { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int PublishYear { get; set; } = DateTime.Today.Year;
    public string Language { get; set; } = "Tiếng Việt";
    public decimal Price { get; set; }
    public int TotalCopies { get; set; } = 1;
    public int AvailableCopies { get; set; } = 1;
    public string? ShelfLocation { get; set; }
    public string? Description { get; set; }
    public string? ImagePath { get; set; }
    public string Status { get; set; } = "Còn sách";
}

public sealed class Customer
{
    public int CustomerId { get; set; }
    public string CustomerCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Gender { get; set; } = "Nam";
    public DateTime? DateOfBirth { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Address { get; set; }
    public int Points { get; set; }
    public decimal TotalSpent { get; set; }
    public string MembershipTier { get; set; } = "Đồng"; // Đồng, Bạc, Vàng, Kim cương
    public DateTime JoinDate { get; set; } = DateTime.Today;
    public string Status { get; set; } = "Đang hoạt động";
    public string CardStatus { get; set; } = "ACTIVE"; // ACTIVE, LOCKED
    public DateTime? CardIssuedAt { get; set; }
    public string? Notes { get; set; }
    public int OrderCount { get; set; }
}

public sealed class SalesCartItem
{
    public int BookId { get; set; }
    public string BookCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; } = 1;
    public decimal TotalPrice => UnitPrice * Quantity;
}

public sealed class OrderSummary
{
    public int OrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public int? CustomerId { get; set; }
    public string CustomerCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalAmount { get; set; }
    public int PointsEarned { get; set; }
    public int PointsUsed { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? PaymentMethod { get; set; }
    public string PaymentStatus { get; set; } = "PAID";
    public decimal AmountReceived { get; set; }
    public decimal ChangeAmount { get; set; }
    public string? TransactionReference { get; set; }
    public DateTime? PaymentDate { get; set; }
    public int TotalItems { get; set; }
    public string? Notes { get; set; }
}

public sealed class OrderDetailItem
{
    public int OrderDetailId { get; set; }
    public int OrderId { get; set; }
    public int BookId { get; set; }
    public string BookCode { get; set; } = string.Empty;
    public string BookTitle { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }
}

public sealed class CustomerCareNote
{
    public int CareNoteId { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string StaffName { get; set; } = string.Empty;
    public string ContactType { get; set; } = "Ghi chú";
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public sealed class SystemSettingsModel
{
    public string StoreName { get; set; } = "Nhà sách Pastel Books";
    public string StoreAddress { get; set; } = "45 Nguyễn Huệ, Quận 1, TP. Hồ Chí Minh";
    public string StorePhone { get; set; } = "(028) 3899 9999";
    public string StoreEmail { get; set; } = "contact@pastelbooks.vn";
    public decimal PointEarnRate { get; set; } = 10000m; // 10,000đ = 1 điểm
    public decimal PointRedeemValue { get; set; } = 1000m; // 1 điểm = 1,000đ giảm giá
    public int TierBronzeMinPoints { get; set; } = 0;
    public int TierSilverMinPoints { get; set; } = 500;
    public int TierGoldMinPoints { get; set; } = 1000;
    public int TierDiamondMinPoints { get; set; } = 2000;
    public string BankName { get; set; } = string.Empty;
    public string BankBin { get; set; } = string.Empty;
    public string BankAccountNumber { get; set; } = string.Empty;
    public string BankAccountHolder { get; set; } = string.Empty;
    public string BankTransferTemplate { get; set; } = "THANHTOAN {OrderCode}";
}

public sealed class DashboardStats
{
    public int TotalBookTitles { get; set; }
    public int TotalBookCopies { get; set; }
    public int AvailableCopies { get; set; }
    public int TotalCustomers { get; set; }
    public int OrdersTodayCount { get; set; }
    public decimal RevenueToday { get; set; }
    public decimal RevenueMonth { get; set; }
    public decimal TotalRevenue { get; set; }
}

public sealed class ChartPoint
{
    public string Label { get; set; } = string.Empty;
    public decimal Value { get; set; }
}
