using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.common.Results
{
    //public class Result
    //{
    //    public bool IsSuccess { get; }

    //    public bool IsFailure => !IsSuccess;

    //    public Error Error { get; }

    //    public Result(bool IsSucess,Error Error) 
    //    {
    //        if(IsSuccess && Error != Error.None)
    //        {
    //            throw new InvalidOperationException("A result cannot be successful and contain an error.");
    //        }

    //        if(IsFailure && Error == Error.None)
    //        {
    //            throw new InvalidOperationException("A result cannot be a failure and not contain an error.");
    //        }


    //        this.IsSuccess = IsSucess;
    //        this.Error=Error;
    //    }

    //    public static Result Success() => new Result(true, Error.None);
    //    public static Result Failure(Error error) => new Result(false, error);
    //}


    public class Result
    {
        protected Result(bool isSuccess, Error error)
        {
            ArgumentNullException.ThrowIfNull(error);

            if (isSuccess && error != Error.None)
            {
                throw new InvalidOperationException(
                    "A successful result cannot contain an error.");
            }

            if (!isSuccess && error == Error.None)
            {
                throw new InvalidOperationException(
                    "A failed result must contain an error.");
            }

            IsSuccess = isSuccess;
            Error = error;
        }

        public bool IsSuccess { get; }

        public bool IsFailure => !IsSuccess;

        public Error Error { get; }

        public static Result Success()
        {
            return new Result(true, Error.None);
        }

        public static Result Failure(Error error)
        {
            return new Result(false, error);
        }
    }

}
