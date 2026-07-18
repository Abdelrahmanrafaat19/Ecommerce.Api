using Ecommerce.Application.common;
using Ecommerce.Application.common.Results;
using Ecommerce.Application.contracts;
using Ecommerce.infrastructure.Identity.Entity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.infrastructure.Repostory
{
    internal class IdentityService : IIdentityService
    {
        private readonly UserManager<ApplicationUser> _user;

        public IdentityService(UserManager<ApplicationUser> user)
        {
            _user = user;
        }
        public async Task<Result<bool>> CheckUserCorect(string email, string password, CancellationToken ct)
        {
            var user = await _user.FindByEmailAsync(email);
            if (user == null)
                return Result<bool>.Failure(new Error("404", "This User Not Exist", ErrorType.NotFound));
            else
                return Result<bool>.Success(await _user.CheckPasswordAsync(user, password));

        }

        public async Task<Result<IdentityUserResult>> FindUserByEmail(string email, CancellationToken ct)
        {
            var user =await _user.FindByEmailAsync(email);
            if (user == null)
                return Result<IdentityUserResult>.Failure(new Error("404", "This User Not Exist", ErrorType.NotFound));
            return Result<IdentityUserResult>.Success
                (
                new IdentityUserResult
                    (
                    user.Id,
                    user.DisplayName,
                    user.Email,
                    user.UserName
                    )
                 );
        }
    }
}
