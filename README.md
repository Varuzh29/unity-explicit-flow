# unity-explicit-flow

Rust-like `Option<T>` and `Result<TValue, TError>` for Unity with explicit control flow and `UnityEngine.Object` null handling.

The repository contains a Unity Package Manager package embedded in the dev project at:

```text
Explicit flow/Packages/com.varuzh.explicit-flow
```

`Explicit flow` is the Unity dev/test project. The package is embedded there so Unity treats it as mutable source during development.

The package supports Unity 2019.4 LTS and newer.

## Installation

1. Open Unity Package Manager.
2. Select **Add package from git URL**.
3. Enter:

```text
https://github.com/Varuzh29/unity-explicit-flow.git?path=Explicit%20flow/Packages/com.varuzh.explicit-flow
```

## Quick Example

```csharp
using Varuzh.ExplicitFlow;

Option<string> name = playerName.AsOption();

var displayName = name
    .Where(value => value.Length > 0)
    .Map(value => value.Trim())
    .UnwrapOr("Player");
```

```csharp
Result<int, string> result = int.TryParse(rawScore, out var score)
    ? Result<int, string>.Ok(score)
    : Result<int, string>.Err("Invalid score");

result.Match(
    ok: value => Debug.Log(value),
    err: error => Debug.LogWarning(error)
);
```

## Codex Skill

This repository includes a Codex skill for agents that help Unity projects consume Explicit Flow:

```text
ai-agents/codex/explicit-flow-unity
```

Use it when asking Codex to install the package, refactor Unity C# code from `null`/sentinel/exception-heavy flow to `Option<T>` or `Result<TValue, TError>`, or explain package usage.

Example prompt:

```text
Use $explicit-flow-unity to install and apply Explicit Flow in this Unity project.
```

## Development

Open `Explicit flow` in Unity `6000.3.7f1` or newer compatible Unity 6 editor for repository development. The package source lives at `Explicit flow/Packages/com.varuzh.explicit-flow`.
