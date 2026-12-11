REM WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
REM SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
REM Copyright (c) 2026 Telemok
REM SPDX-License-Identifier: MIT

@echo off
rem WinConsolesToTray label "COLR"
rem Prints ANSI colors (Windows 10+). Also shows a ws:// link.
for /f %%a in ('echo prompt $E^| cmd') do set "ESC=%%a"
echo %ESC%[31mred%ESC%[0m %ESC%[32mgreen%ESC%[0m %ESC%[33myellow%ESC%[0m %ESC%[34mblue%ESC%[0m %ESC%[35mmagenta%ESC%[0m %ESC%[36mcyan%ESC%[0m
echo %ESC%[1;91mbright red bold%ESC%[0m  %ESC%[38;5;208m256-color orange%ESC%[0m  %ESC%[38;2;255;105;180mtrue-color pink%ESC%[0m
echo %ESC%[30;47m black on white %ESC%[0m %ESC%[7m inverse %ESC%[0m
echo WebSocket: ws://localhost:8080/socket
echo Error text goes to stderr 1>&2
ping -n 600 127.0.0.1 >nul
