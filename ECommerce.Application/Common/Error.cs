namespace ECommerce.Application.Common
{
    public enum ErrorType
    {
        Failure = 0,
        NotFound = 1,
        Validation = 2,
        Unavailable = 3
    }

    public sealed record Error(string Code, string Description, ErrorType Type)
    {
        public static readonly Error None = new(string.Empty, string.Empty, ErrorType.Failure);

        public static Error Failure(string code, string description)
            => new(code, description, ErrorType.Failure);

        public static Error NotFound(string code, string description)
            => new(code, description, ErrorType.NotFound);

        public static Error Validation(string code, string description)
            => new(code, description, ErrorType.Validation);

        public static Error Unavailable(string code, string description)
            => new(code, description, ErrorType.Unavailable);
    }
}
