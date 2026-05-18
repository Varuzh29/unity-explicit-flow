using System;

namespace Varuzh.ExplicitFlow
{
    public readonly struct Result<TValue, TError>
    {
        private enum ResultState
        {
            Default,
            Ok,
            Err
        }

        private readonly TValue _value;
        private readonly TError _error;
        private readonly ResultState _state;

        public bool IsOk => _state == ResultState.Ok;
        public bool IsErr => _state == ResultState.Err;
        public bool IsDefault => _state == ResultState.Default;

        private Result(TValue value)
        {
            _value = value;
            _error = default;
            _state = ResultState.Ok;
        }

        private Result(TError error)
        {
            _value = default;
            _error = error;
            _state = ResultState.Err;
        }

        public static Result<TValue, TError> Ok(TValue value)
        {
            return !NullChecker.IsNull(value)
                ? new Result<TValue, TError>(value)
                : throw new ArgumentNullException(nameof(value),
                    "Use Err instead of Ok(null) or Ok(destroyed Unity object).");
        }

        public static Result<TValue, TError> Err(TError error)
        {
            return !NullChecker.IsNull(error)
                ? new Result<TValue, TError>(error)
                : throw new ArgumentNullException(nameof(error), "Err value cannot be null or destroyed Unity object.");
        }

        private void EnsureInitialized()
        {
            if (IsDefault)
                throw new InvalidOperationException(
                    "Result is default/uninitialized. Use Result<TValue, TError>.Ok(value) or Result<TValue, TError>.Err(error).");
        }

        public TValue Unwrap()
        {
            EnsureInitialized();

            return IsOk ? _value : throw new InvalidOperationException($"Called Unwrap() on Err: {_error}");
        }

        public TError UnwrapErr()
        {
            EnsureInitialized();

            return IsErr ? _error : throw new InvalidOperationException($"Called UnwrapErr() on Ok: {_value}");
        }

        public TValue Expect(string exceptionMessage)
        {
            EnsureInitialized();

            return IsOk ? _value : throw new InvalidOperationException(exceptionMessage);
        }

        public TError ExpectErr(string exceptionMessage)
        {
            EnsureInitialized();

            return IsErr ? _error : throw new InvalidOperationException(exceptionMessage);
        }

        public TValue UnwrapOr(TValue fallback)
        {
            EnsureInitialized();

            return IsOk ? _value : fallback;
        }

        public TValue UnwrapOrElse(Func<TError, TValue> fallbackFactory)
        {
            if (fallbackFactory == null) throw new ArgumentNullException(nameof(fallbackFactory));

            EnsureInitialized();

            return IsOk ? _value : fallbackFactory(_error);
        }

        public Result<TResult, TError> Map<TResult>(Func<TValue, TResult> mapper)
        {
            if (mapper == null) throw new ArgumentNullException(nameof(mapper));

            EnsureInitialized();

            return IsOk ? Result<TResult, TError>.Ok(mapper(_value)) : Result<TResult, TError>.Err(_error);
        }

        public Result<TValue, TErrorResult> MapErr<TErrorResult>(Func<TError, TErrorResult> mapper)
        {
            if (mapper == null) throw new ArgumentNullException(nameof(mapper));

            EnsureInitialized();

            return IsOk ? Result<TValue, TErrorResult>.Ok(_value) : Result<TValue, TErrorResult>.Err(mapper(_error));
        }

        public Result<TResult, TError> AndThen<TResult>(Func<TValue, Result<TResult, TError>> binder)
        {
            if (binder == null) throw new ArgumentNullException(nameof(binder));

            EnsureInitialized();

            return IsOk ? binder(_value) : Result<TResult, TError>.Err(_error);
        }

        public Result<TValue, TErrorResult> OrElse<TErrorResult>(
            Func<TError, Result<TValue, TErrorResult>> fallbackFactory)
        {
            if (fallbackFactory == null) throw new ArgumentNullException(nameof(fallbackFactory));

            EnsureInitialized();

            return IsOk ? Result<TValue, TErrorResult>.Ok(_value) : fallbackFactory(_error);
        }

        public TOut Match<TOut>(Func<TValue, TOut> ok, Func<TError, TOut> err)
        {
            if (ok == null) throw new ArgumentNullException(nameof(ok));
            if (err == null) throw new ArgumentNullException(nameof(err));

            EnsureInitialized();

            return IsOk ? ok(_value) : err(_error);
        }

        public void Match(Action<TValue> ok, Action<TError> err)
        {
            if (ok == null) throw new ArgumentNullException(nameof(ok));
            if (err == null) throw new ArgumentNullException(nameof(err));

            EnsureInitialized();

            if (IsOk) ok(_value);
            else err(_error);
        }

        public void IfOk(Action<TValue> action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));

            EnsureInitialized();

            if (IsOk) action(_value);
        }

        public void IfErr(Action<TError> action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));

            EnsureInitialized();

            if (IsErr) action(_error);
        }

        public Result<TValue, TError> Inspect(Action<TValue> action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));

            EnsureInitialized();

            if (IsOk) action(_value);

            return this;
        }

        public Result<TValue, TError> InspectErr(Action<TError> action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));

            EnsureInitialized();

            if (IsErr) action(_error);

            return this;
        }

        public Option<TValue> Ok()
        {
            EnsureInitialized();

            return IsOk ? Option<TValue>.FromNullable(_value) : Option<TValue>.None;
        }

        public Option<TError> Err()
        {
            EnsureInitialized();

            return IsErr ? Option<TError>.FromNullable(_error) : Option<TError>.None;
        }

        public override string ToString()
        {
            if (IsOk) return $"Ok({_value})";
            if (IsErr) return $"Err({_error})";
            return "Default";
        }
    }

    public static class ResultExtensions
    {
        

        public static Result<TValue, TError> Flatten<TValue, TError>(this Result<Result<TValue, TError>, TError> result)
        {
            return result.AndThen(inner => inner);
        }
    }
}