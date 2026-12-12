using ECommerce.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace ECommerece.API.Controllers
{
    [ApiController]
    public abstract class ApiControllerBase : ControllerBase
    {
        protected ActionResult<TValue> HandleResult<TValue>(Result<TValue> result)
            => result.IsSuccess ? Ok(result.Value) : HandleFailure(result.Error);

        protected ActionResult HandleResult(Result result)
            => result.IsSuccess ? NoContent() : HandleFailure(result.Error);

        protected ActionResult HandleFailure(Error error)
        {
            var (statusCode, title) = error.Type switch
            {
                ErrorType.NotFound => (StatusCodes.Status404NotFound, "Resource not found"),
                ErrorType.Validation => (StatusCodes.Status400BadRequest, "Validation error"),
                ErrorType.Unavailable => (StatusCodes.Status503ServiceUnavailable, "Service unavailable"),
                _ => (StatusCodes.Status500InternalServerError, "Unexpected error")
            };

            return Problem(statusCode: statusCode, title: title, detail: error.Description);
        }
    }
}
