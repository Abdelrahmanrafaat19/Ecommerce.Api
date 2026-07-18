using Ecommerce.Application.common.Results;
using Ecommerce.Application.Dtos.AutenticationDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.contracts
{
    public interface IAuthenticationService
    {
        Task<Result<UserDtos>> Login(LoginDto loginDto,CancellationToken ct=default);
    }
}
