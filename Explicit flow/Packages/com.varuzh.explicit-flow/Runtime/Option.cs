using System;

namespace Varuzh.ExplicitFlow
{
    public readonly struct Option<TValue>
    {
        private readonly TValue _value;
        private readonly bool _hasValue;

        public bool IsSome => _hasValue && !NullChecker.IsNull(_value);
        public bool IsNone => !IsSome;

        private Option(TValue value)
        {
            _value = value;
            _hasValue = true;
        }

        public static Option<TValue> Some(TValue value)
        {
            if (NullChecker.IsNull(value))
            {
                throw new ArgumentNullException(nameof(value),
                    "Use None instead of Some(null) or Some(destroyed Unity object).");
            }

            return new Option<TValue>(value);
        }

        public static Option<TValue> None => default;

        public static Option<TValue> FromNullable(TValue value)
        {
            return !NullChecker.IsNull(value) ? new Option<TValue>(value) : None;
        }

        public TValue Unwrap()
        {
            return IsSome ? _value : throw new InvalidOperationException("Called Unwrap() on None.");
        }

        public TValue Expect(string exceptionMessage)
        {
            return IsSome ? _value : throw new InvalidOperationException(exceptionMessage);
        }

        public TValue UnwrapOr(TValue fallback)
        {
            return IsSome ? _value : fallback;
        }

        public TValue UnwrapOrElse(Func<TValue> fallbackFactory)
        {
            if (fallbackFactory == null) throw new ArgumentNullException(nameof(fallbackFactory));

            return IsSome ? _value : fallbackFactory();
        }

        public Option<TResult> Map<TResult>(Func<TValue, TResult> mapper)
        {
            if (mapper == null) throw new ArgumentNullException(nameof(mapper));

            return IsSome ? Option<TResult>.FromNullable(mapper(_value)) : Option<TResult>.None;
        }

        public Option<TResult> AndThen<TResult>(Func<TValue, Option<TResult>> binder)
        {
            if (binder == null) throw new ArgumentNullException(nameof(binder));

            return IsSome ? binder(_value) : Option<TResult>.None;
        }

        public Option<TValue> Where(Func<TValue, bool> predicate)
        {
            if (predicate == null) throw new ArgumentNullException(nameof(predicate));

            if (IsSome) return predicate(_value) ? this : None;

            return None;
        }

        public Option<TValue> Or(Option<TValue> fallback)
        {
            return IsSome ? this : fallback;
        }

        public Option<TValue> OrElse(Func<Option<TValue>> fallback)
        {
            if (fallback == null) throw new ArgumentNullException(nameof(fallback));
            return IsSome ? this : fallback();
        }

        public TOut Match<TOut>(Func<TValue, TOut> some, Func<TOut> none)
        {
            if (some == null) throw new ArgumentNullException(nameof(some));
            if (none == null) throw new ArgumentNullException(nameof(none));

            return IsSome ? some(_value) : none();
        }

        public void Match(Action<TValue> some, Action none)
        {
            if (some == null) throw new ArgumentNullException(nameof(some));
            if (none == null) throw new ArgumentNullException(nameof(none));

            if (IsSome) some(_value);
            else none();
        }

        public void IfSome(Action<TValue> action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));

            if (IsSome) action(_value);
        }

        public void IfNone(Action action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));

            if (IsNone) action();
        }

        public Option<TValue> Inspect(Action<TValue> action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));

            if (IsSome) action(_value);
            return this;
        }

        public Option<TValue> InspectNone(Action action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));

            if (IsNone) action();
            return this;
        }

        public override string ToString()
        {
            return IsSome ? $"Some({_value})" : "None";
        }
    }

    public static class OptionExtensions
    {
        public static Option<T> AsOption<T>(this T value)
        {
            return Option<T>.FromNullable(value);
        }

        public static Option<T> AsOption<T>(this T? value) where T : struct
        {
            return value.HasValue ? Option<T>.Some(value.Value) : Option<T>.None;
        }
    }
}