---
name: explicit-flow-unity
description: Use when Codex helps a Unity project consume the com.varuzh.explicit-flow package, install it from GitHub, refactor Unity C# code to Option<T> or Result<TValue, TError>, replace null/sentinel/exception-heavy flow with explicit flow, or explain how to use the package API.
---

# Explicit Flow Unity

Use this skill when helping a Unity project use the `com.varuzh.explicit-flow` package.

## Install The Package

Install through Unity Package Manager:

1. Open Package Manager.
2. Select **Add package from git URL**.
3. Enter:

```text
https://github.com/Varuzh29/unity-explicit-flow.git?path=Explicit%20flow/Packages/com.varuzh.explicit-flow
```

Minimum supported Unity version: `2019.4`.

After install, use:

```csharp
using Varuzh.ExplicitFlow;
```

## Choose Option Or Result

- Prefer `Option<T>` for possibly absent values.
- Prefer `Result<TValue, TError>` for operations that can fail with a useful error value.
- Do not use `Result<T, E>` for normal absence when there is no error to report; use `Option<T>`.
- Do not use `Option<T>` when the caller needs to know why the operation failed; use `Result<T, E>`.

## Option<T> Patterns

Create options from known non-null values:

```csharp
Option<T>.Some(value);
```

Create empty or nullable-aware options:

```csharp
Option<T>.None;
Option<T>.FromNullable(value);
value.AsOption();
nullableValue.AsOption();
```

Use `Some(value)` only when `value` must be non-null. Use `FromNullable(value)` or `AsOption()` when `null` should become `None`.

Prefer explicit consumption instead of direct null checks:

```csharp
var label = target.AsOption()
    .Where(go => go.activeInHierarchy)
    .Map(go => go.name)
    .UnwrapOr("No target");
```

Use `Match` when both branches matter:

```csharp
target.AsOption().Match(
    some: go => Debug.Log(go.name),
    none: () => Debug.LogWarning("Missing target")
);
```

## Result<TValue, TError> Patterns

Create results with:

```csharp
Result<TValue, TError>.Ok(value);
Result<TValue, TError>.Err(error);
```

Use `Match`, `Map`, `MapErr`, `AndThen`, and `OrElse` to keep success/failure branches explicit:

```csharp
Result<int, string> ParseScore(string raw)
{
    return int.TryParse(raw, out var score)
        ? Result<int, string>.Ok(score)
        : Result<int, string>.Err("Invalid score");
}
```

Chain fallible operations with `AndThen`:

```csharp
LoadConfig()
    .AndThen(ParseConfig)
    .Match(
        ok: ApplyConfig,
        err: error => Debug.LogError(error)
    );
```

## UnityEngine.Object Null Semantics

Unity destroyed objects compare equal to `null`. Preserve these package semantics:

- `Option<T>` treats `null` and destroyed `UnityEngine.Object` values as `None`.
- `Option<T>` re-checks stored Unity object values when `IsSome`/`IsNone` are evaluated.
- `Result<TValue, TError>` rejects `null` or destroyed Unity objects at `Ok(...)`/`Err(...)` creation.
- `Result<TValue, TError>` keeps its `Ok`/`Err` state stable after creation.
- `Result.Ok()` and `Result.Err()` convert through `Option<T>.FromNullable(...)`, so destroyed Unity objects become `None` during conversion.

When wrapping Unity objects:

```csharp
Option<GameObject> maybeTarget = target.AsOption();
```

Avoid:

```csharp
Option<GameObject>.Some(target);
```

unless `target` is guaranteed alive and non-null.

## Refactoring Guidance

When refactoring consumer code:

- Replace repeated `if (x == null)` checks with `AsOption()`, `FromNullable(...)`, `Match`, `IfSome`, or `IfNone`.
- Replace methods that return `null` on failure with `Option<T>` if absence is enough.
- Replace methods that throw for expected validation/load/parse failures with `Result<TValue, TError>`.
- Keep exceptions for programmer errors and truly exceptional runtime failures.
- Keep Unity lifecycle code readable; avoid over-chaining when `Match` or a small local variable is clearer.
- Do not edit the package source in a consumer project unless the user explicitly asks to vendor or fork it.

## Consumer Tests

When adding package usage to a Unity project, add tests around the consumer behavior, not the package internals.

Test:

- `None` paths for missing Unity references.
- `Err` paths for expected validation/load/parse failures.
- Destroyed `UnityEngine.Object` behavior when the consumer stores object references across frames or lifecycle events.
- User-facing behavior after replacing exceptions or sentinel values.

If Unity CLI is available, run the project’s EditMode tests. If it is unavailable, report that limitation and still run static checks on changed C# files and Unity manifests.
