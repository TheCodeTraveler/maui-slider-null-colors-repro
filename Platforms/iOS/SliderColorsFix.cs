using Microsoft.Maui.Handlers;

namespace Repro;

// The fix suggested in the issue, applied from app code and only to FixedSlider
public static class SliderColorsFix
{
	public static void Apply()
	{
		SliderHandler.Mapper.PrependToMapping(nameof(ISlider.MinimumTrackColor), static (handler, slider) =>
		{
			if (slider is FixedSlider { MinimumTrackColor: null })
			{
				handler.PlatformView.MinimumTrackTintColor = null;
			}
		});
		SliderHandler.Mapper.PrependToMapping(nameof(ISlider.MaximumTrackColor), static (handler, slider) =>
		{
			if (slider is FixedSlider { MaximumTrackColor: null })
			{
				handler.PlatformView.MaximumTrackTintColor = null;
			}
		});
		SliderHandler.Mapper.PrependToMapping(nameof(ISlider.ThumbColor), static (handler, slider) =>
		{
			if (slider is FixedSlider { ThumbColor: null })
			{
				handler.PlatformView.ThumbTintColor = null;
			}
		});
	}
}
