namespace PrinudnaNaplata.Results
{
    public enum ErrorType
    {
        Validation,
        NotFound,
        Conflict,
        Unauthorized,
        Forbidden,
        UpstreamFailure,
        Internal
    }

    public class Result
    {
        public bool Success { get; protected init; }
        public string? Message { get; protected init; }
        public string? ErrorCode { get; protected init; }
        public ErrorType? ErrorType { get; protected init; }
        public List<string> Errors { get; protected init; } = new();

        protected Result() { }

        public static Result Ok() => new() { Success = true };

        // The error type is required on purpose: the compiler lists every call to update
        public static Result Fail(string message, string errorCode, ErrorType errorType, IEnumerable<string>? errors = null) =>
            new()
            {
                Message = message,
                ErrorCode = errorCode,
                ErrorType = errorType,
                Errors = errors?.ToList() ?? new()
            };
    }

    public class Result<T> : Result
    {
        public T? Data { get; private init; }

        public static Result<T> Ok(T data) => new() { Success = true, Data = data };

        public static new Result<T> Fail(string message, string errorCode, ErrorType errorType, IEnumerable<string>? errors = null) =>
            new()
            {
                Message = message,
                ErrorCode = errorCode,
                ErrorType = errorType,
                Errors = errors?.ToList() ?? new()
            };
    }
}
