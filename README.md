# .NET MAUI: a Slider keeps its old colors when they are set to null

```csharp
slider.MinimumTrackColor = Colors.Red;
slider.MaximumTrackColor = Colors.Red;
slider.ThumbColor = Colors.Red;

slider.MinimumTrackColor = null;
slider.MaximumTrackColor = null;
slider.ThumbColor = null;
```

On Android and iOS the slider stays red. A visual state, a trigger or a theme change that removes a color has no effect.

`Switch.ThumbColor` does go back to its first look.

Issue: not filed yet

## Run it

With an Android emulator running:

```sh
dotnet build -t:Run -f net11.0-android
```

With the iOS simulator, on a Mac:

```sh
dotnet build -t:Run -f net11.0-ios
```

For Material 3, delete `bin` and `obj` first, then add `-p:UseMaterial3=true`.

The page shows a Slider and a Switch in three states each: never set, red, and red then `null`.

## Expected and actual

Expected: after `null`, the slider looks like one whose colors were never set.

Actual: it looks like the red one.

Native values of the same control, before red, at red, and after `null`:

| Platform | Native value | Before | Red | After `null` |
| --- | --- | --- | --- | --- |
| iOS | `UISlider` `MinimumTrackTintColor`, `MaximumTrackTintColor`, `ThumbTintColor` | null | red | **red** |
| Android | `SeekBar` `ProgressTintList`, `ProgressBackgroundTintList` | null | red | **red** |
| Android | `SeekBar` thumb, drawn pixels | not red | red | **red** |
| Android, Material 3 | `Slider` `TrackActiveTintList`, `TrackInactiveTintList`, `ThumbTintList` | theme colors | red | **red** |
| All three | `Switch` thumb (control) | not red | red | not red |

`ci/run-android.sh true`, `ci/run-android.sh false` and `ci/run-ios.sh` run the built app, read these values and count red pixels. The workflow is green only when the slider stays red and the switch doesn't.

## Versions

- .NET SDK 11.0.100, workload set 11.0.100.1
- Microsoft.Maui.Controls 11.0.20
- Android API 36 emulator, iOS 27.2 simulator
