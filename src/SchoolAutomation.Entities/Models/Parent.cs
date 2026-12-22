namespace SchoolAutomation.Entities.Models;

/// <summary>
/// Parent entity representing a student's parent/guardian
/// </summary>
public class Parent
{
    public int ParentId { get; set; }
    public string? TcNo { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Phone2 { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? Occupation { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public virtual ICollection<StudentParent> StudentParents { get; set; } = new List<StudentParent>();

    // Computed properties
    public string FullName => $"{Name} {Surname}";
}
