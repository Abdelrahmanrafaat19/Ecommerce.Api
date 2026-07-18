using Ecommerce.Application.common.Results;
using Ecommerce.Application.contracts;
using Ecommerce.Application.Dtos.AutenticationDtos;

namespace Ecommerce.Application.Services
{
    internal class AuthenticationService : IAuthenticationService
    {
        private readonly IIdentityService _identityService;

        public AuthenticationService( IIdentityService identityService)
        {
            _identityService = identityService;
        }
       

        public async Task<Result<UserDtos>> Login(LoginDto loginDto, CancellationToken ct = default)
        {
            var user = await _identityService.FindUserByEmail(loginDto.Email, ct);

            if (!user.IsSuccess)
            {
                return Result<UserDtos>.Failure(user.Error);
            }
            var password=await _identityService.CheckUserCorect(loginDto.Email,loginDto.Password,ct);
            if(!password.IsSuccess)
                return Result<UserDtos>.Failure(password.Error);
            if (!password.Value)
            {
                return Result<UserDtos>.Failure(new Error("401", "Email OR Password is not Correct", ErrorType.Unauthorized));
            }

            return Result<UserDtos>.Success(new UserDtos()
            {
                Email = loginDto.Email,
                DisplayName = user.Value.DisplayName,
                Token = ""
            });

        }
    }
}
