using System.Runtime.CompilerServices;
using Android.Content.Res;
using Android.Graphics;
using Android.Graphics.Drawables;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;
using Color = Microsoft.Maui.Graphics.Color;
using MaterialSlider = Google.Android.Material.Slider.Slider;
using SeekBar = Android.Widget.SeekBar;

namespace Repro;

// The fix suggested in the issue, applied from app code and only to FixedSlider
public static class SliderColorsFix
{
	static readonly ConditionalWeakTable<MaterialSlider, ThemeTints> themeTints = [];

	public static void Apply()
	{
		SliderHandler.Mapper.ModifyMapping(nameof(ISlider.MinimumTrackColor), static (handler, slider, updateColor) =>
		{
			if (slider is FixedSlider)
			{
				UpdateTrackColor(handler.PlatformView, global::Android.Resource.Id.Progress, slider.MinimumTrackColor);
			}
			else
			{
				updateColor?.Invoke(handler, slider);
			}
		});
		SliderHandler.Mapper.ModifyMapping(nameof(ISlider.MaximumTrackColor), static (handler, slider, updateColor) =>
		{
			if (slider is FixedSlider)
			{
				UpdateTrackColor(handler.PlatformView, global::Android.Resource.Id.Background, slider.MaximumTrackColor);
			}
			else
			{
				updateColor?.Invoke(handler, slider);
			}
		});
		SliderHandler.Mapper.PrependToMapping(nameof(ISlider.ThumbColor), static (handler, slider) =>
		{
			if (slider is FixedSlider { ThumbColor: null })
			{
				handler.UpdateValue(nameof(ISlider.ThumbImageSource));
			}
		});

		SliderHandler2.Mapper.PrependToMapping(nameof(ISlider.MinimumTrackColor), static (handler, slider) =>
		{
			var tints = GetThemeTints(handler.PlatformView);
			if (slider is FixedSlider { MinimumTrackColor: null })
			{
				handler.PlatformView.TrackActiveTintList = tints.MinimumTrack;
			}
		});
		SliderHandler2.Mapper.PrependToMapping(nameof(ISlider.MaximumTrackColor), static (handler, slider) =>
		{
			if (slider is FixedSlider { MaximumTrackColor: null })
			{
				handler.PlatformView.TrackInactiveTintList = GetThemeTints(handler.PlatformView).MaximumTrack;
			}
		});
		SliderHandler2.Mapper.PrependToMapping(nameof(ISlider.ThumbColor), static (handler, slider) =>
		{
			if (slider is FixedSlider { ThumbColor: null })
			{
				handler.PlatformView.ThumbTintList = GetThemeTints(handler.PlatformView).Thumb;
			}
		});
	}

	// A null ProgressTintList would also remove the theme's own tint and leave a white track, so this uses a color filter
	static void UpdateTrackColor(SeekBar seekBar, int layerId, Color? color)
	{
		var track = (seekBar.ProgressDrawable?.Mutate() as LayerDrawable)?.FindDrawableByLayerId(layerId);
		if (color is null)
		{
			track?.ClearColorFilter();
		}
		else
		{
			track?.SetColorFilter(new PorterDuffColorFilter(color.ToPlatform(), PorterDuff.Mode.SrcIn!));
		}
	}

	// The first call comes before MAUI sets any color, because MinimumTrackColor is mapped first
	static ThemeTints GetThemeTints(MaterialSlider slider) =>
		themeTints.GetValue(slider, static slider => new(slider.TrackActiveTintList, slider.TrackInactiveTintList, slider.ThumbTintList));

	sealed record ThemeTints(ColorStateList MinimumTrack, ColorStateList MaximumTrack, ColorStateList Thumb);
}
