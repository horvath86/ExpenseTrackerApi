using Application.Categories.Commands;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Categories.Validators
{
    public class CreateCategoryValidator : AbstractValidator<CreateCategory.Command>
    {
        public CreateCategoryValidator() 
        {
            RuleFor(x => x.categoryDto.Name).NotEmpty().WithMessage("Category cannot be empty").MaximumLength(50).WithMessage("Category can be max 50 characters long");
        }
    }
}
