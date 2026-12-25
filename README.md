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

Issue: https://github.com/dotnet/maui/issues/42444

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

The page shows a Slider and a Switch in three states each: never set, red, and red then `null`. One more Slider has the suggested fix.

## Expected and actual

Expected: after `null`, the slider looks like one whose colors were never set.

Actual: it looks like the red one.

Native values of the same control, before red, at red, and after `null`:

| Platform | Native value | Before | Red | After `null` | With the suggested fix |
| --- | --- | --- | --- | --- | --- |
| iOS | `UISlider` `MinimumTrackTintColor`, `MaximumTrackTintColor`, `ThumbTintColor` | null | red | **red** | null |
| Android | `SeekBar` `ProgressTintList`, `ProgressBackgroundTintList` | null | red | **red** | null |
| Android | `SeekBar` thumb, drawn pixels | not red | red | **red** | not red |
| Android, Material 3 | `Slider` `TrackActiveTintList`, `TrackInactiveTintList`, `ThumbTintList` | theme colors | red | **red** | theme colors |
| All three | `Switch` thumb (control) | not red | red | not red | |

On Android the fixed slider's pixels are also identical to those of a slider that never had a color.

The fix is in `SliderColorsFix.cs` ([Android](Platforms/Android/SliderColorsFix.cs), [iOS](Platforms/iOS/SliderColorsFix.cs)). It uses the handler mappers, so an app can use it as a workaround.

`ci/run-android.sh true`, `ci/run-android.sh false` and `ci/run-ios.sh` run the built app, read these values and count red pixels. The workflow is green only when the slider stays red, and the fixed slider and the switch don't.

## Versions

- .NET SDK 11.0.100, workload set 11.0.100.1
- Microsoft.Maui.Controls 11.0.20
- Android API 36 emulator, iOS 27.2 simulator
