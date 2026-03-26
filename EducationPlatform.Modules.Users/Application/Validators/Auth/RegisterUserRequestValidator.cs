using EducationPlatform.Modules.Users.Application.Contracts.Auth;
using EducationPlatform.Modules.Users.Domain;
using FluentValidation;

namespace EducationPlatform.Modules.Users.Application.Validators.Auth;

public class RegisterUserRequestValidator : AbstractValidator<RegisterUserRequest>
{
    public RegisterUserRequestValidator()
    {
        RuleFor(u => u.Name)
            .NotEmpty()
            .Length(User.MIN_NAME_LENGTH, User.MAX_NAME_LENGTH)
            .Must(name => name.All(char.IsLetterOrDigit));

        RuleFor(u => u.UserName)
            .NotEmpty()
            .Length(User.MIN_USERNAME_LENGTH, User.MAX_USERNAME_LENGTH)
            .Must(username => username[0] is '@' && username.Skip(1).All(ch => char.IsLetterOrDigit(ch) || ch == '_'));

        RuleFor(u => u.Email)
            .NotEmpty()
            .EmailAddress()
            .Length(User.MIN_EMAIL_LENGTH, User.MAX_EMAIL_LENGTH);

        RuleFor(u => u.Password)
            .NotEmpty()
            .Length(User.MIN_PASSWORD_LENGTH, User.MAX_PASSWORD_LENGTH);
    }
}