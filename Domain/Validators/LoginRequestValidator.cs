using FluentValidation;
using api.Domain.Dtos.Users;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;    

namespace api.Domain.Validators;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Indentifier)
            .NotEmpty().WithMessage("Identifier is required.")
            .MaximumLength(120).WithMessage("Identifier must not exceed 120 characters.")
            .Must(BeValidIdentifier).WithMessage("Identifier must be a valid email or username.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters long.")
            .MaximumLength(100).WithMessage("Password must not exceed 100 characters.");

    }

    private bool BeValidIdentifier(string identifier)
    {
        if (string.IsNullOrEmpty(identifier))
            return false;
        
        else if (identifier.Contains('@'))
        {
            var emailValidator = new EmailAddressAttribute();
            return emailValidator.IsValid(identifier) && identifier.Length <= 120;
        }
        else
        {
            var usernamePattern = "^[a-z0-9_]+$";
            return Regex.IsMatch(identifier, usernamePattern) 
                   && identifier.Length <= 80;
        }
    }
}