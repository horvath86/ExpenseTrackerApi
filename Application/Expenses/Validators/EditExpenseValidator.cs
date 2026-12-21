using Application.Expenses.Commands;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Expenses.Validators
{
    public class EditExpenseValidator: AbstractValidator<EditExpense.Command>
    {
        public EditExpenseValidator()
        { 
            RuleFor(x => x.expenseDto.Title).NotEmpty().WithMessage("Title must not be empty").MaximumLength(100).WithMessage("Title must not exceed 100 characters");
            RuleFor(x => x.expenseDto.Amount).GreaterThan(0).WithMessage("expenses are represented in positive numbers");
            RuleFor(x => x.expenseDto.Notes).MaximumLength(300).WithMessage("Notes must not exceed 300 characters");
            RuleFor(x => x.expenseDto.CategoryId).NotEmpty().WithMessage("You must choose a category");
        }
    }
}
