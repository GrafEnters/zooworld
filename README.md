# Zoo World

Животные появляются, бродят, сталкиваются и едят друг друга.

**[Играть в браузере](https://grafenters.github.io/zooworld/)** · [Задание](Docs/Zoo%20world_2026.pdf)

Unity 6000.6.0f1, URP, VContainer, UniTask, Addressables, DOTween, uGUI

## Как добавить животное

Животное собирается из трёх независимых частей: роль (кто кого ест), тело (префаб) и движение.

1. Сделайте вариант префаба `Assets/Prefabs/Animals/Animal.prefab`: добавьте модель и коллайдер.
2. В папке `Assets/Configs/Animals` создайте конфиг **Create → Zoo World → Animal** и выберите роль, префаб и движение.

Код и общие списки менять не нужно: игра сама загружает все конфиги из папки. Чтобы убрать животное из игры, снимите в его конфиге флаг **Is Enabled**.

Новый способ движения — это два класса: логика `IMovement` и `MovementConfig` с её настройками.

```csharp
public interface IMovement {
    Vector3 NextVelocity(BodyState body, float deltaTime);
}
```

## Как устроен код

| Сборка | За что отвечает |
| --- | --- |
| `Core` | Правила: пищевая цепь, движение, случайность. Не обращается к сцене |
| `Gameplay` | Физика, конфиги, загрузка и появление животных |
| `UI` | Счётчик погибших и надпись «Tasty!» |
| `Bootstrap` | Связывает всё через VContainer |

`Gameplay` и `UI` зависят от `Core` и не знают друг о друге. Интерфейс узнаёт о съеденных животных из событий `IFoodChainEvents`.

- **Память.** Префаб загружается, когда животное понадобилось, и выгружается, когда погибло последнее животное этого вида.
- **Случайность.** Зерно задано в `Assets/Configs/Game.asset`. С одним зерном и одним набором включённых животных порядок появления всегда одинаков.
- **Хищник против хищника.** Победитель случаен.

## Тесты и сборка

```
unity test --mode EditMode
unity test --mode PlayMode
unity build --profile "Assets/Settings/Build Profiles/WebGL.asset" --output Builds/WebGL
```

Правила, по которым проект писали с ИИ-агентами, — в [CLAUDE.md](CLAUDE.md).
