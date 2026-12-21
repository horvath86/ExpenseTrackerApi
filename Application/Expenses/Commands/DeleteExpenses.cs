using Application.Core;
using MediatR;
using Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Expenses.Commands
{
    public class DeleteExpenses
    {
        public class Command : IRequest<Result<string>>
        {
            public required string Id { get; set; }
        }

        public class Handler(AppDbContext context) : IRequestHandler<Command, Result<string>>
        {
            public async Task<Result<string>> Handle(Command request, CancellationToken cancellationToken)
            {
                var expense = await context.Expenses.FindAsync([request.Id], cancellationToken);

                if (expense == null) return Result<string>.Failure("Expense with that id does not exist.", 404);


                context.Expenses.Remove(expense);
                await context.SaveChangesAsync(cancellationToken);
                return Result<string>.Success("Expense successfuly deleted.");
            }
        }
    }
}
