namespace TimePlanner.Core.Common;

public readonly record struct  Result(bool IsSuccess, ErrorCode? Error)
{
    public static Result Success() => new(true, null);
    public static Result Fail(ErrorCode error) => new(false, error);
}