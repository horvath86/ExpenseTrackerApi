using Application.Categories.DTOs;
using Application.Core;
using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Categories.Queries
{
    public class GetAllCategories
    {
        public class Query : IRequest<Result<List<CategoryDto>>>
        {
                    
        }

        public class Handler(AppDbContext context) : IRequestHandler<Query, Result<List<CategoryDto>>>
        {
            public async Task<Result<List<CategoryDto>>> Handle(Query request, CancellationToken cancellationToken)
            {
                 var categories = await context.Categories
                    .OrderBy(c => c.Name)
                    .Select(c => new CategoryDto
                    {
                        Id = c.Id,
                        Name = c.Name,
                        TotalAmount = c.Expenses.Sum(e => e.Amount)
                    })
                    .ToListAsync(cancellationToken);

                return Result<List<CategoryDto>>.Success(categories);
            }
        }
    }
}
