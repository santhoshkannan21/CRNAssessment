using Application.DTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Validators
{
    public class CreateProductDtoValidator : AbstractValidator<CreateProductDto>
    {
        public CreateProductDtoValidator()
        {
            RuleFor(x => x.ProductName)
                .NotEmpty().WithMessage("Product Name is required.")
                .MaximumLength(255).WithMessage("Product Name must not exceed 255 characters.");

            RuleFor(x => x.Items)
                .NotEmpty().WithMessage("A product must contain at least one item.");

            RuleForEach(x => x.Items).SetValidator(new CreateItemDtoValidator());
        }
    }
}
