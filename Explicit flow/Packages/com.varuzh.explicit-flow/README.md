# Explicit Flow

Rust-like `Option<T>` and `Result<TValue, TError>` types for Unity projects that prefer explicit success, failure, and absence handling over `null`, exceptions, or sentinel values.

Supports Unity 2019.4 LTS and newer.

## Installation

1. Open Unity Package Manager.
2. Select **Add package from git URL**.
3. Enter:

```text
https://github.com/Varuzh29/unity-explicit-flow.git?path=Explicit%20flow/Packages/com.varuzh.explicit-flow
```

## Usage

```csharp
using Varuzh.ExplicitFlow;

Option<GameObject> maybeTarget = target.AsOption();

maybeTarget
    .Where(go => go.activeInHierarchy)
    .Inspect(go => Debug.Log(go.name))
    .IfNone(() => Debug.Log("No active target"));
```

```csharp
Result<int, string> ParseScore(string raw)
{
    return int.TryParse(raw, out var score)
        ? Result<int, string>.Ok(score)
        : Result<int, string>.Err("Invalid score");
}

var label = ParseScore(input).Match(
    ok: score => $"Score: {score}",
    err: error => error
);
```

## Unity object null handling

`Option<T>` treats `null` and destroyed `UnityEngine.Object` references as `None`. A stored Unity object can become `None` after `Object.DestroyImmediate` or destruction by Unity.

`Result<TValue, TError>` validates `Ok(...)` and `Err(...)` inputs at creation time. The result tag remains stable after creation, but `Ok()` and `Err()` convert through `Option<T>` and therefore return `None` for destroyed Unity objects.

See `Documentation~/explicit-flow.md` for the full API notes.
