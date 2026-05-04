@echo off
echo ============================================
echo  Tournament Bracket Manager - Diagnostic Run
echo ============================================
echo.
echo Starting app... If it crashes, the error will appear below.
echo.
cd /d "%~dp0"
TournamentBracketManager.exe
echo.
echo ============================================
echo  Exit Code: %ERRORLEVEL%
echo ============================================
echo.
if %ERRORLEVEL% NEQ 0 (
    echo The app crashed! Note the error above.
    echo.
    echo Common fixes:
    echo   1. Right-click the installer and "Run as Administrator"
    echo   2. Make sure Windows is updated
    echo   3. Try installing VC++ Runtime: https://aka.ms/vs/17/release/vc_redist.x64.exe
    echo   4. Try installing WinApp SDK: https://aka.ms/windowsappsdk/1.8/latest/windowsappruntimeinstall-x64.exe
)
echo.
pause
