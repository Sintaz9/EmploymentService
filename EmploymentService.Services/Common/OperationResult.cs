namespace EmploymentService.Services.Common;

public class OperationResult
{
    protected OperationResult(bool success, string? error)
    {
        Success = success;
        Error = error;
    }

    public bool Success { get; }
    public string? Error { get; }

    public static OperationResult Ok() => new(true, null);
    public static OperationResult Fail(string error) => new(false, error);
}

public class OperationResult<T> : OperationResult
{
    private OperationResult(bool success, string? error, T? value) : base(success, error)
    {
        Value = value;
    }

    public T? Value { get; }

    public static OperationResult<T> Ok(T value) => new(true, null, value);
    public new static OperationResult<T> Fail(string error) => new(false, error, default);
}
