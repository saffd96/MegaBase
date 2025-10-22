# Runtime Framework L10 — Core (v10.1 Fixed)

Исправлено:
- `SaveModule.Register<T>` — убран `new()` constraint.
- Фаза Physics — через интерфейс `IPhysicsUpdatable` (без операторов `??` для `void`).
- RuntimeInspector — Dev‑build only, Editor скрыт.
- FlowInspector+ — только окно редактора, без DontDestroyOnLoad.

## Запуск
1) Импортируй `Assets/Scripts/Core` в проект.  
2) Создай сцену `MainScene` и добавь в Build Settings.  
3) На пустой GO: компонент `Game.App.GameRoot` → Play.  
4) Окно инспектора: **Window → Runtime Framework → Flow Inspector+**.

## Подключение модулей
Реализуй `Game.Core.Flow.IModule` (и при необходимости `IPhysicsUpdatable`).  
Регистрируй в `GameFlow.Init()` после базовых модулей.

## Сценовые адаптеры
Любой MonoBehaviour может реализовать `Game.Core.Scene.ISceneModule` и получать `FlowContext` без `Find*`/`GetComponent`.

## Сохранения
```csharp
var save = Game.Core.Flow.FlowContextLocator.Instance.Save;
save.Register<MyState>("progress", () => Capture(), s => Apply(s));
FlowContextLocator.Instance.Bus.Publish(new Game.Core.Save.SaveRequestedEvent("default"));
```
