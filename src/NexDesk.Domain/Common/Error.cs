namespace NexDesk.Domain.Common;

/// <summary>
/// Represents an error in the domain or application layer.
/// </summary>
/// <param name="Code">The unique code of the error.</param>
/// <param name="Message">The human-readable message of the error.</param>
public record Error(string Code, string Message)
{
    public static readonly Error None = new(string.Empty, string.Empty);
    public static readonly Error NullValue = new("Error.NullValue", "The specified result value is null.");
    public static readonly Error NotFound = new("Error.NotFound", "The specified resource was not found.");
    public static readonly Error Validation = new("Error.Validation", "A validation error occurred.");
    public static readonly Error Unauthorized = new("Error.Unauthorized", "You are not authorized to perform this action.");
    public static readonly Error Conflict = new("Error.Conflict", "A conflict occurred with the current state of the resource.");
}
