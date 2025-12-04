using Application.Models;
using Application.Models.Debts;
using DataAccess.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Application.Services.Impl;

/// <summary>
/// Qarz va to'lovlarni boshqaruvchi servis
/// </summary>
public class DebtService : IDebtService
{
    private readonly DatabaseContext _context;

    public DebtService(DatabaseContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Mijoz qarzlarini va tranzaksiyalar tarixini olish
    /// </summary>
    public async Task<ApiResult<CustomerDebtResponseModel>> GetCustomerDebtsAsync(int customerId)
    {
        try
        {
            // Mijozni database dan topish
            var customer = await _context.Customers
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == customerId);

            if (customer == null)
            {
                return ApiResult<CustomerDebtResponseModel>.Failure(
                    new[] { "Mijoz topilmadi" });
            }

            // Mijozning barcha sotuvlarini olish
            var sales = await _context.Sales
                .Where(s => s.CustomerId == customerId)
                .OrderBy(s => s.Sale_Date)
                .ToListAsync();

            // Mijozning barcha to'lovlarini olish
            var payments = await _context.Payments
                .Where(p => p.CustomerId == customerId)
                .OrderBy(p => p.Payment_Date)
                .ToListAsync();

            // Tranzaksiyalar ro'yxatini yaratish
            var transactions = new List<DebtTransactionModel>();

            // Sotuvlarni tranzaksiyalarga qo'shish
            foreach (var sale in sales)
            {
                if (sale.Debt_Amount > 0)
                {
                    transactions.Add(new DebtTransactionModel
                    {
                        Id = sale.Id,
                        Type = TransactionType.Sale,
                        SaleId = sale.Id,
                        DebtAmount = sale.Debt_Amount,
                        PaidAmount = sale.Paid_Amount,
                        PaymentMethod = sale.Payment_Method,
                        Date = sale.Sale_Date,
                        Note = sale.Note ?? string.Empty
                    });
                }
            }

            // To'lovlarni tranzaksiyalarga qo'shish
            foreach (var payment in payments)
            {
                transactions.Add(new DebtTransactionModel
                {
                    Id = payment.Id,
                    Type = TransactionType.Payment,
                    PaymentId = payment.Id,
                    SaleId = payment.SaleId,
                    DebtAmount = 0,
                    PaidAmount = payment.Amount,
                    Date = payment.Payment_Date,
                    Note = payment.Note ?? string.Empty
                });
            }

            // Tranzaksiyalarni sana bo'yicha tartiblash
            transactions = transactions.OrderBy(t => t.Date).ToList();

            // Oxirgi to'lov muddatini aniqlash (eng eski qarzning sanasi)
            DateTime? lastDueDate = sales
                .Where(s => s.Debt_Amount > 0)
                .OrderBy(s => s.Sale_Date)
                .FirstOrDefault()?.Sale_Date;

            // Response yaratish
            var response = new CustomerDebtResponseModel
            {
                CustomerId = customer.Id,
                CustomerName = customer.Name ?? "Noma'lum",
                Phone = customer.Phone ?? string.Empty,
                TotalDebt = customer.Total_Debt,
                LastDueDate = lastDueDate,
                Transactions = transactions
            };

            return ApiResult<CustomerDebtResponseModel>.Success(response);
        }
        catch (Exception ex)
        {
            return ApiResult<CustomerDebtResponseModel>.Failure(
                new[] { $"Qarzlarni olishda xatolik: {ex.Message}" });
        }
    }

    /// <summary>
    /// Mijoz qarziga to'lov qilish
    /// </summary>
    public async Task<ApiResult<PaymentResponseModel>> CreatePaymentAsync(int customerId, PaymentCreateModel model)
    {
        // Transaction ichida ishlaymiz
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            // 1. Mijozni tekshirish
            var customer = await _context.Customers
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == customerId);

            if (customer == null)
            {
                return ApiResult<PaymentResponseModel>.Failure(
                    new[] { "Mijoz topilmadi" });
            }

            // 2. Sotuvni tekshirish
            var sale = await _context.Sales
                .FirstOrDefaultAsync(s => s.Id == model.SaleId && s.CustomerId == customerId);

            if (sale == null)
            {
                return ApiResult<PaymentResponseModel>.Failure(
                    new[] { "Sotuv topilmadi yoki mijozga tegishli emas" });
            }

            // 3. Qarzni tekshirish
            if (sale.Debt_Amount <= 0)
            {
                return ApiResult<PaymentResponseModel>.Failure(
                    new[] { "Ushbu sotuv bo'yicha qarz yo'q" });
            }

            // 4. To'lov miqdorini tekshirish
            if (model.Amount > sale.Debt_Amount)
            {
                return ApiResult<PaymentResponseModel>.Failure(
                    new[] { $"To'lov miqdori qarz miqdoridan ({sale.Debt_Amount:N2}) katta bo'lmasligi kerak" });
            }

            if (model.Amount <= 0)
            {
                return ApiResult<PaymentResponseModel>.Failure(
                    new[] { "To'lov miqdori 0 dan katta bo'lishi kerak" });
            }

            // 5. To'lovni yaratish
            var payment = new Core.Entities.Payment
            {
                CustomerId = customerId,
                SaleId = model.SaleId,
                Amount = model.Amount,
                Payment_Date = DateTime.UtcNow,
                Note = model.Note ?? string.Empty
            };

            await _context.Payments.AddAsync(payment);

            // 6. Sotuv qarzini kamaytirish
            sale.Debt_Amount -= model.Amount;
            sale.Paid_Amount += model.Amount;

            // 7. Mijoz umumiy qarzini kamaytirish
            customer.Total_Debt -= model.Amount;

            // Agar qarz manfiy bo'lib qolsa, 0 ga tenglashtirish
            if (customer.Total_Debt < 0)
            {
                customer.Total_Debt = 0;
            }

            if (sale.Debt_Amount < 0)
            {
                sale.Debt_Amount = 0;
            }

            // 8. O'zgarishlarni saqlash
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            // 9. Response qaytarish
            var response = new PaymentResponseModel
            {
                Id = payment.Id,
                CustomerId = customerId,
                CustomerName = customer.Name ?? "Noma'lum",
                SaleId = model.SaleId,
                Amount = model.Amount,
                PaymentDate = payment.Payment_Date,
                Note = payment.Note,
                RemainingDebt = customer.Total_Debt
            };

            return ApiResult<PaymentResponseModel>.Success(response);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return ApiResult<PaymentResponseModel>.Failure(
                new[] { $"To'lov yaratishda xatolik: {ex.Message}" });
        }
    }

    /// <summary>
    /// Barcha qarzdor mijozlar ro'yxatini olish
    /// </summary>
    public async Task<ApiResult<List<CustomerDebtResponseModel>>> GetAllDebtorsAsync()
    {
        try
        {
            // Faqat qarzdor mijozlarni olish (Total_Debt > 0)
            var debtors = await _context.Customers
                .Include(c => c.User)
                .Where(c => c.Total_Debt > 0)
                .OrderByDescending(c => c.Total_Debt)
                .ToListAsync();

            if (!debtors.Any())
            {
                return ApiResult<List<CustomerDebtResponseModel>>.Success(
                    new List<CustomerDebtResponseModel>());
            }

            // Har bir qarzdor uchun ma'lumotlarni yig'ish
            var debtorList = new List<CustomerDebtResponseModel>();

            foreach (var customer in debtors)
            {
                // Mijozning qarzdor sotuvlarini olish
                var sales = await _context.Sales
                    .Where(s => s.CustomerId == customer.Id && s.Debt_Amount > 0)
                    .OrderBy(s => s.Sale_Date)
                    .ToListAsync();

                // Mijozning to'lovlarini olish
                var payments = await _context.Payments
                    .Where(p => p.CustomerId == customer.Id)
                    .OrderBy(p => p.Payment_Date)
                    .ToListAsync();

                // Tranzaksiyalar ro'yxatini yaratish
                var transactions = new List<DebtTransactionModel>();

                // Faqat qarzdor sotuvlarni qo'shish
                foreach (var sale in sales)
                {
                    transactions.Add(new DebtTransactionModel
                    {
                        Id = sale.Id,
                        Type = TransactionType.Sale,
                        SaleId = sale.Id,
                        DebtAmount = sale.Debt_Amount,
                        PaidAmount = sale.Paid_Amount,
                        PaymentMethod = sale.Payment_Method,
                        Date = sale.Sale_Date,
                        Note = sale.Note ?? string.Empty
                    });
                }

                // To'lovlarni qo'shish
                foreach (var payment in payments)
                {
                    transactions.Add(new DebtTransactionModel
                    {
                        Id = payment.Id,
                        Type = TransactionType.Payment,
                        PaymentId = payment.Id,
                        SaleId = payment.SaleId,
                        DebtAmount = 0,
                        PaidAmount = payment.Amount,
                        Date = payment.Payment_Date,
                        Note = payment.Note ?? string.Empty
                    });
                }

                // Tranzaksiyalarni sana bo'yicha tartiblash
                transactions = transactions.OrderBy(t => t.Date).ToList();

                // Oxirgi to'lov muddatini aniqlash
                DateTime? lastDueDate = sales
                    .OrderBy(s => s.Sale_Date)
                    .FirstOrDefault()?.Sale_Date;

                debtorList.Add(new CustomerDebtResponseModel
                {
                    CustomerId = customer.Id,
                    CustomerName = customer.Name ?? "Noma'lum",
                    Phone = customer.Phone ?? string.Empty,
                    TotalDebt = customer.Total_Debt,
                    LastDueDate = lastDueDate,
                    Transactions = transactions
                });
            }

            return ApiResult<List<CustomerDebtResponseModel>>.Success(debtorList);
        }
        catch (Exception ex)
        {
            return ApiResult<List<CustomerDebtResponseModel>>.Failure(
                new[] { $"Qarzdorlar ro'yxatini olishda xatolik: {ex.Message}" });
        }
    }
}
