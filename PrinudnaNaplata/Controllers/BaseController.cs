using FluentValidation.Results;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PrinudnaNaplata.Results;
using System.Text.Json;

namespace PrinudnaNaplata.Controllers
{
    public abstract class BaseController : ControllerBase
    {
        private ILogger? logger;

        private ILogger Logger => logger ??= HttpContext.RequestServices
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger(GetType());

        protected IActionResult HandleResult<T>(Result<T> result) =>
            result.Success ? Ok(result.Data) : HandleFailure(result);

        protected IActionResult HandleResult(Result result) =>
            result.Success ? NoContent() : HandleFailure(result);

        protected IActionResult HandleCreated<T>(Result<T> result, Func<T, string> location) =>
            result.Success ? Created(location(result.Data!), result.Data) : HandleFailure(result);

        protected IActionResult HandleFailure(Result result)
        {
            if (result.ErrorType is ErrorType.Internal or ErrorType.UpstreamFailure)
            {
                Logger.LogError("Request failed: {ErrorCode}", result.ErrorCode);
            }
            else
            {
                Logger.LogWarning("Request failed: {ErrorCode}", result.ErrorCode);
            }
                
            object body = result.Errors.Count > 0
                ? new { message = result.Message, errorCode = result.ErrorCode, errors = result.Errors }
                : new { message = result.Message, errorCode = result.ErrorCode };

            return result.ErrorType switch
            {
                ErrorType.NotFound => NotFound(body),
                ErrorType.Validation => BadRequest(body),
                ErrorType.Conflict => Conflict(body),
                ErrorType.Unauthorized => Unauthorized(body),
                ErrorType.Forbidden => StatusCode(StatusCodes.Status403Forbidden, body),
                ErrorType.UpstreamFailure => StatusCode(StatusCodes.Status502BadGateway, body),
                _ => StatusCode(StatusCodes.Status500InternalServerError, body)
            };
        }

        protected IActionResult ValidationFailed(ValidationResult validation)
        {
            // Field names only: messages may contain user input
            Logger.LogWarning("Validation failed for fields: {Fields}",
                string.Join(", ", validation.Errors.Select(e => e.PropertyName).Distinct()));

            return BadRequest(new
            {
                message = "One or more validation errors occurred",
                errorCode = "VALIDATION_FAILED",
                errors = validation.Errors
                    .GroupBy(e => JsonNamingPolicy.CamelCase.ConvertName(e.PropertyName))
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())
            });
        }
    }
}
