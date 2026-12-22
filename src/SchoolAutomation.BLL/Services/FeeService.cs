using Microsoft.EntityFrameworkCore;
using SchoolAutomation.BLL.Interfaces;
using SchoolAutomation.DAL.Repositories;
using SchoolAutomation.Entities.DTOs;
using SchoolAutomation.Entities.Models;

namespace SchoolAutomation.BLL.Services;

/// <summary>
/// Fee and Payment service implementation
/// </summary>
public class FeeService : IFeeService
{
    private readonly IUnitOfWork _unitOfWork;

    public FeeService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<Fee>> GetAllFeesAsync()
    {
        return await _unitOfWork.Fees.Query()
            .Include(f => f.Student)
                .ThenInclude(s => s.Class)
            .Include(f => f.Payments)
            .OrderByDescending(f => f.DueDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Fee>> GetFeesByStudentAsync(int studentId)
    {
        return await _unitOfWork.Fees.Query()
            .Include(f => f.Payments)
            .Where(f => f.StudentId == studentId)
            .OrderByDescending(f => f.DueDate)
            .ToListAsync();
    }

    public async Task<Fee?> GetFeeByIdAsync(int id)
    {
        return await _unitOfWork.Fees.Query()
            .Include(f => f.Student)
            .Include(f => f.Payments)
            .FirstOrDefaultAsync(f => f.FeeId == id);
    }

    public async Task<(bool Success, string Message, int? FeeId)> CreateFeeAsync(FeeCreateDto dto)
    {
        var student = await _unitOfWork.Students.GetByIdAsync(dto.StudentId);
        if (student == null)
        {
            return (false, "Öğrenci bulunamadı.", null);
        }

        var fee = new Fee
        {
            StudentId = dto.StudentId,
            Period = dto.Period,
            FeeType = dto.FeeType,
            Amount = dto.Amount,
            DueDate = dto.DueDate,
            Status = "Pending",
            Description = dto.Description,
            CreatedAt = DateTime.Now
        };

        await _unitOfWork.Fees.AddAsync(fee);
        await _unitOfWork.SaveChangesAsync();

        return (true, "Tahakkuk oluşturuldu.", fee.FeeId);
    }

    public async Task<(bool Success, string Message)> UpdateFeeAsync(int id, FeeCreateDto dto)
    {
        var fee = await _unitOfWork.Fees.GetByIdAsync(id);
        if (fee == null)
        {
            return (false, "Tahakkuk bulunamadı.");
        }

        fee.Period = dto.Period;
        fee.FeeType = dto.FeeType;
        fee.Amount = dto.Amount;
        fee.DueDate = dto.DueDate;
        fee.Description = dto.Description;
        fee.UpdatedAt = DateTime.Now;

        _unitOfWork.Fees.Update(fee);
        await _unitOfWork.SaveChangesAsync();
        await UpdateFeeStatusAsync(id);

        return (true, "Tahakkuk güncellendi.");
    }

    public async Task<(bool Success, string Message)> DeleteFeeAsync(int id)
    {
        var fee = await _unitOfWork.Fees.Query()
            .Include(f => f.Payments)
            .FirstOrDefaultAsync(f => f.FeeId == id);

        if (fee == null)
        {
            return (false, "Tahakkuk bulunamadı.");
        }

        if (fee.Payments.Any())
        {
            return (false, "Bu tahakkuka ait ödeme kayıtları var. Önce ödemeleri siliniz.");
        }

        _unitOfWork.Fees.Remove(fee);
        await _unitOfWork.SaveChangesAsync();

        return (true, "Tahakkuk silindi.");
    }

    public async Task UpdateFeeStatusAsync(int feeId)
    {
        var fee = await _unitOfWork.Fees.Query()
            .Include(f => f.Payments)
            .FirstOrDefaultAsync(f => f.FeeId == feeId);

        if (fee == null) return;

        var totalPaid = fee.Payments.Sum(p => p.PaidAmount);
        
        if (totalPaid >= fee.Amount)
        {
            fee.Status = "Paid";
        }
        else if (totalPaid > 0)
        {
            fee.Status = "PartiallyPaid";
        }
        else if (fee.DueDate < DateTime.Today)
        {
            fee.Status = "Overdue";
        }
        else
        {
            fee.Status = "Pending";
        }

        fee.UpdatedAt = DateTime.Now;
        _unitOfWork.Fees.Update(fee);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<IEnumerable<Payment>> GetPaymentsByFeeAsync(int feeId)
    {
        return await _unitOfWork.Payments.Query()
            .Include(p => p.ReceivedByUser)
            .Where(p => p.FeeId == feeId)
            .OrderByDescending(p => p.PaidDate)
            .ToListAsync();
    }

    public async Task<(bool Success, string Message, int? PaymentId)> CreatePaymentAsync(PaymentCreateDto dto, int? receivedBy = null)
    {
        var fee = await _unitOfWork.Fees.Query()
            .Include(f => f.Payments)
            .FirstOrDefaultAsync(f => f.FeeId == dto.FeeId);

        if (fee == null)
        {
            return (false, "Tahakkuk bulunamadı.", null);
        }

        var totalPaid = fee.Payments.Sum(p => p.PaidAmount);
        var remaining = fee.Amount - totalPaid;

        if (dto.Amount > remaining)
        {
            return (false, $"Ödeme tutarı kalan borçtan ({remaining:C2}) fazla olamaz.", null);
        }

        var payment = new Payment
        {
            FeeId = dto.FeeId,
            PaidAmount = dto.Amount,
            PaidDate = dto.PaymentDate,
            PaymentType = dto.PaymentMethod,
            ReceiptNumber = dto.Reference,
            ReceivedBy = receivedBy,
            Note = dto.Notes,
            CreatedAt = DateTime.Now
        };

        await _unitOfWork.Payments.AddAsync(payment);
        await _unitOfWork.SaveChangesAsync();
        await UpdateFeeStatusAsync(dto.FeeId);

        return (true, "Ödeme kaydedildi.", payment.PaymentId);
    }

    public async Task<(bool Success, string Message)> ProcessPaymentAsync(PaymentCreateDto dto)
    {
        var result = await CreatePaymentAsync(dto, null);
        return (result.Success, result.Message);
    }

    public async Task<decimal> GetTotalUnpaidFeesAsync()
    {
        var fees = await _unitOfWork.Fees.Query()
            .Include(f => f.Payments)
            .Where(f => f.Status != "Paid")
            .ToListAsync();

        return fees.Sum(f => f.Amount - f.Payments.Sum(p => p.PaidAmount));
    }

    public async Task<decimal> GetStudentDebtAsync(int studentId)
    {
        var fees = await _unitOfWork.Fees.Query()
            .Include(f => f.Payments)
            .Where(f => f.StudentId == studentId && f.Status != "Paid")
            .ToListAsync();

        return fees.Sum(f => f.Amount - f.Payments.Sum(p => p.PaidAmount));
    }

    public async Task<IEnumerable<UpcomingPaymentDto>> GetUpcomingPaymentsAsync(int days = 7)
    {
        var endDate = DateTime.Today.AddDays(days);

        var fees = await _unitOfWork.Fees.Query()
            .Include(f => f.Student)
            .Include(f => f.Payments)
            .Where(f => f.Status != "Paid" && f.DueDate <= endDate)
            .OrderBy(f => f.DueDate)
            .ToListAsync();

        return fees.Select(f => new UpcomingPaymentDto
        {
            FeeId = f.FeeId,
            StudentId = f.StudentId,
            StudentName = f.Student.FullName,
            Period = f.Period,
            RemainingAmount = f.Amount - f.Payments.Sum(p => p.PaidAmount),
            DueDate = f.DueDate,
            DaysUntilDue = (f.DueDate - DateTime.Today).Days
        });
    }

    public async Task<IEnumerable<FeeStatusChartDto>> GetFeeStatusChartDataAsync()
    {
        var fees = await _unitOfWork.Fees.Query()
            .Include(f => f.Payments)
            .ToListAsync();

        var paid = fees.Where(f => f.Status == "Paid").Sum(f => f.Amount);
        var pending = fees.Where(f => f.Status == "Pending" || f.Status == "PartiallyPaid")
            .Sum(f => f.Amount - f.Payments.Sum(p => p.PaidAmount));
        var overdue = fees.Where(f => f.Status == "Overdue")
            .Sum(f => f.Amount - f.Payments.Sum(p => p.PaidAmount));

        return new List<FeeStatusChartDto>
        {
            new() { Status = "Ödenen", Amount = paid, Count = fees.Count(f => f.Status == "Paid") },
            new() { Status = "Bekleyen", Amount = pending, Count = fees.Count(f => f.Status == "Pending" || f.Status == "PartiallyPaid") },
            new() { Status = "Gecikmiş", Amount = overdue, Count = fees.Count(f => f.Status == "Overdue") }
        };
    }
}
