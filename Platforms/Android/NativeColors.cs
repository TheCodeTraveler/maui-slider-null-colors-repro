using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Android.Content.Res;
using Android.Graphics;
using Android.Graphics.Drawables;
using AndroidX.AppCompat.Widget;
using MaterialSlider = Google.Android.Material.Slider.Slider;
using NativeView = Android.Views.View;
using SeekBar = Android.Widget.SeekBar;

namespace Repro;

public static class NativeColors
{
	public static string Describe(VisualElement element) => element.Handler?.PlatformView switch
	{
		MaterialSlider slider => $"nativeView=MaterialSlider minimumTrack={Hex(slider.TrackActiveTintList)} maximumTrack={Hex(slider.TrackInactiveTintList)} thumb={Hex(slider.ThumbTintList)} redPixels={CountRedPixels(slider)} drawing={HashDrawing(slider)}",
		SeekBar seekBar => $"nativeView=SeekBar minimumTrack={Hex(seekBar.ProgressTintList)} maximumTrack={Hex(seekBar.ProgressBackgroundTintList)} thumbRedPixels={CountRedPixels(seekBar.Thumb!)} redPixels={CountRedPixels(seekBar)} drawing={HashDrawing(seekBar)}",
		SwitchCompat toggle => $"nativeView={toggle.Class.SimpleName} thumbRedPixels={CountRedPixels(toggle.ThumbDrawable!)} redPixels={CountRedPixels(toggle)} drawing={HashDrawing(toggle)}",
		var other => throw new InvalidOperationException($"Unexpected native view: {other}")
	};

	static string Hex(ColorStateList? colors) => colors is null ? "null" : "#" + colors.DefaultColor.ToString("X8", CultureInfo.InvariantCulture);

	static int CountRedPixels(NativeView view) => CountRedPixels(view.Width, view.Height, view.Draw);

	// The default thumb drawable doesn't report its color filter, so it is drawn alone
	static int CountRedPixels(Drawable thumb) => CountRedPixels(thumb.Bounds.Width(), thumb.Bounds.Height(), canvas =>
	{
		canvas.Translate(-thumb.Bounds.Left, -thumb.Bounds.Top);
		thumb.Draw(canvas);
	});

	static int CountRedPixels(int width, int height, Action<Canvas> draw) => Draw(width, height, draw)
		.Count(static argb => ((argb >> 24) & 0xFF) > 40 && ((argb >> 16) & 0xFF) > 200 && ((argb >> 8) & 0xFF) < 70 && (argb & 0xFF) < 70);

	static string HashDrawing(NativeView view) =>
		Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(Draw(view.Width, view.Height, view.Draw).AsSpan())))[..8];

	static int[] Draw(int width, int height, Action<Canvas> draw)
	{
		using var bitmap = Bitmap.CreateBitmap(width, height, Bitmap.Config.Argb8888!);
		using var canvas = new Canvas(bitmap);
		draw(canvas);

		var pixels = new int[width * height];
		bitmap.GetPixels(pixels, 0, width, 0, 0, width, height);

		return pixels;
	}
}
