using System.Diagnostics;
using System.Globalization;
using Microsoft.Maui.Handlers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace DatePickerRepro;

// Only logs: nothing here changes what the DatePicker does
static class NativeDatePicker
{
	static bool isWatching;

	public static void LogDateChanges() =>
		DatePickerHandler.Mapper.PrependToMapping(nameof(IDatePicker.Date), static (handler, _) =>
		{
			if (isWatching)
			{
				return;
			}

			isWatching = true;
			ReproLog.Write($"native before Date is mapped: {DescribeRange(handler.PlatformView)}");
			handler.PlatformView.DateChanged += static (sender, e) =>
				ReproLog.Write($"native DateChanged {Describe(e.OldDate)} -> {Describe(e.NewDate)}, {DescribeRange(sender)}");
		});

	public static string Describe(Microsoft.Maui.Controls.DatePicker datePicker) =>
		datePicker.Handler?.PlatformView is CalendarDatePicker platformView
			? $"nativeDate={Describe(platformView.Date)} {DescribeRange(platformView)} shownText=\"{ReadShownDate(platformView)}\""
			: "no native control";

	public static string DescribeWindowsAppSdk()
	{
		var winUiPath = Path.Combine(AppContext.BaseDirectory, "Microsoft.UI.Xaml.dll");
		return File.Exists(winUiPath) ? $"Microsoft.UI.Xaml.dll={FileVersionInfo.GetVersionInfo(winUiPath).ProductVersion}" : "Microsoft.UI.Xaml.dll is not beside the app";
	}

	static string DescribeRange(CalendarDatePicker platformView) =>
		$"nativeMinDate={Describe(platformView.MinDate)} nativeMaxDate={Describe(platformView.MaxDate)}";

	static string Describe(DateTimeOffset? date) => date is DateTimeOffset value ? value.ToString("yyyy-MM-ddTHH:mmzzz", CultureInfo.InvariantCulture) : "null";

	// The text the user reads, without the invisible direction marks Windows adds to it
	static string? ReadShownDate(DependencyObject element)
	{
		if (element is TextBlock { Name: "DateText" } textBlock)
		{
			return string.Concat(textBlock.Text.Where(static character => char.GetUnicodeCategory(character) is not UnicodeCategory.Format));
		}

		return Enumerable.Range(0, VisualTreeHelper.GetChildrenCount(element))
			.Select(index => ReadShownDate(VisualTreeHelper.GetChild(element, index)))
			.FirstOrDefault(static text => text is not null);
	}
}
