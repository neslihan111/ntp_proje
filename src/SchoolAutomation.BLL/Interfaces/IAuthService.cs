using SchoolAutomation.Entities.DTOs;
using SchoolAutomation.Entities.Models;

namespace SchoolAutomation.BLL.Interfaces;

/// <summary>
/// Authentication service interface
/// </summary>
public interface IAuthService
{
    Task<LoginResultDto> LoginAsync(LoginDto loginDto);
    Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
    Task<(bool Success, string Message)> ChangePasswordAsync(int userId, string newPassword);
    Task<UserDto?> GetUserByIdAsync(int userId);
    Task<bool> HasPermissionAsync(int userId, string permissionKey);
    Task<IEnumerable<string>> GetUserPermissionsAsync(int userId);
    string HashPassword(string password);
    bool VerifyPassword(string password, string passwordHash);
}
