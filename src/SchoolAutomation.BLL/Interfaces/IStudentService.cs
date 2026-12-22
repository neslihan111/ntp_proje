using SchoolAutomation.Entities.DTOs;
using SchoolAutomation.Entities.Models;

namespace SchoolAutomation.BLL.Interfaces;

/// <summary>
/// Student service interface
/// </summary>
public interface IStudentService
{
    Task<IEnumerable<StudentDto>> GetAllStudentsAsync();
    Task<IEnumerable<StudentDto>> GetStudentsByClassAsync(int classId);
    Task<StudentDto?> GetStudentByIdAsync(int id);
    Task<Student?> GetStudentEntityByIdAsync(int id);
    Task<StudentSummaryDto?> GetStudentSummaryAsync(int id);
    Task<IEnumerable<StudentDto>> SearchStudentsAsync(string searchTerm, int? classId = null, string? status = null);
    Task<(bool Success, string Message, int? StudentId)> CreateStudentAsync(StudentCreateDto dto, int? createdBy = null);
    Task<(bool Success, string Message)> UpdateStudentAsync(int id, StudentCreateDto dto);
    Task<(bool Success, string Message)> DeleteStudentAsync(int id);
    Task<bool> IsTcNoExistsAsync(string tcNo, int? excludeId = null);
    Task<int> GetStudentCountByClassAsync(int classId);
}
