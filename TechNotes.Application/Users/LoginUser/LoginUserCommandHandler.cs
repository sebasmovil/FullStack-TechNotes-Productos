using System;
using TechNotes.Application.Authentication;

namespace TechNotes.Application.Users.LoginUser;

public class LoginUserCommandHandler : ICommandHandler<LoginUserCommand>
{
    private readonly IAuthenticationService _authenticationService;

    public LoginUserCommandHandler(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }
    public async Task<Result> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var success = await _authenticationService.LoginUserAsync(request.Username, request.Password);
        if(success)
        {
            return Result.Ok();
        }

        return Result.Fail("El NOmbre de usuario o clave son invalidos");
    }
}
