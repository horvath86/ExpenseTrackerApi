using Application.Expenses.Commands;
using Application.Expenses.DTOs;
using Application.Expenses.Queries;
using Microsoft.AspNetCore.Mvc;


namespace API.Controllers
{
    public class ExpenseController : BaseApiController
    {
        [HttpGet]
        public async Task<ActionResult<List<ExpenseDto>>> getAllExpenses([FromQuery] string? categoryId)
        {
            return HandleResult(await Mediator.Send(new GetAllExpenses.Query {CategoryId = categoryId }));
        }

        [HttpPost]
        public async Task<ActionResult<string>> createExpense([FromBody] CreateExpenseDto dto)
        {
            return HandleResult(await Mediator.Send(new CreateExpense.Command { createDto = dto }));
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<string>> editExpense(string id, [FromBody] EditExpenseDto dto)
        {
            return HandleResult(await Mediator.Send(new EditExpense.Command { expenseDto = dto, Id = id }));
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<string>> deleteExpense(string id)
        {
            return HandleResult(await Mediator.Send(new DeleteExpenses.Command { Id = id }));
        }
    }
}
