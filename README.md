# Zoo World

A small top-down Unity simulation: animals appear, wander, bump into each other and eat each other.

**[Play in the browser](https://grafenters.github.io/zooworld/)** · [Brief](Docs/Zoo%20world_2026.pdf)

Unity 6000.6.0f1 · URP · VContainer · UniTask · Addressables · DOTween · uGUI

## Adding an animal

Most animals need no code. An animal is a combination of three independent parts:

| Part | Asset | Answers |
| --- | --- | --- |
| Role | a field of `AnimalConfig` | Who eats whom? |
| Body | variant of `Animal.prefab` | What does it look like, and how does it collide? |
| Movement | `MovementConfig` | How does it move? |

1. Create a variant of `Assets/Prefabs/Animals/Animal.prefab` and add a model and a collider.
2. Create a config with **Create → Zoo World → Animal** and pick a role, the prefab and a movement. The prefab becomes addressable when it is assigned.
3. Add it to `Assets/Configs/Game.asset`.

A new way of moving takes two classes: an `IMovement` with the logic and a `MovementConfig` that creates it. Nothing existing changes.

```csharp
public interface IMovement
{
    Vector3 NextVelocity(BodyState body, float deltaTime);
}
```

A movement only answers "what should the velocity be now?". It never touches a Rigidbody, so it is tested without a scene.

### Memory

Configs hold addressable references, so a thousand species do not mean a thousand prefabs in memory. The next animal is loaded during the pause before it appears. When the last one of a species dies, its prefab is unloaded.

Every animal is packed into its own bundle. Materials and shaders used by several animals belong to the `Shared` group, so they are not duplicated.

## Structure

```mermaid
graph TD
    Bootstrap --> Gameplay
    Bootstrap --> UI
    Bootstrap --> Core
    Gameplay --> Core
    UI --> Core
```

- **Core** holds the rules: food chain, movement, play area, randomness. No scene access.
- **Gameplay** connects the rules to physics: bodies, pooling, spawning, configs.
- **UI** shows what happened: presenters listen to `IFoodChainEvents`, views only draw.
- **Bootstrap** is the VContainer composition root, `GameLifetimeScope`.

Gameplay and UI do not reference each other. The death counter and the "Tasty!" label are independent subscribers to the same event.

## What happens on a collision

1. `AnimalBody` reports that two bodies touched.
2. `AnimalPopulation` finds the animals that own them.
3. `FoodChainRules.Resolve` returns the outcome. It is a pure function of two roles and a dice roll.
4. `EncounterResolver` applies it and raises `AnimalEaten`.

Physics reports every contact from both sides. The second report is ignored because one of the animals is already dead.

## Decisions

- **Predator against predator:** the winner is random.
- **Randomness is seeded** in `Game.asset`. Every consumer gets its own fork, so the spawn order does not depend on collisions or frame rate.
- **Jumps are ballistic.** The launch velocity is computed from distance, height and gravity, so frogs still collide in mid-air.
- **Snakes steer** towards their heading with limited acceleration, so a push stays visible.
- **Leaving the screen** reflects the direction back. The bounds come from the camera and follow the window size.

## Tests

The project was written test-first: contracts and failing tests, then the implementation. The commit history shows each step, and [CLAUDE.md](CLAUDE.md) lists the rules given to the AI agents that worked on it.

- **EditMode:** rules, movement, population, presenters.
- **PlayMode:** real physics, pooling, spawning, and a one-minute run of the game scene.

```
unity test --mode EditMode
unity test --mode PlayMode
```

## Build

```
unity build --profile "Assets/Settings/Build Profiles/WebGL.asset" --output Builds/WebGL
```

The contents of `Builds/WebGL` are published from the `gh-pages` branch.
