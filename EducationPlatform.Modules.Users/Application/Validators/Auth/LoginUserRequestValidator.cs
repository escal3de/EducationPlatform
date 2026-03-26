using System.ComponentModel.DataAnnotations;
using EducationPlatform.Modules.Users.Application.Contracts.Auth;
using EducationPlatform.Modules.Users.Domain;
using FluentValidation;

namespace EducationPlatform.Modules.Users.Application.Validators.Auth;

public class LoginUserRequestValidator : AbstractValidator<LoginUserRequest>
{
    public LoginUserRequestValidator()
    {
        RuleFor(request => request.UsernameOrEmail)
            .NotEmpty()
            .Must(value =>
            {
                if (value.StartsWith("@"))
                {
                    var username = value[1..];

                    return !string.IsNullOrWhiteSpace(username) &&
                           username.All(ch => char.IsLetterOrDigit(ch) || ch == '_');
                }

                return new EmailAddressAttribute().IsValid(value);
            })
            .WithMessage("Input correct email or username which contains '@'");
        
        RuleFor(request => request.Password)
            .NotEmpty()
            .Length(User.MIN_PASSWORD_LENGTH, User.MAX_PASSWORD_LENGTH);
    }
}