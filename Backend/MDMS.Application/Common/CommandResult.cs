
namespace MDMS.Application.Common;

public enum CommandError
{
    None,
    Validation,
    NotFound,
    Conflict
}

public sealed class CommandResult<T>
{
    public bool Success { get; init; }

    public T? Data { get; init; }

    public string Message { get; init; }
        = string.Empty;

    public CommandError Error { get; init; }

    public static CommandResult<T> Ok(
        T data,
        string message)
    {
        return new CommandResult<T>
        {
            Success = true,
            Data = data,
            Message = message,
            Error = CommandError.None
        };
    }

    public static CommandResult<T> Fail(
        CommandError error,
        string message)
    {
        return new CommandResult<T>
        {
            Success = false,
            Message = message,
            Error = error
        };
    }
}
