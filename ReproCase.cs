using System.Globalization;

namespace DatePickerRepro;

public sealed record ReproCase(string Name, DateTime Date, bool AppliesWorkaround)
{
	// Without REPRO_CASE, a run by hand shows the bug
	public static ReproCase Current { get; } = Create(Environment.GetEnvironmentVariable("REPRO_CASE") ?? "1900");

	static ReproCase Create(string name) => name switch
	{
		"1900" => new(name, new DateTime(1900, 1, 1), AppliesWorkaround: false),
		"1920" => new(name, new DateTime(1920, 5, 17), AppliesWorkaround: false),
		"1950" => new(name, new DateTime(1950, 1, 1), AppliesWorkaround: false),
		"1900-workaround" => new(name, new DateTime(1900, 1, 1), AppliesWorkaround: true),
		"1920-workaround" => new(name, new DateTime(1920, 5, 17), AppliesWorkaround: true),
		_ => throw new InvalidOperationException($"Unknown REPRO_CASE: {name}")
	};
}

public static class ReproLog
{
	// An unpackaged Windows app has no console, so the automated run passes a file
	static readonly string? filePath = Environment.GetEnvironmentVariable("REPRO_LOG");

	public static bool IsAutomatedRun => filePath is not null;

	public static void Write(string message)
	{
		if (filePath is not null)
		{
			File.AppendAllText(filePath, $"REPRO {ReproCase.Current.Name} {message}{Environment.NewLine}");
		}
	}

	public static string Describe(DateTime? date) => date is DateTime value ? value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : "null";
}
