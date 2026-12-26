# .NET MAUI: `DatePicker` changes a date more than 100 years ago on Windows

```csharp
// The view model holds 1900-01-01, bound two-way to DatePicker.Date
// On Windows, in 2026, both become 1926-01-01
```

The `DatePicker` and the view model both end up with January 1 of the year 100 years back. 1900-01-01 is .NET MAUI's own default `MinimumDate`, so no setting is needed.

Issue: https://github.com/dotnet/maui/issues/42469, a follow-up to https://github.com/dotnet/maui/issues/15066.

## Run it

On Windows, with the .NET 11.0.100 SDK:

```powershell
dotnet workload install maui-windows --version 11.0.100.1
dotnet build -c Release
.\bin\Release\net11.0-windows10.0.19041.0\win-x64\DatePickerRepro.exe
```

The page shows the expected date and what `DatePicker.Date` and the view model hold.

To run another case, set `REPRO_CASE` before starting the app:

```powershell
$env:REPRO_CASE = '1900-workaround'
.\bin\Release\net11.0-windows10.0.19041.0\win-x64\DatePickerRepro.exe
```

| `REPRO_CASE` | Date | Expected | What happens (in 2026) |
| --- | --- | --- | --- |
| `1900` (default) | 1900-01-01 | 1900-01-01 | Bug: 1926-01-01 |
| `1920` | 1920-05-17 | 1920-05-17 | Bug: 1926-01-01 |
| `1950` | 1950-01-01 | 1950-01-01 | Control: kept |
| `1900-workaround` | 1900-01-01 | 1900-01-01 | Workaround: kept |
| `1920-workaround` | 1920-05-17 | 1920-05-17 | Workaround: kept |

`MinimumDate` and `MaximumDate` are left at their defaults, 1900-01-01 and 2100-12-31. The `DatePicker` is in a `VerticalStackLayout`, not in a `CollectionView`.

## Workaround

Give the native control its date limits before it gets the date ([`MauiProgram.cs`](MauiProgram.cs)):

```csharp
DatePickerHandler.Mapper.PrependToMapping(nameof(IDatePicker.Date), static (handler, datePicker) =>
{
    handler.PlatformView.UpdateMinimumDate(datePicker);
    handler.PlatformView.UpdateMaximumDate(datePicker);
});
```

## Automated run

[The workflow](.github/workflows/repro.yml) runs all five cases on a GitHub `windows-latest` runner, at UTC and `en-US`. It is green only when both bug cases show the changed date, the 1950 control keeps its date and both workaround cases keep theirs.

It uploads each case's log, with the native `MinDate` and `MaxDate` when the date changes, a picture of the screen and the package versions.

## Versions

- .NET SDK 11.0.100, workload set 11.0.100.1
- Microsoft.Maui.Controls 11.0.20
- Microsoft.WindowsAppSDK 2.5.1 (Microsoft.WindowsAppSDK.WinUI 2.3.9)
