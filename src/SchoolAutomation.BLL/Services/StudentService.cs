using Microsoft.EntityFrameworkCore;
using SchoolAutomation.BLL.Interfaces;
using SchoolAutomation.DAL.Repositories;
using SchoolAutomation.Entities.DTOs;
using SchoolAutomation.Entities.Models;

namespace SchoolAutomation.BLL.Services;

/// <summary>
/// Student service implementation
/// </summary>
public class StudentService : IStudentService
{
    private readonly IUnitOfWork _unitOfWork;

    public StudentService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<StudentDto>> GetAllStudentsAsync()
    {
        var students = await _unitOfWork.Students.Query()
            .Include(s => s.Class)
            .Include(s => s.Fees)
            .Include(s => s.Attendances)
            .OrderBy(s => s.Surname)
            .ThenBy(s => s.Name)
            .ToListAsync();

        return students.Select(MapToDto);
    }

    public async Task<IEnumerable<StudentDto>> GetStudentsByClassAsync(int classId)
    {
        var students = await _unitOfWork.Students.Query()
            .Include(s => s.Class)
            .Include(s => s.Fees)
            .Include(s => s.Attendances)
            .Where(s => s.ClassId == classId)
            .OrderBy(s => s.Surname)
            .ThenBy(s => s.Name)
            .ToListAsync();

        return students.Select(MapToDto);
    }

    public async Task<StudentDto?> GetStudentByIdAsync(int id)
    {
        var student = await _unitOfWork.Students.Query()
            .Include(s => s.Class)
            .Include(s => s.Fees)
            .Include(s => s.Attendances)
            .FirstOrDefaultAsync(s => s.StudentId == id);

        return student == null ? null : MapToDto(student);
    }

    public async Task<Student?> GetStudentEntityByIdAsync(int id)
    {
        return await _unitOfWork.Students.Query()
            .Include(s => s.Class)
            .Include(s => s.StudentParents)
                .ThenInclude(sp => sp.Parent)
            .Include(s => s.Fees)
                .ThenInclude(f => f.Payments)
            .Include(s => s.Attendances)
            .Include(s => s.Grades)
                .ThenInclude(g => g.Exam)
                    .ThenInclude(e => e.Course)
            .FirstOrDefaultAsync(s => s.StudentId == id);
    }

    public async Task<StudentSummaryDto?> GetStudentSummaryAsync(int id)
    {
        var student = await _unitOfWork.Students.Query()
            .Include(s => s.Class)
            .Include(s => s.Fees)
            .Include(s => s.Attendances)
            .FirstOrDefaultAsync(s => s.StudentId == id);

        if (student == null) return null;

        var totalDebt = student.Fees.Sum(f => f.Amount - f.Payments.Sum(p => p.PaidAmount));
        var absenceCount = student.Attendances.Count(a => !a.IsPresent);

        return new StudentSummaryDto
        {
            StudentId = student.StudentId,
            FullName = student.FullName,
            ClassName = student.Class?.Name,
            Status = student.Status,
            AbsenceCount = absenceCount,
            TotalDebt = totalDebt
        };
    }

    public async Task<IEnumerable<StudentDto>> SearchStudentsAsync(string searchTerm, int? classId = null, string? status = null)
    {
        var query = _unitOfWork.Students.Query()
            .Include(s => s.Class)
            .Include(s => s.Fees)
            .Include(s => s.Attendances)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            searchTerm = searchTerm.ToLower();
            query = query.Where(s => 
                s.Name.ToLower().Contains(searchTerm) ||
                s.Surname.ToLower().Contains(searchTerm) ||
                s.TcNo.Contains(searchTerm) ||
                (s.StudentNumber != null && s.StudentNumber.Contains(searchTerm)));
        }

        if (classId.HasValue)
        {
            query = query.Where(s => s.ClassId == classId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(s => s.Status == status);
        }

        var students = await query
            .OrderBy(s => s.Surname)
            .ThenBy(s => s.Name)
            .ToListAsync();

        return students.Select(MapToDto);
    }

    public async Task<(bool Success, string Message, int? StudentId)> CreateStudentAsync(StudentCreateDto dto, int? createdBy = null)
    {
        // Validate TC No uniqueness
        if (await IsTcNoExistsAsync(dto.TcNo))
        {
            return (false, "Bu TC Kimlik Numarası zaten kayıtlı.", null);
        }

        // Check class capacity
        if (dto.ClassId.HasValue)
        {
            var classEntity = await _unitOfWork.Classes.GetByIdAsync(dto.ClassId.Value);
            if (classEntity != null)
            {
                var currentCount = await GetStudentCountByClassAsync(dto.ClassId.Value);
                if (currentCount >= classEntity.Capacity)
                {
                    return (false, "Seçilen sınıfın kapasitesi dolu.", null);
                }
            }
        }

        var student = new Student
        {
            TcNo = dto.TcNo,
            StudentNumber = dto.StudentNumber,
            Name = dto.Name,
            Surname = dto.Surname,
            BirthDate = dto.BirthDate,
            Gender = dto.Gender,
            Phone = dto.Phone,
            Email = dto.Email,
            Address = dto.Address,
            ClassId = dto.ClassId,
            Status = dto.Status,
            EnrollmentDate = dto.EnrollmentDate ?? DateTime.Today,
            PhotoPath = dto.PhotoPath,
            Notes = dto.Notes,
            CreatedAt = DateTime.Now
        };

        await _unitOfWork.Students.AddAsync(student);
        await _unitOfWork.SaveChangesAsync();

        return (true, "Öğrenci başarıyla kaydedildi.", student.StudentId);
    }

    public async Task<(bool Success, string Message)> UpdateStudentAsync(int id, StudentCreateDto dto)
    {
        var student = await _unitOfWork.Students.GetByIdAsync(id);
        if (student == null)
        {
            return (false, "Öğrenci bulunamadı.");
        }

        // Validate TC No uniqueness (excluding current student)
        if (await IsTcNoExistsAsync(dto.TcNo, id))
        {
            return (false, "Bu TC Kimlik Numarası başka bir öğrenciye ait.");
        }

        // Check class capacity if class changed
        if (dto.ClassId.HasValue && dto.ClassId != student.ClassId)
        {
            var classEntity = await _unitOfWork.Classes.GetByIdAsync(dto.ClassId.Value);
            if (classEntity != null)
            {
                var currentCount = await GetStudentCountByClassAsync(dto.ClassId.Value);
                if (currentCount >= classEntity.Capacity)
                {
                    return (false, "Seçilen sınıfın kapasitesi dolu.");
                }
            }
        }

        student.TcNo = dto.TcNo;
        student.StudentNumber = dto.StudentNumber;
        student.Name = dto.Name;
        student.Surname = dto.Surname;
        student.BirthDate = dto.BirthDate;
        student.Gender = dto.Gender;
        student.Phone = dto.Phone;
        student.Email = dto.Email;
        student.Address = dto.Address;
        student.ClassId = dto.ClassId;
        student.Status = dto.Status;
        student.EnrollmentDate = dto.EnrollmentDate;
        student.PhotoPath = dto.PhotoPath;
        student.Notes = dto.Notes;
        student.UpdatedAt = DateTime.Now;

        _unitOfWork.Students.Update(student);
        await _unitOfWork.SaveChangesAsync();

        return (true, "Öğrenci bilgileri güncellendi.");
    }

    public async Task<(bool Success, string Message)> DeleteStudentAsync(int id)
    {
        var student = await _unitOfWork.Students.GetByIdAsync(id);
        if (student == null)
        {
            return (false, "Öğrenci bulunamadı.");
        }

        _unitOfWork.Students.Remove(student);
        await _unitOfWork.SaveChangesAsync();

        return (true, "Öğrenci kaydı silindi.");
    }

    public async Task<bool> IsTcNoExistsAsync(string tcNo, int? excludeId = null)
    {
        return await _unitOfWork.Students.AnyAsync(s => 
            s.TcNo == tcNo && (!excludeId.HasValue || s.StudentId != excludeId.Value));
    }

    public async Task<int> GetStudentCountByClassAsync(int classId)
    {
        return await _unitOfWork.Students.CountAsync(s => s.ClassId == classId);
    }

    private StudentDto MapToDto(Student student)
    {
        var totalDebt = student.Fees?.Sum(f => f.Amount - (f.Payments?.Sum(p => p.PaidAmount) ?? 0)) ?? 0;
        var absenceCount = student.Attendances?.Count(a => !a.IsPresent) ?? 0;
        var averageGrade = student.Grades?.Any() == true 
            ? student.Grades.Where(g => g.Score.HasValue).Average(g => g.Score!.Value) 
            : 0;

        return new StudentDto
        {
            StudentId = student.StudentId,
            TcNo = student.TcNo,
            StudentNumber = student.StudentNumber,
            Name = student.Name,
            Surname = student.Surname,
            BirthDate = student.BirthDate,
            Gender = student.Gender,
            Phone = student.Phone,
            Email = student.Email,
            Address = student.Address,
            ClassId = student.ClassId,
            ClassName = student.Class?.Name,
            Status = student.Status,
            EnrollmentDate = student.EnrollmentDate,
            PhotoPath = student.PhotoPath,
            AbsenceCount = absenceCount,
            TotalDebt = totalDebt,
            AverageGrade = (decimal)averageGrade
        };
    }
}
