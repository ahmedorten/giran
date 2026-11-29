using System.Text;
using Giran.Application.Dtos;
using Giran.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Giran.Api.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public class FinanceController : ControllerBase
{
    private readonly IFinanceService _finance;

    public FinanceController(IFinanceService finance)
    {
        _finance = finance;
    }

    [HttpGet("buildings/{buildingId:guid}/dues")]
    public async Task<ActionResult<IReadOnlyList<DueDto>>> GetDues(Guid buildingId, [FromQuery] string? period, [FromQuery] string? status, CancellationToken cancellationToken) =>
        Ok(await _finance.GetDuesAsync(buildingId, period, status, cancellationToken));

    [HttpPost("buildings/{buildingId:guid}/dues/generate")]
    public async Task<ActionResult<object>> GenerateDues(Guid buildingId, GenerateDuesRequest request, CancellationToken cancellationToken)
    {
        var created = await _finance.GenerateDuesAsync(buildingId, request, cancellationToken);
        return Ok(new { created });
    }

    [HttpGet("my/dues")]
    public async Task<ActionResult<IReadOnlyList<DueDto>>> GetMyDues([FromQuery] string? period, CancellationToken cancellationToken) =>
        Ok(await _finance.GetMyDuesAsync(period, cancellationToken));

    [HttpGet("buildings/{buildingId:guid}/payments")]
    public async Task<ActionResult<IReadOnlyList<PaymentDto>>> GetPayments(Guid buildingId, [FromQuery] string? period, CancellationToken cancellationToken) =>
        Ok(await _finance.GetPaymentsAsync(buildingId, period, cancellationToken));

    [HttpPost("buildings/{buildingId:guid}/payments")]
    public async Task<ActionResult<PaymentDto>> RecordPayment(Guid buildingId, RecordPaymentRequest request, CancellationToken cancellationToken) =>
        Ok(await _finance.RecordPaymentAsync(buildingId, request, cancellationToken));

    [HttpGet("buildings/{buildingId:guid}/expenses")]
    public async Task<ActionResult<IReadOnlyList<ExpenseDto>>> GetExpenses(Guid buildingId, [FromQuery] string? period, CancellationToken cancellationToken) =>
        Ok(await _finance.GetExpensesAsync(buildingId, period, cancellationToken));

    [HttpPost("buildings/{buildingId:guid}/expenses")]
    public async Task<ActionResult<ExpenseDto>> CreateExpense(Guid buildingId, CreateExpenseRequest request, CancellationToken cancellationToken) =>
        Ok(await _finance.CreateExpenseAsync(buildingId, request, cancellationToken));

    [HttpPut("buildings/{buildingId:guid}/expenses/{expenseId:guid}")]
    public async Task<ActionResult<ExpenseDto>> UpdateExpense(Guid buildingId, Guid expenseId, UpdateExpenseRequest request, CancellationToken cancellationToken) =>
        Ok(await _finance.UpdateExpenseAsync(buildingId, expenseId, request, cancellationToken));

    [HttpDelete("buildings/{buildingId:guid}/expenses/{expenseId:guid}")]
    public async Task<IActionResult> DeleteExpense(Guid buildingId, Guid expenseId, CancellationToken cancellationToken)
    {
        await _finance.DeleteExpenseAsync(buildingId, expenseId, cancellationToken);
        return NoContent();
    }

    [HttpGet("buildings/{buildingId:guid}/statement")]
    public async Task<ActionResult<MonthlyStatementDto>> GetStatement(Guid buildingId, [FromQuery] string? period, CancellationToken cancellationToken) =>
        Ok(await _finance.GetStatementAsync(buildingId, period, cancellationToken));

    [HttpGet("buildings/{buildingId:guid}/statement.csv")]
    public async Task<IActionResult> ExportStatement(Guid buildingId, [FromQuery] string? period, CancellationToken cancellationToken)
    {
        var csv = await _finance.ExportStatementCsvAsync(buildingId, period, cancellationToken);
        return File(Encoding.UTF8.GetBytes(csv), "text/csv", "giran-statement.csv");
    }
}
