using Ecommerce.Application.contracts;
using Ecommerce.Application.Dtos.AutenticationDtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController    : ApiBaseController
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }
        [HttpPost("Login")]
        public async Task<ActionResult<UserDtos>> LoginMethod(LoginDto login)
        {
            return  ToActionResult(await _authenticationService.Login(login));

        }
    }
}
