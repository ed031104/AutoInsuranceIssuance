namespace AutoInsuranceIssuance.Application.Common;

public class ResultT<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public Error? Error { get; }

    private ResultT(T value)
    {
        IsSuccess = true;
        Value = value;
    }

    private ResultT(Error error)
    {
        IsSuccess = false;
        Error = error;
    }

    public static ResultT<T> Success(T value) => new(value);
    public static ResultT<T> Failure(Error error) => new(error);
}