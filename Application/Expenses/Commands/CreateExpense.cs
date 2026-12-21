using Application.Core;
using Application.Expenses.DTOs;
using Domain;
using MediatR;
using Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Expenses.Commands
{
    public class CreateExpense
    {
        public class Command : IRequest<Result<string>>
        {
                    public required CreateExpenseDto createDto { get; set; }
        }

        public class Handler(AppDbContext context) : IRequestHandler<Command, Result<string>>
        {
            public async Task<Result<string>> Handle(Command request, CancellationToken cancellationToken)
            {
                var dto = request.createDto;

                var category = await context.Categories.FindAsync([dto.CategoryId], cancellationToken);

                if (category == null)
                {
                    return Result<string>.Failure("Category doesnt exist", 400);
                }

                var expense = new Expense
                {
                    Title = dto.Title.Trim(),
                    Amount = dto.Amount,
                    Date = dto.Date ?? DateTime.UtcNow,
                    Notes = dto.Notes?.Trim(),
                    CategoryId = dto.CategoryId
                };

                context.Add(expense);
                var success = await context.SaveChangesAsync(cancellationToken)>0;

                return success
                    ? Result<string>.Success(expense.Id)
                    : Result<string>.Failure("Error while saving expense", 400);
            }
        }
    }
}
