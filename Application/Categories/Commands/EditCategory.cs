using Application.Categories.DTOs;
using Application.Core;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;


namespace Application.Categories.Commands
{
    public class EditCategory
    {
        public class Command : IRequest<Result<string>> 
        {
            public required string Id { get; set; }
            public required EditCategoryDto categoryDto { get; set; }
        }

        public class Handler(AppDbContext context) : IRequestHandler<Command, Result<string>>
        {
            public async Task<Result<string>> Handle(Command request, CancellationToken cancellationToken)
            {
                var category = await context.Categories.FindAsync([request.Id], cancellationToken);

                if (category == null) return Result<string>.Failure("Category with that id does not exist.", 404);

                var dto = request.categoryDto;

                var trimmedName = dto.Name.Trim();
                if (String.IsNullOrWhiteSpace(trimmedName)) return Result<string>.Failure("You must enter category name", 400);

                var exists = await context.Categories.AnyAsync(c => c.Name.ToLower() == trimmedName.ToLower(), cancellationToken);
                if (exists) return Result<string>.Failure("Category: " + trimmedName + " already exists", 400); 

                category.Name = trimmedName;

                await context.SaveChangesAsync(cancellationToken);

                return Result<string>.Success(category.Id);
            }
        }
    }
}
