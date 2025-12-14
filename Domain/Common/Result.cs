namespace api.Domain.Common;

public class Result<T>
{
    public bool IsSuccess { get; private set; }
    public bool IsFailure => !IsSuccess;
    public T? Data { get; private set; }
    public string? ErrorCode { get; private set; }
    public string? Message { get; private set; }

    private Result() { }

    public static Result<T> Ok(T data)
    => new Result<T> { IsSuccess = true, Data = data };
    public static Result<T> Fail(string errorCode, string message) 
    => new Result<T> { IsSuccess = false, ErrorCode = errorCode, Message = message, Data = default };
}