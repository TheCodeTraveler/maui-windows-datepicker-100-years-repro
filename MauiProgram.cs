using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;

namespace DatePickerRepro;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		if (ReproCase.Current.AppliesWorkaround)
		{
			MapDateLimitsBeforeDate();
		}

		// Prepended last, so it runs first and sees the native limits as they are before the workaround
		NativeDatePicker.LogDateChanges();

		return MauiApp.CreateBuilder().UseMauiApp<App>().Build();
	}

	// The workaround: give the native control its date limits before it gets the date
	static void MapDateLimitsBeforeDate() =>
		DatePickerHandler.Mapper.PrependToMapping(nameof(IDatePicker.Date), static (handler, datePicker) =>
		{
			handler.PlatformView.UpdateMinimumDate(datePicker);
			handler.PlatformView.UpdateMaximumDate(datePicker);
		});
}

public class App : Application
{
	protected override Window CreateWindow(IActivationState? activationState) => new(new MainPage()) { Width = 700, Height = 500 };
}
