@echo off
echo LightW11 derleniyor...
cd /d "%~dp0app"
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
if errorlevel 1 (
  echo.
  echo HATA: derleme basarisiz. Ciktiyi kopyalayip gonder.
  pause
  exit /b 1
)
echo.
echo Hazir. Cikti klasoru:
echo %~dp0app\bin\Release\net8.0-windows\win-x64\publish\
pause
