namespace Nemeia.Kanban.Application.Common.Models
{
    public class Result
    {
        public bool IsSuccess { get; }

        public bool IsFailure => !IsSuccess;

        public Error Error { get; }

        protected Result(bool isSuccess, Error error)
        {
            if (isSuccess && error != Error.None ||
                !isSuccess && error == Error.None)
            {
                throw new ArgumentException(
                    "Invalid result state.");
            }

            IsSuccess = isSuccess;
            Error = error;
        }

        public static Result Success() =>
            new(true, Error.None);

        public static Result Failure(Error error) =>
            new(false, error);

        public static Result<T> Success<T>(T value) =>
            Result<T>.Success(value);

        public static Result<T> Failure<T>(Error error) =>
            Result<T>.Failure(error);
    }

    public sealed class Result<T> : Result
    {
        private readonly T? _value;

        public T Value => IsSuccess
            ? _value!
            : throw new InvalidOperationException(
                "A failed result has no value.");

        private Result(
            T? value,
            bool isSuccess,
            Error error)
            : base(isSuccess, error)
        {
            _value = value;
        }

        public static Result<T> Success(T value) =>
            new(value, true, Error.None);

        public new static Result<T> Failure(Error error) =>
            new(default, false, error);
    }
}
