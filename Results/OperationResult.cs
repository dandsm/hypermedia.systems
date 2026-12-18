namespace hypermedia.systems.Results;

public class OperationResult<T>
{
    public OperationResult(T result)
    {
        Result = result;
    }

    public OperationResult(ErrorCode error)
    {
        ErrorCode = error;
    }

    public T? Result { get; internal init; }
    public ErrorCode? ErrorCode { get; internal init; }

    public bool IsSuccess => ErrorCode is null && Result is not null;
}