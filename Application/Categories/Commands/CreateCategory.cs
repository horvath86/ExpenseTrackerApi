using Application.Categories.DTOs;
using Application.Core;
using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Application.Categories.Commands
{
    public class CreateCategory
    {
        public class Command : IRequest<Result<string>>
        {
                    public required CreateCategoryDto categoryDto { get; set; }
        }

        public class Handler(AppDbContext context) : IRequestHandler<Command, Result<string>>
        {
            public async Task<Result<string>> Handle(Command request, CancellationToken cancellationToken)
            {

                var dto = request.categoryDto;

                var trimmedName = dto.Name.Trim();

                

                if (String.IsNullOrWhiteSpace(trimmedName)) return Result<string>.Failure("You must enter category name", 400);

                var exists = await context.Categories.AnyAsync(c => c.Name.ToLower() == trimmedName.ToLower(), cancellationToken);

                if (exists) return Result<string>.Failure("Category " + trimmedName + " already exists", 400);

                var category = new Category
                { Name = trimmedName };

                context.Categories.Add(category);
                var success = await context.SaveChangesAsync(cancellationToken)>0;

                return success
                    ? Result<string>.Success(category.Id)
                    : Result<string>.Failure("Error while creating Category", 400);


            }
        }
    }
}
