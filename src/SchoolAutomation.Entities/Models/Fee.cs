namespace SchoolAutomation.Entities.Models;

/// <summary>
/// Fee entity for student fee/tuition records
/// </summary>
public class Fee
{
    public int FeeId { get; set; }
    public int StudentId { get; set; }
    public string Period { get; set; } = string.Empty; // 2024-2025 Güz, Ocak 2025, vb.
    public string? FeeType { get; set; } // Ogretim, Yemek, Servis, Diger
    public decimal Amount { get; set; }
    public DateTime DueDate { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, PartiallyPaid, Paid, Overdue
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public virtual Student Student { get; set; } = null!;
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    // Computed properties
    public decimal TotalPaid => Payments?.Sum(p => p.PaidAmount) ?? 0;
    public decimal RemainingAmount => Amount - TotalPaid;
    public bool IsPaid => RemainingAmount <= 0;

    public string StatusText => Status switch
    {
        "Pending" => "Beklemede",
        "PartiallyPaid" => "Kısmi Ödendi",
        "Paid" => "Ödendi",
        "Overdue" => "Gecikmiş",
        _ => Status
    };
}
