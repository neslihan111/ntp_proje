namespace SchoolAutomation.Entities.Models;

/// <summary>
/// Permission entity for permission definitions
/// </summary>
public class Permission
{
    public int PermissionId { get; set; }
    public string Key { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Module { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation properties
    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
