REM WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
REM SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
REM Copyright (c) 2026 Telemok
REM SPDX-License-Identifier: MIT

@echo off
rem WinConsolesToTray label "ASK"
rem The tray icon turns cyan (and blinks) while the script waits for input.

echo This script asks questions.
set /p name=What is your name? 
echo Hello, %name%!
set /p ok=Continue (y/n)? 
if /i not "%ok%"=="y" exit /b 1
pause
echo Done.
