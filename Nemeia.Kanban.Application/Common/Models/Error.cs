namespace Nemeia.Kanban.Application.Common.Models
{
    public enum ErrorType
    {
        None,
        Validation,
        NotFound,
        Conflict,
        Unauthorized,
        Forbidden,
        Failure
    }

    public sealed record Error(
        string Code,
        string Message,
        ErrorType Type)
    {
        public static readonly Error None =
            new(string.Empty, string.Empty, ErrorType.None);

        public static Error Validation(string message) =>
            new("Validation", message, ErrorType.Validation);

        public static Error NotFound(string message) =>
            new("NotFound", message, ErrorType.NotFound);

        public static Error Conflict(string message) =>
            new("Conflict", message, ErrorType.Conflict);

        public static Error Unauthorized(string message) =>
            new("Unauthorized", message, ErrorType.Unauthorized);

        public static Error Forbidden(string message) =>
            new("Forbidden", message, ErrorType.Forbidden);

        public static Error Failure(string message) =>
            new("Failure", message, ErrorType.Failure);
    }
}
