using Application.Expenses.Commands;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Application.Expenses.Validators
{
    public class CreateExpenseValidator : AbstractValidator<CreateExpense.Command>
    {
        public CreateExpenseValidator()
        {
            RuleFor(x => x.createDto.Title).NotEmpty().WithMessage("Title must not be empty").MaximumLength(100).WithMessage("Title must not exceed 100 characters");
            RuleFor(x => x.createDto.Amount).GreaterThan(0).WithMessage("expenses are represented in positive numbers");
            RuleFor(x => x.createDto.Notes).MaximumLength(300).WithMessage("Notes must not exceed 300 characters");
            RuleFor(x => x.createDto.CategoryId).NotEmpty().WithMessage("You must choose a category");
        }
    }
}
