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
    public class EditExpense
    {
        public class Command : IRequest<Result<string>>
        {
            public required string Id { get; set; }
            public required EditExpenseDto expenseDto { get; set; }
        }

        public class Handler(AppDbContext context) : IRequestHandler<Command, Result<string>>
        {
            public async Task<Result<string>> Handle(Command request, CancellationToken cancellationToken)
            {
                var existingExpense = await context.Expenses.FindAsync([request.Id], cancellationToken);
                var dto = request.expenseDto;

                if (existingExpense == null)
                {
                    return Result<string>.Failure("Expense not found", 404);
                }

                var category = await context.Categories.FindAsync([dto.CategoryId], cancellationToken);

                if (category == null)
                {
                    return Result<string>.Failure("Category doesnt exist", 400);
                }

                existingExpense.Title = dto.Title.Trim();
                existingExpense.Amount = dto.Amount;
                existingExpense.Date = dto.Date;
                existingExpense.Notes = dto.Notes?.Trim();
                existingExpense.CategoryId = dto.CategoryId;

                await context.SaveChangesAsync(cancellationToken);

                
                return Result<string>.Success(existingExpense.Id);
                    
            }
        }
    }
}
