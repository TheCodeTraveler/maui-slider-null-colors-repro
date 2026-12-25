namespace Repro;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		SliderColorsFix.Apply();

		return MauiApp.CreateBuilder().UseMauiApp<App>().Build();
	}
}

public class FixedSlider : Slider
{
}

public class App : Application
{
	protected override Window CreateWindow(IActivationState? activationState) => new(CreatePage());

	static ContentPage CreatePage()
	{
		var redSlider = new Slider { Value = 0.5 };
		SetColors(redSlider, Colors.Red);

		var resetSlider = new Slider { Value = 0.5 };
		var fixedSlider = new FixedSlider { Value = 0.5 };
		var redSwitch = new Switch { ThumbColor = Colors.Red };
		var resetSwitch = new Switch();

		var page = new ContentPage
		{
			Content = new VerticalStackLayout
			{
				Padding = 20,
				Spacing = 4,
				Children =
				{
					new Label { Text = "Slider, colors never set" }, new Slider { Value = 0.5 },
					new Label { Text = "Slider, colors red" }, redSlider,
					new Label { Text = "Slider, colors red, then null (bug)" }, resetSlider,
					new Label { Text = "Slider, colors red, then null (suggested fix)" }, fixedSlider,
					new Label { Text = "Switch, ThumbColor never set" }, new Switch(),
					new Label { Text = "Switch, ThumbColor red" }, redSwitch,
					new Label { Text = "Switch, ThumbColor red, then null (control)" }, resetSwitch
				}
			}
		};

		page.Loaded += async (_, _) =>
		{
			await Report("before", resetSlider, fixedSlider, resetSwitch);

			SetColors(resetSlider, Colors.Red);
			SetColors(fixedSlider, Colors.Red);
			resetSwitch.ThumbColor = Colors.Red;
			await Report("red", resetSlider, fixedSlider, resetSwitch);

			SetColors(resetSlider, null);
			SetColors(fixedSlider, null);
			resetSwitch.ThumbColor = null;
			await Report("after-null", resetSlider, fixedSlider, resetSwitch);

			ReproLog.Write("DONE");
		};

		return page;
	}

	static void SetColors(Slider slider, Color? color)
	{
		slider.MinimumTrackColor = color;
		slider.MaximumTrackColor = color;
		slider.ThumbColor = color;
	}

	// Reads the native views after they had time to apply and draw the change
	static async Task Report(string stage, params VisualElement[] controls)
	{
		await Task.Delay(TimeSpan.FromSeconds(1.5));
		foreach (var control in controls)
		{
			ReproLog.Write($"control={control.GetType().Name} stage={stage} {NativeColors.Describe(control)}");
		}
	}
}

public static class ReproLog
{
	public static void Write(string message)
	{
		var line = $"SLIDERCOLORS {message}";
#if ANDROID
		Android.Util.Log.Info("SLIDERCOLORS", line);
#else
		Console.WriteLine(line);
#endif
	}
}
