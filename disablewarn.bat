@echo off
reg add "HKCU\Software\Freezer\" /v "disablewarn" /t REG_DWORD /d 1 /f
echo Warning has been disabled. Press any key to exit
pause>nul
