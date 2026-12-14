using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PrinudnaNaplata.Results;

namespace PrinudnaNaplata.Controllers
{
    [ApiController]
    public abstract class BaseController : ControllerBase
    {
        //private readonly ILogger<BaseController> logger;

        //public BaseController(ILogger<BaseController> logger)
        //{
        //    this.logger = logger;
        //}

        //protected IActionResult HandleFailure(Result result)
        //{
        //    logger.LogWarning("Request failed: {Message} - {ErrorCode}", result.Message, result.ErrorCode);
        //    var body = new { result.Message, result.ErrorCode };
        //    return MapErrorType(result.ErrorType, body);
        //}

        //protected IActionResult HandleFailure<T>(Result<T> result)
        //{
        //    logger.LogWarning("Request failed: {Message} - {ErrorCode}", result.Message, result.ErrorCode);
        //    var body = new { result.Message, result.ErrorCode };
        //    return MapErrorType(result.ErrorType, body);
        //}

        //protected IActionResult ValidationFailed(FluentValidation.Results.ValidationResult validation)
        //{
        //    var errors = string.Join(", ", validation.Errors.Select(x => x.ErrorMessage));
        //    logger.LogWarning("Validation failed: {Errors}", errors);

        //    return BadRequest(new
        //    {
        //        ErrorCode = "VALIDATION_FAILED",
        //        Message = "One or more validation errors occurred",
        //        Errors = validation.Errors
        //            .GroupBy(x => x.PropertyName)
        //            .ToDictionary(
        //                g => g.Key,
        //                g => g.Select(x => x.ErrorMessage))
        //    });
        //}

        //private IActionResult MapErrorType(ErrorType? errorType, object body) => errorType switch
        //{
        //    ErrorType.NotFound => NotFound(body),
        //    ErrorType.Validation => BadRequest(body),
        //    ErrorType.Conflict => Conflict(body),
        //    ErrorType.Unauthorized => Unauthorized(body),
        //    ErrorType.Forbidden => StatusCode(403, body),
        //    ErrorType.UpstreamFailure => StatusCode(502, body),
        //    ErrorType.Internal => StatusCode(500, body),
        //    _ => StatusCode(500, body)
        //};

    }
}