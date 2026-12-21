using System.Text.Json.Serialization;

namespace TatumBank.BLL.Common;

public enum ResultKind
{
    Ok, Created, Accepted,
    Validation, Unauthorized, Forbidden, NotFound, Conflict, Unprocessable, Failure
}

public sealed record Error(ResultKind Kind, string Code, string Message);

public sealed class Result<T>
{
    [JsonIgnore] public ResultKind Kind { get; private init; }
    public bool Success => Kind is ResultKind.Ok or ResultKind.Created or ResultKind.Accepted;
    public string Code { get; private init; } = "Success";
    public string Message { get; private init; } = "Successful.";
    public T? Data { get; private init; }

    private Result() { }

    public static Result<T> Ok(T data, string message = "Successful.") =>
        new() { Kind = ResultKind.Ok, Data = data, Message = message };

    public static Result<T> Created(T data, string message = "Created.") =>
        new() { Kind = ResultKind.Created, Data = data, Message = message };

    public static Result<T> Accepted(T data, string message) =>
        new() { Kind = ResultKind.Accepted, Data = data, Message = message };

    public static Result<T> Fail(Error error, T? data = default) =>
        new() { Kind = error.Kind, Code = error.Code, Message = error.Message, Data = data };

    // lets a method write: return BillErrors.AccountNotFound;
    public static implicit operator Result<T>(Error error) => Fail(error);
}