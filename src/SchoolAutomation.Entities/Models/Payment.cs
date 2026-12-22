namespace SchoolAutomation.Entities.Models;

/// <summary>
/// Payment entity for fee payment records
/// </summary>
public class Payment
{
    public int PaymentId { get; set; }
    public int FeeId { get; set; }
    public decimal PaidAmount { get; set; }
    public DateTime PaidDate { get; set; }
    public string? PaymentType { get; set; } // Nakit, Kredi Kartı, Havale, EFT
    public string? ReceiptNumber { get; set; }
    public int? ReceivedBy { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation properties
    public virtual Fee Fee { get; set; } = null!;
    public virtual User? ReceivedByUser { get; set; }

    public string PaymentTypeText => PaymentType switch
    {
        "Cash" => "Nakit",
        "CreditCard" => "Kredi Kartı",
        "Transfer" => "Havale/EFT",
        _ => PaymentType ?? "-"
    };
}
