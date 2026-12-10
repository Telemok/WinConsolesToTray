@echo off
rem WinConsolesToTray label "FAIL"
rem Exits with code 3 after 5 seconds -> red icon, "Failed (exit 3)".
echo Working...
ping -n 6 127.0.0.1 >nul
echo Something went wrong >&2
exit /b 3
