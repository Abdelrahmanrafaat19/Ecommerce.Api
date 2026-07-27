using Azure.Core;
using Ecommerce.Application.common;
using Ecommerce.Application.common.Results;
using Ecommerce.Application.contracts;
using Ecommerce.Application.Dtos.AutenticationDtos;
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

        public async Task<Result<IdentityUserResult>> CreateUser(SignUpDtos signUpDtos, CancellationToken ct = default)
        {
            var user = await _user.FindByEmailAsync(signUpDtos.Email);
            if(user is not null)
            {
                return Result<IdentityUserResult>.Failure(
                new Error(
                    "409",
                    "A user with this email already exists.",
                    ErrorType.Conflict));
            }
            var newUser = new ApplicationUser()
            {
                Email = signUpDtos.Email,
                DisplayName = signUpDtos.DisplayName,
                UserName = signUpDtos.UserName,
                PhoneNumber = signUpDtos.PhoneNumber,
            };

            var createResult = await _user.CreateAsync(
           newUser,
           signUpDtos.Password);
            var description = string.Join(" | ",   createResult.Errors.Select(error => error.Description));
            if (!createResult.Succeeded)
            {
                return Result<IdentityUserResult>.Failure
                    (
                     new Error(
                            "400",
                   description,
                   ErrorType.Failure)
                    );
            }

            return Result<IdentityUserResult>.Success(
                new IdentityUserResult(newUser.Id, newUser.DisplayName, newUser.Email, newUser.UserName));
        }

        public async Task<Result<bool>> EmailIsExist(string email, CancellationToken ct)
        {
            return Result<bool>.Success(await _user.FindByEmailAsync(email) is not null);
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

        public async Task<Result<IReadOnlyList<string>>> GetUserRolesByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return Result<IReadOnlyList<string>>.Failure(
                    new Error(
                        "400",
                        "Email is required.",
                        ErrorType.Validation));
            }

            var user = await _user.FindByEmailAsync(email.Trim());

            if (user is null)
            {
                return Result<IReadOnlyList<string>>.Failure(
                    new Error(
                        "404",
                        "This user does not exist.",
                        ErrorType.NotFound));
            }

            var roles = await _user.GetRolesAsync(user);
            if (roles is null || roles.Count<=0)
            {
                return Result<IReadOnlyList<string>>.Failure(
                    new Error(
                        "404",
                        "This user havenot Roles.",
                        ErrorType.NotFound));
            }

            return Result<IReadOnlyList<string>>.Success(
                roles.ToList());
        }
    }
}
