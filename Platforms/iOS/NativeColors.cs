using System.Globalization;
using CoreGraphics;
using UIKit;

namespace Repro;

public static class NativeColors
{
	public static string Describe(VisualElement element) => element.Handler?.PlatformView switch
	{
		UISlider slider => $"nativeView=UISlider minimumTrack={Hex(slider.MinimumTrackTintColor)} maximumTrack={Hex(slider.MaximumTrackTintColor)} thumb={Hex(slider.ThumbTintColor)} redPixels={CountRedPixels(slider)}",
		UISwitch toggle => $"nativeView=UISwitch thumb={Hex(toggle.ThumbTintColor)} redPixels={CountRedPixels(toggle)}",
		var other => throw new InvalidOperationException($"Unexpected native view: {other}")
	};

	static string Hex(UIColor? color)
	{
		if (color is null)
		{
			return "null";
		}

		color.GetRGBA(out var red, out var green, out var blue, out var alpha);

		return string.Create(CultureInfo.InvariantCulture, $"#{ToByte(alpha):X2}{ToByte(red):X2}{ToByte(green):X2}{ToByte(blue):X2}");
	}

	static byte ToByte(nfloat component) => (byte)Math.Clamp((double)component * 255, 0, 255);

	static int CountRedPixels(UIView view)
	{
		using var renderer = new UIGraphicsImageRenderer(view.Bounds.Size, new UIGraphicsImageRendererFormat { Scale = 1 });
		using var image = renderer.CreateImage(_ => view.DrawViewHierarchy(view.Bounds, afterScreenUpdates: true));

		var width = (int)view.Bounds.Width;
		var height = (int)view.Bounds.Height;
		var pixels = new byte[width * height * 4];

		using var colorSpace = CGColorSpace.CreateDeviceRGB();
		using var context = new CGBitmapContext(pixels, width, height, 8, width * 4, colorSpace, CGImageAlphaInfo.PremultipliedLast);
		context.DrawImage(new CGRect(0, 0, width, height), image.CGImage!);

		var redPixels = 0;
		for (var index = 0; index < pixels.Length; index += 4)
		{
			if (pixels[index] > 200 && pixels[index + 1] < 70 && pixels[index + 2] < 70)
			{
				redPixels++;
			}
		}

		return redPixels;
	}
}
