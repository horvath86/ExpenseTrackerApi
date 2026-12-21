using Application.Core;
using Application.Expenses.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Expenses.Queries
{
    public class GetAllExpenses
    {
        public class Query : IRequest<Result<List<ExpenseDto>>>
        {
            public string? CategoryId { get; set; }
        }

        public class Handler(AppDbContext context) : IRequestHandler<Query, Result<List<ExpenseDto>>>
        {
            public async Task<Result<List<ExpenseDto>>> Handle(Query request, CancellationToken cancellationToken)
            { 

                var query = context.Expenses.AsQueryable();

                if (!String.IsNullOrWhiteSpace(request.CategoryId))
                {
                    query = query.Where(e=>e.CategoryId == request.CategoryId);
                }

                var expenses = await query
                    .OrderBy(e => e.Date)
                    .Select(e => new ExpenseDto
                    {
                        Id = e.Id,
                        Title = e.Title,
                        Amount = e.Amount,
                        Date = e.Date,
                        Notes = e.Notes,
                        CategoryId = e.CategoryId,
                        CategoryName = e.Category.Name
                    }).ToListAsync(cancellationToken);

                return Result<List<ExpenseDto>>.Success(expenses);
            }
        }
    }
}
