namespace SchoolAutomation.Entities.Models;

/// <summary>
/// StudentParent entity for many-to-many relationship between students and parents
/// </summary>
public class StudentParent
{
    public int StudentParentId { get; set; }
    public int StudentId { get; set; }
    public int ParentId { get; set; }
    public string RelationType { get; set; } = string.Empty; // Anne, Baba, Vasi, Diger
    public bool IsPrimaryContact { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation properties
    public virtual Student Student { get; set; } = null!;
    public virtual Parent Parent { get; set; } = null!;
}
