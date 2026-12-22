using Microsoft.EntityFrameworkCore;
using SchoolAutomation.BLL.Interfaces;
using SchoolAutomation.DAL.Repositories;
using SchoolAutomation.Entities.DTOs;
using SchoolAutomation.Entities.Models;

namespace SchoolAutomation.BLL.Services;

/// <summary>
/// Attendance service implementation
/// </summary>
public class AttendanceService : IAttendanceService
{
    private readonly IUnitOfWork _unitOfWork;

    public AttendanceService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<Attendance>> GetAttendanceByDateAsync(DateTime date)
    {
        return await _unitOfWork.Attendances.Query()
            .Include(a => a.Student)
                .ThenInclude(s => s.Class)
            .Where(a => a.Date.Date == date.Date)
            .OrderBy(a => a.Student.Class!.Name)
            .ThenBy(a => a.Student.Surname)
            .ToListAsync();
    }

    public async Task<IEnumerable<Attendance>> GetAttendanceByStudentAsync(int studentId, DateTime? startDate = null, DateTime? endDate = null)
    {
        var query = _unitOfWork.Attendances.Query()
            .Include(a => a.Student)
            .Where(a => a.StudentId == studentId);

        if (startDate.HasValue)
            query = query.Where(a => a.Date >= startDate.Value.Date);

        if (endDate.HasValue)
            query = query.Where(a => a.Date <= endDate.Value.Date);

        return await query.OrderByDescending(a => a.Date).ToListAsync();
    }

    public async Task<IEnumerable<Attendance>> GetAttendanceByClassAsync(int classId, DateTime date)
    {
        return await _unitOfWork.Attendances.Query()
            .Include(a => a.Student)
            .Where(a => a.Student.ClassId == classId && a.Date.Date == date.Date)
            .OrderBy(a => a.Student.Surname)
            .ThenBy(a => a.Student.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<AttendanceEntryDto>> GetAttendanceByClassAsync(int classId, DateTime date, bool asDto)
    {
        return await _unitOfWork.Attendances.Query()
            .Include(a => a.Student)
            .Where(a => a.Student.ClassId == classId && a.Date.Date == date.Date)
            .OrderBy(a => a.Student.Surname)
            .ThenBy(a => a.Student.Name)
            .Select(a => new AttendanceEntryDto
            {
                AttendanceId = a.AttendanceId,
                StudentId = a.StudentId,
                StudentName = a.Student.Name + " " + a.Student.Surname,
                IsPresent = a.IsPresent,
                IsExcused = a.IsExcused,
                Notes = a.Note
            })
            .ToListAsync();
    }

    public async Task<(bool Success, string Message)> SaveAttendanceAsync(int classId, DateTime date, IEnumerable<AttendanceEntryDto> entries)
    {
        try
        {
            foreach (var entry in entries)
            {
                var existing = await _unitOfWork.Attendances.Query()
                    .FirstOrDefaultAsync(a => a.StudentId == entry.StudentId && a.Date.Date == date.Date);

                if (existing != null)
                {
                    existing.IsPresent = entry.IsPresent;
                    existing.IsExcused = entry.IsExcused;
                    existing.Note = entry.Notes;
                    existing.UpdatedAt = DateTime.Now;
                    _unitOfWork.Attendances.Update(existing);
                }
                else
                {
                    var attendance = new Attendance
                    {
                        StudentId = entry.StudentId,
                        Date = date.Date,
                        IsPresent = entry.IsPresent,
                        IsExcused = entry.IsExcused,
                        Note = entry.Notes,
                        CreatedAt = DateTime.Now
                    };
                    await _unitOfWork.Attendances.AddAsync(attendance);
                }
            }

            await _unitOfWork.SaveChangesAsync();
            return (true, "Yoklama kaydedildi.");
        }
        catch (Exception ex)
        {
            return (false, $"Hata: {ex.Message}");
        }
    }

    public async Task<(bool Success, string Message)> CreateAttendanceAsync(AttendanceCreateDto dto, int? recordedBy = null)
    {
        // Check if attendance already exists for this student and date
        var exists = await _unitOfWork.Attendances.AnyAsync(
            a => a.StudentId == dto.StudentId && a.Date.Date == dto.Date.Date);

        if (exists)
        {
            return (false, "Bu öğrenci için bugünkü yoklama zaten alınmış.");
        }

        var attendance = new Attendance
        {
            StudentId = dto.StudentId,
            Date = dto.Date.Date,
            IsPresent = dto.IsPresent,
            IsExcused = dto.IsExcused,
            Note = dto.Note,
            RecordedBy = recordedBy,
            CreatedAt = DateTime.Now
        };

        await _unitOfWork.Attendances.AddAsync(attendance);
        await _unitOfWork.SaveChangesAsync();

        return (true, "Yoklama kaydedildi.");
    }

    public async Task<(bool Success, string Message)> CreateBulkAttendanceAsync(IEnumerable<AttendanceCreateDto> dtos, int? recordedBy = null)
    {
        var attendances = new List<Attendance>();
        var skipped = 0;

        foreach (var dto in dtos)
        {
            var exists = await _unitOfWork.Attendances.AnyAsync(
                a => a.StudentId == dto.StudentId && a.Date.Date == dto.Date.Date);

            if (exists)
            {
                skipped++;
                continue;
            }

            attendances.Add(new Attendance
            {
                StudentId = dto.StudentId,
                Date = dto.Date.Date,
                IsPresent = dto.IsPresent,
                IsExcused = dto.IsExcused,
                Note = dto.Note,
                RecordedBy = recordedBy,
                CreatedAt = DateTime.Now
            });
        }

        if (attendances.Any())
        {
            await _unitOfWork.Attendances.AddRangeAsync(attendances);
            await _unitOfWork.SaveChangesAsync();
        }

        var message = skipped > 0 
            ? $"{attendances.Count} yoklama kaydedildi. {skipped} kayıt zaten mevcut." 
            : $"{attendances.Count} yoklama kaydedildi.";

        return (true, message);
    }

    public async Task<(bool Success, string Message)> UpdateAttendanceAsync(int id, AttendanceCreateDto dto)
    {
        var attendance = await _unitOfWork.Attendances.GetByIdAsync(id);
        if (attendance == null)
        {
            return (false, "Yoklama kaydı bulunamadı.");
        }

        attendance.IsPresent = dto.IsPresent;
        attendance.IsExcused = dto.IsExcused;
        attendance.Note = dto.Note;
        attendance.UpdatedAt = DateTime.Now;

        _unitOfWork.Attendances.Update(attendance);
        await _unitOfWork.SaveChangesAsync();

        return (true, "Yoklama güncellendi.");
    }

    public async Task<int> GetAbsenceCountByStudentAsync(int studentId, DateTime? startDate = null, DateTime? endDate = null)
    {
        var query = _unitOfWork.Attendances.Query()
            .Where(a => a.StudentId == studentId && !a.IsPresent);

        if (startDate.HasValue)
            query = query.Where(a => a.Date >= startDate.Value.Date);

        if (endDate.HasValue)
            query = query.Where(a => a.Date <= endDate.Value.Date);

        return await query.CountAsync();
    }

    public async Task<IEnumerable<TodayAbsentDto>> GetTodayAbsentStudentsAsync()
    {
        var today = DateTime.Today;

        return await _unitOfWork.Attendances.Query()
            .Include(a => a.Student)
                .ThenInclude(s => s.Class)
            .Where(a => a.Date.Date == today && !a.IsPresent)
            .Select(a => new TodayAbsentDto
            {
                StudentId = a.StudentId,
                StudentName = a.Student.Name + " " + a.Student.Surname,
                ClassName = a.Student.Class != null ? a.Student.Class.Name : "-",
                IsExcused = a.IsExcused
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<AttendanceChartDto>> GetAttendanceChartDataAsync(int days = 7)
    {
        var startDate = DateTime.Today.AddDays(-days + 1);
        var result = new List<AttendanceChartDto>();

        for (int i = 0; i < days; i++)
        {
            var date = startDate.AddDays(i);
            var attendances = await _unitOfWork.Attendances.Query()
                .Where(a => a.Date.Date == date)
                .ToListAsync();

            result.Add(new AttendanceChartDto
            {
                Date = date,
                PresentCount = attendances.Count(a => a.IsPresent),
                AbsentCount = attendances.Count(a => !a.IsPresent && !a.IsExcused),
                ExcusedCount = attendances.Count(a => !a.IsPresent && a.IsExcused)
            });
        }

        return result;
    }
}
