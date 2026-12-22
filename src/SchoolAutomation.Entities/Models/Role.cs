namespace SchoolAutomation.Entities.Models;

/// <summary>
/// Role entity for user roles
/// </summary>
public class Role
{
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public virtual ICollection<User> Users { get; set; } = new List<User>();
    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();

    // Helper
    public string RoleNameTr => RoleName switch
    {
        "Admin" => "Yönetici",
        "Secretary" => "Sekreter",
        "Teacher" => "Öğretmen",
        _ => RoleName
    };
}
