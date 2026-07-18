using Ecommerce.Application.common;
using Ecommerce.Application.common.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.contracts
{
    public interface IIdentityService
    {
        Task<Result<IdentityUserResult>> FindUserByEmail(string email, CancellationToken ct);
        Task<Result<bool>> CheckUserCorect(string email, string password,CancellationToken ct);
    }
}
