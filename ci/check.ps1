# Passes only when the bug shows, the control is clean and the workaround works
# usage: check.ps1 -Results <folder with the logs of run.ps1>
param([string]$Results)

# WinUI's default range starts on January 1, 100 years ago
$earliestDefaultDate = '{0}-01-01' -f ([DateTime]::UtcNow.Year - 100)
$script:failed = $false

function Test-Case($description, $case, $keptDate) {
    $log = "$Results/$case.log"
    $pattern = " RESULT .* control=$keptDate viewModel=$keptDate "
    $passed = (Test-Path $log) -and
        (Select-String -Path $log -Pattern $pattern -Quiet) -and
        (Select-String -Path $log -Pattern ' DONE$' -Quiet)
    if ($passed) { "OK   $description" }
    else {
        "FAIL $description"
        $script:failed = $true
    }
}

Test-Case "BUG: 1900-01-01 becomes $earliestDefaultDate in the control and the view model" '1900' $earliestDefaultDate
Test-Case "BUG: 1920-05-17 becomes $earliestDefaultDate in the control and the view model" '1920' $earliestDefaultDate
Test-Case 'CONTROL: 1950-01-01 is kept' '1950' '1950-01-01'
Test-Case 'FIX: with the limits mapped before Date, 1900-01-01 is kept' '1900-workaround' '1900-01-01'
Test-Case 'FIX: with the limits mapped before Date, 1920-05-17 is kept' '1920-workaround' '1920-05-17'

if ($script:failed) { exit 1 }
