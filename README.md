# Stride FPS Prototype

**Work in progress: this project does not yet provide a verified playable game.** It was created from the official Stride FPS starter. The local Debug build succeeds, but gameplay scripts and the editable scene are unfinished; gameplay, editor, performance and fresh-clone runtime acceptance tests have not been completed.

## Requirements

- Windows and .NET 10 SDK.
- Stride Game Studio 4.4.5 for editing. The project references Stride NuGet packages at version 4.4.5; restoring requires NuGet access.
- Install the [official Stride CLI and SDK](https://www.stride3d.net/) or Game Studio, then open the project in Game Studio. Editor compatibility has not yet been verified.

## Build and launch

From the repository root:

```cmd
dotnet restore Stride_FPS_Prototype.slnx
dotnet build Stride_FPS_Prototype.slnx -c Debug
scripts\run.cmd
```

Alternatively run `scripts\build.cmd`. Launch requires a successful build; the generated executable is expected under `Bin\Windows\Debug\`. These commands are not yet verified on a fresh clone.

## Previous build errors

The initial published work-in-progress commit failed to build with the errors below. They were corrected in a subsequent commit; a local Debug build now succeeds:

- CS0103: `Enabled` is not defined in `Stride_FPS_Prototype.Game/Gameplay/Keycard.cs:49` and `EnemyController.cs:101`.
- CS0117: `GamePadButton.LeftStickClick` is not defined in `Stride_FPS_Prototype.Game/Player/PlayerInput.cs:163`.

NuGet also reported moderate and high security advisories (NU1902/NU1903) for the transitive dependency `SixLabors.ImageSharp` 3.1.12. Review and remediate these before distributing a build.

## Project contents

- `Assets/`: editable native Stride assets and scene.
- `Resources/`: source models, textures and other starter resources.
- `Stride_FPS_Prototype.Game/`: C# gameplay scripts and asset package.
- `Stride_FPS_Prototype.Windows/`: Windows launcher project.
- `scripts/`: Windows build and launch helpers.

See [asset provenance](ASSET-PROVENANCE.md) and [third-party notices](THIRD-PARTY-NOTICES.md). The asset-level license audit is incomplete. The intended reusable prefabs, independently launchable build, end-to-end gameplay and editor acceptance checks remain unfinished.
