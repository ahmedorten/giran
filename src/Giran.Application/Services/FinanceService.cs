using System.Globalization;
using System.Text;
using Giran.Application.Common.Interfaces;
using Giran.Application.Dtos;
using Giran.Domain.Entities;
using Giran.Domain.Enums;
using Giran.Domain.Exceptions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Giran.Application.Services;

public interface IFinanceService
{
    Task<IReadOnlyList<DueDto>> GetDuesAsync(Guid buildingId, string? period, string? status, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DueDto>> GetMyDuesAsync(string? period, CancellationToken cancellationToken = default);
    Task<int> GenerateDuesAsync(Guid buildingId, GenerateDuesRequest request, CancellationToken cancellationToken = default);
    Task<PaymentDto> RecordPaymentAsync(Guid buildingId, RecordPaymentRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PaymentDto>> GetPaymentsAsync(Guid buildingId, string? period, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ExpenseDto>> GetExpensesAsync(Guid buildingId, string? period, CancellationToken cancellationToken = default);
    Task<ExpenseDto> CreateExpenseAsync(Guid buildingId, CreateExpenseRequest request, CancellationToken cancellationToken = default);
    Task<ExpenseDto> UpdateExpenseAsync(Guid buildingId, Guid expenseId, UpdateExpenseRequest request, CancellationToken cancellationToken = default);
    Task DeleteExpenseAsync(Guid buildingId, Guid expenseId, CancellationToken cancellationToken = default);
    Task<MonthlyStatementDto> GetStatementAsync(Guid buildingId, string? period, CancellationToken cancellationToken = default);
    Task<string> ExportStatementCsvAsync(Guid buildingId, string? period, CancellationToken cancellationToken = default);
}

public class FinanceService : IFinanceService
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IBuildingAccessService _access;
    private readonly IDateTimeProvider _clock;
    private readonly IValidator<GenerateDuesRequest> _generateValidator;
    private readonly IValidator<RecordPaymentRequest> _paymentValidator;
    private readonly IValidator<CreateExpenseRequest> _expenseValidator;

    public FinanceService(
        IApplicationDbContext db,
        ICurrentUserService currentUser,
        IBuildingAccessService access,
        IDateTimeProvider clock,
        IValidator<GenerateDuesRequest> generateValidator,
        IValidator<RecordPaymentRequest> paymentValidator,
        IValidator<CreateExpenseRequest> expenseValidator)
    {
        _db = db;
        _currentUser = currentUser;
        _access = access;
        _clock = clock;
        _generateValidator = generateValidator;
        _paymentValidator = paymentValidator;
        _expenseValidator = expenseValidator;
    }

    public async Task<IReadOnlyList<DueDto>> GetDuesAsync(Guid buildingId, string? period, string? status, CancellationToken cancellationToken = default)
    {
        await _access.GetForMemberAsync(buildingId, cancellationToken);

        var query = _db.Dues.AsNoTracking().Where(d => d.BuildingId == buildingId);
        if (!string.IsNullOrWhiteSpace(period))
        {
            var value = period.Trim();
            query = query.Where(d => d.Period == value);
        }

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<DueStatus>(status, true, out var parsed))
        {
            query = query.Where(d => d.Status == parsed);
        }

        var dues = await query.OrderByDescending(d => d.Period).ThenBy(d => d.Unit!.Number).ToListAsync(cancellationToken);
        var ids = dues.Select(d => d.Id).ToList();
        var payments = await _db.Payments.AsNoTracking()
            .Where(p => p.DueId != null && ids.Contains(p.DueId!.Value))
            .Select(p => new { DueId = p.DueId!.Value, p.Amount })
            .ToListAsync(cancellationToken);

        var unitNumbers = await _db.Units.AsNoTracking()
            .Where(u => u.BuildingId == buildingId)
            .ToDictionaryAsync(u => u.Id, u => u.Number, cancellationToken);

        return dues.Select(d => new DueDto(
            d.Id,
            d.UnitId,
            unitNumbers.TryGetValue(d.UnitId, out var number) ? number : string.Empty,
            d.Period,
            d.Amount,
            payments.Where(p => p.DueId == d.Id).Sum(p => p.Amount),
            d.Status.ToString(),
            d.DueDate,
            d.PaidAt,
            d.Note)).ToList();
    }

    public async Task<IReadOnlyList<DueDto>> GetMyDuesAsync(string? period, CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.UserId ?? throw new ForbiddenException("Sign in first.");

        var unitIds = await _db.Residents.AsNoTracking()
            .Where(r => r.UserId == userId && r.IsActive)
            .Select(r => r.UnitId)
            .Distinct()
            .ToListAsync(cancellationToken);

        if (unitIds.Count == 0)
        {
            return Array.Empty<DueDto>();
        }

        var query = _db.Dues.AsNoTracking().Where(d => unitIds.Contains(d.UnitId));
        if (!string.IsNullOrWhiteSpace(period))
        {
            var value = period.Trim();
            query = query.Where(d => d.Period == value);
        }

        var dues = await query.OrderByDescending(d => d.Period).ToListAsync(cancellationToken);
        var ids = dues.Select(d => d.Id).ToList();
        var payments = await _db.Payments.AsNoTracking()
            .Where(p => p.DueId != null && ids.Contains(p.DueId!.Value))
            .Select(p => new { DueId = p.DueId!.Value, p.Amount })
            .ToListAsync(cancellationToken);

        var unitNumbers = await _db.Units.AsNoTracking()
            .Where(u => unitIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.Number, cancellationToken);

        return dues.Select(d => new DueDto(
            d.Id,
            d.UnitId,
            unitNumbers.TryGetValue(d.UnitId, out var number) ? number : string.Empty,
            d.Period,
            d.Amount,
            payments.Where(p => p.DueId == d.Id).Sum(p => p.Amount),
            d.Status.ToString(),
            d.DueDate,
            d.PaidAt,
            d.Note)).ToList();
    }

    public async Task<int> GenerateDuesAsync(Guid buildingId, GenerateDuesRequest request, CancellationToken cancellationToken = default)
    {
        await _generateValidator.ValidateAndThrowAsync(request, cancellationToken);

        var building = await _access.GetForManagerAsync(buildingId, cancellationToken);
        var period = string.IsNullOrWhiteSpace(request.Period) ? CurrentPeriod() : request.Period.Trim();
        var monthStart = MonthStart(period);
        var dueDate = request.DueDate ?? monthStart.AddDays(9);

        var units = await _db.Units.AsNoTracking().Where(u => u.BuildingId == buildingId).ToListAsync(cancellationToken);
        var existing = await _db.Dues.AsNoTracking()
            .Where(d => d.BuildingId == buildingId && d.Period == period)
            .Select(d => d.UnitId)
            .ToListAsync(cancellationToken);

        var created = 0;
        foreach (var unit in units.Where(u => !existing.Contains(u.Id)))
        {
            var amount = request.AmountOverride ?? unit.MonthlyFeeOverride ?? building.MonthlyFee;
            _db.Dues.Add(new Due
            {
                BuildingId = buildingId,
                UnitId = unit.Id,
                Period = period,
                Amount = amount,
                DueDate = dueDate,
                Status = DueStatus.Pending
            });
            created++;
        }

        if (created > 0)
        {
            await _db.SaveChangesAsync(cancellationToken);
        }

        return created;
    }

    public async Task<PaymentDto> RecordPaymentAsync(Guid buildingId, RecordPaymentRequest request, CancellationToken cancellationToken = default)
    {
        await _paymentValidator.ValidateAndThrowAsync(request, cancellationToken);

        await _access.GetForManagerAsync(buildingId, cancellationToken);
        var userId = _currentUser.UserId ?? throw new ForbiddenException("Sign in first.");

        var due = await _db.Dues.FirstOrDefaultAsync(d => d.Id == request.DueId && d.BuildingId == buildingId, cancellationToken)
                  ?? throw NotFoundException.For("Due", request.DueId);

        if (due.Status == DueStatus.Waived)
        {
            throw new BadRequestException("This due was waived, no payment is needed.");
        }

        var method = Enum.TryParse<PaymentMethod>(request.Method, true, out var parsed) ? parsed : PaymentMethod.Cash;
        var payment = new Payment
        {
            BuildingId = buildingId,
            UnitId = due.UnitId,
            DueId = due.Id,
            Amount = request.Amount,
            Method = method,
            Reference = request.Reference,
            PaidAt = request.PaidAt ?? _clock.UtcNow,
            RecordedByUserId = userId,
            Note = request.Note
        };

        _db.Payments.Add(payment);

        var alreadyPaid = await _db.Payments.AsNoTracking()
            .Where(p => p.DueId == due.Id)
            .SumAsync(p => p.Amount, cancellationToken);

        var totalPaid = alreadyPaid + request.Amount;
        due.Status = totalPaid >= due.Amount ? DueStatus.Paid : DueStatus.PartiallyPaid;
        due.PaidAt = due.Status == DueStatus.Paid ? payment.PaidAt : null;

        await _db.SaveChangesAsync(cancellationToken);

        var unitNumber = await _db.Units.Where(u => u.Id == due.UnitId).Select(u => u.Number).FirstOrDefaultAsync(cancellationToken);
        var recorder = await _db.Users.Where(u => u.Id == userId).Select(u => u.FullName).FirstOrDefaultAsync(cancellationToken);

        return new PaymentDto(payment.Id, due.Id, unitNumber ?? string.Empty, due.Period, payment.Amount,
            payment.Method.ToString(), payment.Reference, payment.PaidAt, recorder ?? string.Empty, payment.Note);
    }

    public async Task<IReadOnlyList<PaymentDto>> GetPaymentsAsync(Guid buildingId, string? period, CancellationToken cancellationToken = default)
    {
        await _access.GetForMemberAsync(buildingId, cancellationToken);

        var query = _db.Payments.AsNoTracking().Where(p => p.BuildingId == buildingId);
        if (!string.IsNullOrWhiteSpace(period))
        {
            var (start, end) = MonthRange(period.Trim());
            query = query.Where(p => p.PaidAt >= start && p.PaidAt < end);
        }

        var payments = await query.OrderByDescending(p => p.PaidAt).Take(200).ToListAsync(cancellationToken);
        var unitIds = payments.Select(p => p.UnitId).Distinct().ToList();
        var units = await _db.Units.AsNoTracking().Where(u => unitIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.Number, cancellationToken);
        var userIds = payments.Select(p => p.RecordedByUserId).Distinct().ToList();
        var users = await _db.Users.AsNoTracking().Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName, cancellationToken);

        var dueIds = payments.Where(p => p.DueId != null).Select(p => p.DueId!.Value).Distinct().ToList();
        var periods = await _db.Dues.AsNoTracking().Where(d => dueIds.Contains(d.Id))
            .ToDictionaryAsync(d => d.Id, d => d.Period, cancellationToken);

        return payments.Select(p => new PaymentDto(
            p.Id,
            p.DueId,
            units.TryGetValue(p.UnitId, out var number) ? number : string.Empty,
            p.DueId != null && periods.TryGetValue(p.DueId.Value, out var duePeriod) ? duePeriod : string.Empty,
            p.Amount,
            p.Method.ToString(),
            p.Reference,
            p.PaidAt,
            users.TryGetValue(p.RecordedByUserId, out var name) ? name : string.Empty,
            p.Note)).ToList();
    }

    public async Task<IReadOnlyList<ExpenseDto>> GetExpensesAsync(Guid buildingId, string? period, CancellationToken cancellationToken = default)
    {
        await _access.GetForMemberAsync(buildingId, cancellationToken);

        var query = _db.Expenses.AsNoTracking().Where(e => e.BuildingId == buildingId);
        if (!string.IsNullOrWhiteSpace(period))
        {
            var (start, end) = MonthRange(period.Trim());
            query = query.Where(e => e.SpentAt >= start && e.SpentAt < end);
        }

        var expenses = await query.OrderByDescending(e => e.SpentAt).Take(300).ToListAsync(cancellationToken);
        var userIds = expenses.Select(e => e.CreatedByUserId).Distinct().ToList();
        var users = await _db.Users.AsNoTracking().Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName, cancellationToken);

        return expenses.Select(e => new ExpenseDto(
            e.Id,
            e.Category.ToString(),
            e.Title,
            e.Description,
            e.Amount,
            e.SpentAt,
            e.Vendor,
            e.ReceiptUrl,
            users.TryGetValue(e.CreatedByUserId, out var name) ? name : string.Empty)).ToList();
    }

    public async Task<ExpenseDto> CreateExpenseAsync(Guid buildingId, CreateExpenseRequest request, CancellationToken cancellationToken = default)
    {
        await _expenseValidator.ValidateAndThrowAsync(request, cancellationToken);
        await _access.GetForManagerAsync(buildingId, cancellationToken);

        var userId = _currentUser.UserId ?? throw new ForbiddenException("Sign in first.");
        var category = Enum.TryParse<ExpenseCategory>(request.Category, true, out var parsed) ? parsed : ExpenseCategory.Other;

        var expense = new Expense
        {
            BuildingId = buildingId,
            Category = category,
            Title = request.Title.Trim(),
            Description = request.Description,
            Amount = request.Amount,
            SpentAt = request.SpentAt == default ? _clock.UtcNow : request.SpentAt,
            Vendor = request.Vendor,
            ReceiptUrl = request.ReceiptUrl,
            CreatedByUserId = userId
        };

        _db.Expenses.Add(expense);
        await _db.SaveChangesAsync(cancellationToken);

        var name = await _db.Users.Where(u => u.Id == userId).Select(u => u.FullName).FirstOrDefaultAsync(cancellationToken);
        return new ExpenseDto(expense.Id, expense.Category.ToString(), expense.Title, expense.Description, expense.Amount,
            expense.SpentAt, expense.Vendor, expense.ReceiptUrl, name ?? string.Empty);
    }

    public async Task<ExpenseDto> UpdateExpenseAsync(Guid buildingId, Guid expenseId, UpdateExpenseRequest request, CancellationToken cancellationToken = default)
    {
        await _expenseValidator.ValidateAndThrowAsync(
            new CreateExpenseRequest(request.Category, request.Title, request.Description, request.Amount, request.SpentAt, request.Vendor, request.ReceiptUrl),
            cancellationToken);

        await _access.GetForManagerAsync(buildingId, cancellationToken);
        var expense = await _db.Expenses.FirstOrDefaultAsync(e => e.Id == expenseId && e.BuildingId == buildingId, cancellationToken)
                      ?? throw NotFoundException.For("Expense", expenseId);

        expense.Category = Enum.TryParse<ExpenseCategory>(request.Category, true, out var parsed) ? parsed : expense.Category;
        expense.Title = request.Title.Trim();
        expense.Description = request.Description;
        expense.Amount = request.Amount;
        expense.SpentAt = request.SpentAt;
        expense.Vendor = request.Vendor;
        expense.ReceiptUrl = request.ReceiptUrl;

        await _db.SaveChangesAsync(cancellationToken);

        var name = await _db.Users.Where(u => u.Id == expense.CreatedByUserId).Select(u => u.FullName).FirstOrDefaultAsync(cancellationToken);
        return new ExpenseDto(expense.Id, expense.Category.ToString(), expense.Title, expense.Description, expense.Amount,
            expense.SpentAt, expense.Vendor, expense.ReceiptUrl, name ?? string.Empty);
    }

    public async Task DeleteExpenseAsync(Guid buildingId, Guid expenseId, CancellationToken cancellationToken = default)
    {
        await _access.GetForManagerAsync(buildingId, cancellationToken);
        var expense = await _db.Expenses.FirstOrDefaultAsync(e => e.Id == expenseId && e.BuildingId == buildingId, cancellationToken)
                      ?? throw NotFoundException.For("Expense", expenseId);

        _db.Expenses.Remove(expense);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<MonthlyStatementDto> GetStatementAsync(Guid buildingId, string? period, CancellationToken cancellationToken = default)
    {
        var building = await _access.GetForMemberAsync(buildingId, cancellationToken);
        var value = string.IsNullOrWhiteSpace(period) ? CurrentPeriod() : period.Trim();
        var (start, end) = MonthRange(value);

        var dues = await _db.Dues.AsNoTracking()
            .Where(d => d.BuildingId == buildingId && d.Period == value)
            .ToListAsync(cancellationToken);

        var dueIds = dues.Select(d => d.Id).ToList();
        var payments = await _db.Payments.AsNoTracking()
            .Where(p => p.BuildingId == buildingId && p.PaidAt >= start && p.PaidAt < end)
            .ToListAsync(cancellationToken);

        var expenses = await _db.Expenses.AsNoTracking()
            .Where(e => e.BuildingId == buildingId && e.SpentAt >= start && e.SpentAt < end)
            .ToListAsync(cancellationToken);

        var units = await _db.Units.AsNoTracking()
            .Where(u => u.BuildingId == buildingId)
            .ToDictionaryAsync(u => u.Id, u => u.Number, cancellationToken);

        var paidByDue = payments.Where(p => p.DueId != null)
            .GroupBy(p => p.DueId!.Value)
            .ToDictionary(g => g.Key, g => g.Sum(p => p.Amount));

        var dueDtos = dues.Select(d => new DueDto(
            d.Id, d.UnitId, units.TryGetValue(d.UnitId, out var number) ? number : string.Empty,
            d.Period, d.Amount, paidByDue.TryGetValue(d.Id, out var paid) ? paid : 0m,
            d.Status.ToString(), d.DueDate, d.PaidAt, d.Note)).ToList();

        var userIds = payments.Select(p => p.RecordedByUserId).Distinct().ToList();
        var users = await _db.Users.AsNoTracking().Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName, cancellationToken);

        var paymentDtos = payments.OrderByDescending(p => p.PaidAt).Select(p => new PaymentDto(
            p.Id, p.DueId, units.TryGetValue(p.UnitId, out var number) ? number : string.Empty, value,
            p.Amount, p.Method.ToString(), p.Reference, p.PaidAt,
            users.TryGetValue(p.RecordedByUserId, out var name) ? name : string.Empty, p.Note)).ToList();

        var expenseDtos = expenses.OrderByDescending(e => e.SpentAt).Select(e => new ExpenseDto(
            e.Id, e.Category.ToString(), e.Title, e.Description, e.Amount, e.SpentAt, e.Vendor, e.ReceiptUrl, string.Empty)).ToList();

        var expected = dues.Sum(d => d.Amount);
        var collected = payments.Sum(p => p.Amount);
        var spent = expenses.Sum(e => e.Amount);
        var paidUnits = dues.Count(d => d.Status == DueStatus.Paid);
        var totalUnits = units.Count;

        var byCategory = expenses
            .GroupBy(e => e.Category)
            .Select(g => new ExpenseCategoryTotalDto(g.Key.ToString(), g.Sum(e => e.Amount), g.Count()))
            .OrderByDescending(x => x.Total)
            .ToList();

        var outstanding = dueDtos
            .Where(d => d.Status != "Paid" && d.Status != "Waived")
            .Sum(d => Math.Max(0m, d.Amount - d.PaidAmount));

        return new MonthlyStatementDto(
            building.Id,
            building.Name,
            value,
            expected,
            collected,
            outstanding,
            spent,
            collected - spent,
            paidUnits,
            totalUnits,
            totalUnits == 0 ? 0 : Math.Round(paidUnits * 100.0 / totalUnits, 1),
            byCategory,
            dueDtos.Where(d => d.Status != "Paid" && d.Status != "Waived").ToList(),
            paymentDtos,
            expenseDtos);
    }

    public async Task<string> ExportStatementCsvAsync(Guid buildingId, string? period, CancellationToken cancellationToken = default)
    {
        var statement = await GetStatementAsync(buildingId, period, cancellationToken);
        var builder = new StringBuilder();
        builder.AppendLine($"Statement,{statement.BuildingName},{statement.Period}");
        builder.AppendLine($"Expected,{statement.Expected.ToString(CultureInfo.InvariantCulture)}");
        builder.AppendLine($"Collected,{statement.Collected.ToString(CultureInfo.InvariantCulture)}");
        builder.AppendLine($"Spent,{statement.Spent.ToString(CultureInfo.InvariantCulture)}");
        builder.AppendLine($"Balance,{statement.Balance.ToString(CultureInfo.InvariantCulture)}");
        builder.AppendLine($"CollectionRate,{statement.CollectionRate.ToString(CultureInfo.InvariantCulture)}");
        builder.AppendLine();
        builder.AppendLine("Type,Date,Unit,Category,Description,Amount");
        foreach (var payment in statement.Payments)
        {
            builder.AppendLine($"Payment,{payment.PaidAt:yyyy-MM-dd},{payment.UnitNumber},{payment.Method},{Escape(payment.Reference ?? payment.Note ?? string.Empty)},{payment.Amount.ToString(CultureInfo.InvariantCulture)}");
        }

        foreach (var expense in statement.Expenses)
        {
            builder.AppendLine($"Expense,{expense.SpentAt:yyyy-MM-dd},,{expense.Category},{Escape(expense.Title)},{expense.Amount.ToString(CultureInfo.InvariantCulture)}");
        }

        return builder.ToString();
    }

    private static string Escape(string value) => value.Replace(',', ' ').Replace('\n', ' ');

    private string CurrentPeriod()
    {
        var now = _clock.UtcNow;
        return $"{now.Year:D4}-{now.Month:D2}";
    }

    private static DateTime MonthStart(string period)
    {
        var parts = period.Split('-');
        if (parts.Length != 2 || !int.TryParse(parts[0], out var year) || !int.TryParse(parts[1], out var month)
            || month is < 1 or > 12)
        {
            throw new BadRequestException("Period must use the yyyy-MM format, for example 2026-11.");
        }

        return new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
    }

    private static (DateTime Start, DateTime End) MonthRange(string period)
    {
        var start = MonthStart(period);
        return (start, start.AddMonths(1));
    }
}
