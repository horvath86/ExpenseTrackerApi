using Application.Core;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Categories.Commands
{
    public class DeleteCategory
    {
        public class Command : IRequest<Result<string>>
        {
            public required string Id { get; set; }
        }

        public class Handler(AppDbContext context) : IRequestHandler<Command, Result<string>>
        {
            public async Task<Result<string>> Handle(Command request, CancellationToken cancellationToken)
            {
                var category = await context.Categories.FindAsync([request.Id], cancellationToken);

                if (category == null) return Result<string>.Failure("Category with that id does not exist.", 404);

                var hasExpenses = await context.Expenses.AnyAsync(e => e.CategoryId == request.Id, cancellationToken);
                if (hasExpenses) return Result<string>.Failure("Cannot delete a category that has existing expenses.", 400);


                context.Categories.Remove(category);
                await context.SaveChangesAsync(cancellationToken);
                return Result<string>.Success("Category successfuly deleted.");
            }
        }
    }
}
