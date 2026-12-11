# WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
# SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
# Copyright (c) 2026 Telemok
# SPDX-License-Identifier: MIT

# WinConsolesToTray label "CPU\nLOAD"
# Busy loop for 20 seconds: watch the icon background go from dark to red.
Write-Host "Burning one CPU core for 20 seconds..."
$end = (Get-Date).AddSeconds(20)
$x = 0
while ((Get-Date) -lt $end) { $x++ }
Write-Host "Done, $x iterations. Idle now."
Start-Sleep -Seconds 3600
