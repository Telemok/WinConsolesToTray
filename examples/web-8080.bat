REM WinConsolesToTray - https://github.com/Telemok/WinConsolesToTray
REM SPDX-FileCopyrightText: 2026 Dmitrii Arshinnikov (github.com/telemok, t.me/githubTelemok)
REM Copyright (c) 2026 Telemok
REM SPDX-License-Identifier: MIT

@echo off
rem ---------------------------------------------------------------
rem  Demo "web server". Shows the tray directives.
rem  Lines starting with "rem WinConsolesToTray" are read by the app.
rem ---------------------------------------------------------------
rem WinConsolesToTray label "WEB:\n8080"
rem WinConsolesToTray button "Open site" open "http://localhost:8080"
rem WinConsolesToTray button "Copy URL" copy "http://localhost:8080"
rem WinConsolesToTray button "Say hello" send "hello"
rem WinConsolesToTray textbox "URL" "http://localhost:8080"

echo Server listening on http://localhost:8080
set /a n=0
:loop
set /a n+=1
echo [%time%] request #%n% GET /index.html 200
ping -n 3 127.0.0.1 >nul
goto loop
