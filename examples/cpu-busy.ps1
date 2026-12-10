# WinConsolesToTray label "CPU\nLOAD"
# Busy loop for 20 seconds: watch the icon background go from dark to red.
Write-Host "Burning one CPU core for 20 seconds..."
$end = (Get-Date).AddSeconds(20)
$x = 0
while ((Get-Date) -lt $end) { $x++ }
Write-Host "Done, $x iterations. Idle now."
Start-Sleep -Seconds 3600
