REM WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
REM SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
REM Copyright (c) 2026 Telemok
REM SPDX-License-Identifier: MIT

@echo off
rem WinConsolesToTray label "MENU"
rem "timeout" and "choice" need a real console, so Auto mode runs this
rem in a hidden console window. Use "Show real window" or type in the
rem console view (keys are sent to the hidden window).

:menu
echo 1) say hi
echo 2) exit
choice /c 12 /m "Your choice"
if errorlevel 2 exit /b 0
echo hi!
timeout /t 3
goto menu
