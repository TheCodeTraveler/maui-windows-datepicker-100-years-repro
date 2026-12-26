using System.ComponentModel;

namespace DatePickerRepro;

public sealed class ViewModel(DateTime date) : INotifyPropertyChanged
{
	public event PropertyChangedEventHandler? PropertyChanged;

	public DateTime Date
	{
		get;
		set
		{
			ReproLog.Write($"view model Date written: {ReproLog.Describe(field)} -> {ReproLog.Describe(value)}");
			field = value;
			PropertyChanged?.Invoke(this, new(nameof(Date)));
		}
	} = date;
}
