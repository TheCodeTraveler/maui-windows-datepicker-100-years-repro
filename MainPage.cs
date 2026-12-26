using System.Reflection;

namespace DatePickerRepro;

public class MainPage : ContentPage
{
	readonly ViewModel viewModel = new(ReproCase.Current.Date);
	readonly DatePicker datePicker = new() { HorizontalOptions = LayoutOptions.Start };
	readonly Label resultLabel = new() { FontSize = 18 };

	public MainPage()
	{
		ReproLog.Write($"START maui={typeof(DatePicker).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion} os={Environment.OSVersion.Version} timeZone={TimeZoneInfo.Local.Id} culture={System.Globalization.CultureInfo.CurrentCulture.Name} {NativeDatePicker.DescribeWindowsAppSdk()}");

		// MinimumDate and MaximumDate are left at their defaults
		datePicker.SetBinding(DatePicker.DateProperty, static (ViewModel model) => model.Date, BindingMode.TwoWay, source: viewModel);
		resultLabel.Text = $"Expected: {ReproLog.Describe(ReproCase.Current.Date)}";

		Content = new VerticalStackLayout
		{
			Padding = 40,
			Spacing = 16,
			Children = { datePicker, resultLabel }
		};
		Loaded += OnPageLoaded;
	}

	async void OnPageLoaded(object? sender, EventArgs e)
	{
		Loaded -= OnPageLoaded;

		// Gives the native control time to raise its events
		await Task.Delay(TimeSpan.FromSeconds(2));

		resultLabel.Text = $"""
			Case: {ReproCase.Current.Name}
			Expected: {ReproLog.Describe(ReproCase.Current.Date)}
			Observed DatePicker.Date: {ReproLog.Describe(datePicker.Date)}
			Observed view model Date: {ReproLog.Describe(viewModel.Date)}
			""";

		if (!ReproLog.IsAutomatedRun)
		{
			return;
		}

		ReproLog.Write($"RESULT expected={ReproLog.Describe(ReproCase.Current.Date)} control={ReproLog.Describe(datePicker.Date)} viewModel={ReproLog.Describe(viewModel.Date)} MinimumDate={ReproLog.Describe(datePicker.MinimumDate)} MaximumDate={ReproLog.Describe(datePicker.MaximumDate)} {NativeDatePicker.Describe(datePicker)}");
		ReproLog.Write("PICTURE");

		// The script takes its picture during this delay
		await Task.Delay(TimeSpan.FromSeconds(5));
		ReproLog.Write("DONE");
		Environment.Exit(0);
	}
}
