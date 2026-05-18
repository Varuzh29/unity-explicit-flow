# Explicit Flow API

Explicit Flow provides two small value types in the `Varuzh.ExplicitFlow` namespace:

- `Option<TValue>` represents either `Some(value)` or `None`.
- `Result<TValue, TError>` represents either `Ok(value)` or `Err(error)`.

Both types are `readonly struct` values and are intended for explicit control flow in Unity gameplay and tooling code.

## Option<TValue>

Create options with `Option<T>.Some(value)`, `Option<T>.None`, `Option<T>.FromNullable(value)`, or the `AsOption()` extension method.

`Some(null)` throws `ArgumentNullException`. `FromNullable(null)` returns `None`.

Use these methods to consume and transform options:

- `Unwrap()`, `Expect(message)`, `UnwrapOr(fallback)`, `UnwrapOrElse(factory)`
- `Map(mapper)`, `AndThen(binder)`, `Where(predicate)`
- `Or(fallback)`, `OrElse(factory)`
- `Match(...)`, `IfSome(action)`, `IfNone(action)`
- `Inspect(action)`, `InspectNone(action)`

All delegate parameters are validated eagerly and throw `ArgumentNullException` when `null`.

## Result<TValue, TError>

Create results with `Result<TValue, TError>.Ok(value)` and `Result<TValue, TError>.Err(error)`.

`Ok(null)` and `Err(null)` throw `ArgumentNullException`. A default/uninitialized result is invalid for all consuming APIs and throws `InvalidOperationException`.

Use these methods to consume and transform results:

- `Unwrap()`, `UnwrapErr()`, `Expect(message)`, `ExpectErr(message)`
- `UnwrapOr(fallback)`, `UnwrapOrElse(factory)`
- `Map(mapper)`, `MapErr(mapper)`, `AndThen(binder)`, `OrElse(factory)`
- `Match(...)`, `IfOk(action)`, `IfErr(action)`
- `Inspect(action)`, `InspectErr(action)`
- `Ok()` and `Err()` to convert the active side to `Option<T>`

Use `Flatten()` on `Result<Result<TValue, TError>, TError>` to collapse nested results.

## UnityEngine.Object null handling

Unity overloads null comparison for destroyed `UnityEngine.Object` instances. Explicit Flow treats those references as absent when checking for null.

`Option<T>` checks the stored value every time `IsSome` is evaluated, so an option holding a destroyed Unity object becomes `None`.

`Result<TValue, TError>` validates `Ok(...)` and `Err(...)` at creation time and keeps its `Ok` or `Err` state stable. When converting through `Ok()` or `Err()`, the returned option uses `Option<T>.FromNullable(...)`, so destroyed Unity objects convert to `None`.
