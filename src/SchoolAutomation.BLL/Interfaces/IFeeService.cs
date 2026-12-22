using SchoolAutomation.Entities.DTOs;
using SchoolAutomation.Entities.Models;

namespace SchoolAutomation.BLL.Interfaces;

/// <summary>
/// Fee and Payment service interface
/// </summary>
public interface IFeeService
{
    // Fee operations
    Task<IEnumerable<Fee>> GetAllFeesAsync();
    Task<IEnumerable<Fee>> GetFeesByStudentAsync(int studentId);
    Task<Fee?> GetFeeByIdAsync(int id);
    Task<(bool Success, string Message, int? FeeId)> CreateFeeAsync(FeeCreateDto dto);
    Task<(bool Success, string Message)> UpdateFeeAsync(int id, FeeCreateDto dto);
    Task<(bool Success, string Message)> DeleteFeeAsync(int id);
    Task UpdateFeeStatusAsync(int feeId);

    // Payment operations
    Task<IEnumerable<Payment>> GetPaymentsByFeeAsync(int feeId);
    Task<(bool Success, string Message, int? PaymentId)> CreatePaymentAsync(PaymentCreateDto dto, int? receivedBy = null);
    Task<(bool Success, string Message)> ProcessPaymentAsync(PaymentCreateDto dto);
    
    // Reports
    Task<decimal> GetTotalUnpaidFeesAsync();
    Task<decimal> GetStudentDebtAsync(int studentId);
    Task<IEnumerable<UpcomingPaymentDto>> GetUpcomingPaymentsAsync(int days = 7);
    Task<IEnumerable<FeeStatusChartDto>> GetFeeStatusChartDataAsync();
}
