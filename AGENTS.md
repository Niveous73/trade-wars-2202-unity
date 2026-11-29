# Trade Wars 2202

Unity 6 (C#) space trading game. The Editor version is pinned in `ProjectSettings/ProjectVersion.txt` (6000.3.29f1, Unity 6.3 LTS). game-ci reads that file. Keep `.github/workflows/editmode-tests.yml` on image series 4, because this editor is published as `unityci/editor:ubuntu-6000.3.29f1-linux-il2cpp-4`.

## Rules

- Write C# the way the [C# style guide for Unity 6](https://unity.com/resources/c-sharp-style-guide-unity-6) describes it. Allman braces, 4-space indents (`.editorconfig` records that for `*.cs`), braces on every control body. PascalCase for namespaces, types, and public members. camelCase for parameters and locals. Write access modifiers explicitly. Private instance fields use an `m_` prefix, constants use `k_`, and static fields use `s_`. Use `var` when the type is obvious from the right-hand side. One type per file, and the file name matches the type. No regions, no filler comments, and no unused code.
- One change at a time. Keep the change small enough to read straight through.
- Unity generates `.meta`, `.unity`, and `.prefab` files. Leave that YAML alone, including when fixing a guid or a reference. The only `ProjectSettings` file checked in before the first Editor open is `ProjectVersion.txt`. The Editor writes the rest.
- Compile and test this project with the Unity Editor and game-ci. `dotnet build` does not compile the Unity project: asmdefs, define constraints, and the Editor pipeline are the build.
- Gameplay code, ScriptableObjects, and asmdefs live under `Assets/`. `TradeWars2202.Core` sets `noEngineReferences` so the rules do not depend on `UnityEngine`. Put a Unity-facing type in a separate asmdef when a script needs the engine.
- Tests use the Unity Test Framework (`com.unity.test-framework`). EditMode tests live under `Assets/Tests/EditMode`. Add PlayMode tests under `Assets/Tests/PlayMode` in their own Editor-or-player test asmdef when a behavior needs the player loop. A behavior change ships with an EditMode test. Run the suite with `.github/workflows/editmode-tests.yml`, which calls `game-ci/unity-test-runner`.
- Assets are CC0 first. Record every added asset's title, author, source, and license in `CREDITS.md` before the file lands.

## Layout

- `Assets/Scripts/Core` — `TradeWars2202.Core`
- `Assets/Tests/EditMode` — `TradeWars2202.Core.Tests.EditMode`
- `Assets/Scenes`, `Assets/Settings`, `Assets/Art`, `Assets/Audio` — waiting for the first Editor session and later content

## Core defaults

The core is a directed sector graph, the eight classic Trade Wars 2002 port classes, and one ship. The class code is fuel ore, then organics, then equipment: B means the port buys, S means the port sells. One warp costs one turn. Trading does not cost a turn. One unit fills one hold. Unit price falls as that commodity's stock rises, and the quoted unit price applies to the whole order. A failed move or trade leaves the ship and the port unchanged.

Defaults: 20 holds, 1000 credits, 40 turns, max stock 1000, starting stock 500 on each commodity. Price bands are fuel ore 10 to 30, organics 20 to 40, and equipment 50 to 100. There is no haggle, no special (class 0) port, and no planet or combat model. Change a default only together with the EditMode test that locks it.
