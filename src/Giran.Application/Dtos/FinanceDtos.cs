namespace Giran.Application.Dtos;

public record DueDto(
    Guid Id,
    Guid UnitId,
    string UnitNumber,
    string Period,
    decimal Amount,
    decimal PaidAmount,
    string Status,
    DateTime DueDate,
    DateTime? PaidAt,
    string? Note);

public record GenerateDuesRequest(string Period, decimal? AmountOverride, DateTime? DueDate);

public record RecordPaymentRequest(Guid DueId, decimal Amount, string Method, string? Reference, DateTime? PaidAt, string? Note);

public record PaymentDto(
    Guid Id,
    Guid? DueId,
    string UnitNumber,
    string Period,
    decimal Amount,
    string Method,
    string? Reference,
    DateTime PaidAt,
    string RecordedBy,
    string? Note);

public record ExpenseDto(
    Guid Id,
    string Category,
    string Title,
    string? Description,
    decimal Amount,
    DateTime SpentAt,
    string? Vendor,
    string? ReceiptUrl,
    string CreatedBy);

public record CreateExpenseRequest(
    string Category,
    string Title,
    string? Description,
    decimal Amount,
    DateTime SpentAt,
    string? Vendor,
    string? ReceiptUrl);

public record UpdateExpenseRequest(
    string Category,
    string Title,
    string? Description,
    decimal Amount,
    DateTime SpentAt,
    string? Vendor,
    string? ReceiptUrl);

public record ExpenseCategoryTotalDto(string Category, decimal Total, int Count);

public record MonthlyStatementDto(
    Guid BuildingId,
    string BuildingName,
    string Period,
    decimal Expected,
    decimal Collected,
    decimal Outstanding,
    decimal Spent,
    decimal Balance,
    int PaidUnits,
    int TotalUnits,
    double CollectionRate,
    IReadOnlyList<ExpenseCategoryTotalDto> ExpensesByCategory,
    IReadOnlyList<DueDto> UnpaidDues,
    IReadOnlyList<PaymentDto> Payments,
    IReadOnlyList<ExpenseDto> Expenses);
