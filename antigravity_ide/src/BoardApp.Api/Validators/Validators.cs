using BoardApp.Shared.Dtos;
using FluentValidation;

namespace BoardApp.Api.Validators;

public class LoginRequestValidator : AbstractValidator<LoginRequestDto>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("아이디를 입력해주세요.")
            .MaximumLength(50).WithMessage("아이디는 50자를 초과할 수 없습니다.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("비밀번호를 입력해주세요.");
    }
}

public class CreatePostValidator : AbstractValidator<CreatePostDto>
{
    public CreatePostValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("제목을 입력해주세요.")
            .MaximumLength(200).WithMessage("제목은 200자를 초과할 수 없습니다.");

        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("내용을 입력해주세요.");

        RuleFor(x => x.UserId)
            .GreaterThan(0).WithMessage("작성자 정보가 올바르지 않습니다.");
    }
}

public class UpdatePostValidator : AbstractValidator<UpdatePostDto>
{
    public UpdatePostValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("제목을 입력해주세요.")
            .MaximumLength(200).WithMessage("제목은 200자를 초과할 수 없습니다.");

        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("내용을 입력해주세요.");
    }
}
