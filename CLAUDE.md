# Zoo World

Unity 6 test task. The brief is in `Docs/Zoo world_2026.pdf`. Target platform: WebGL.

## Process

1. TDD. Contracts (signatures without logic) and failing tests come first. A different agent writes the implementation.
2. The implementing agent never edits tests or test assemblies. If a test looks wrong, it stops and reports why.
3. Logic is covered by EditMode tests, physics by PlayMode tests. Scene, prefabs and layout are checked by eye.

Run tests with the editor closed:

    unity test --mode EditMode
    unity test --mode PlayMode

## Code

- No comments. Names and structure explain the code.
- One class, struct, interface or enum per file, 500 lines at most.
- Prefer pure functions. Time and randomness are passed in, side effects stay at the Unity boundary.
- Prefer composition to inheritance.
- High cohesion, low coupling, SOLID. Break two-way dependencies with events and interfaces.
- No static mutable state: domain reload on entering play mode is disabled.
- No ECS.

## Assemblies

| Assembly | Responsibility | Depends on |
| --- | --- | --- |
| `ZooWorld.Core` | Rules and movement, no scene access | nothing |
| `ZooWorld.Tweening` | Single seam for animation, to be replaced by DOTween | UniTask |
| `ZooWorld.Gameplay` | Physics bodies, configs, spawning | Core, Tweening |
| `ZooWorld.UI` | uGUI views and presenters | Core, Tweening |
| `ZooWorld.Bootstrap` | VContainer composition root | all of the above |

Gameplay and UI do not know about each other.

## Randomness

All randomness comes from `IRandom`, seeded in `GameConfig`. Each consumer receives its own fork, so one system cannot shift the sequence of another. Never use `UnityEngine.Random`.
