@echo off
chcp 65001 >nul
REM Instalador do Uma Companions para Windows.
REM Uso: clique duas vezes, ou: instalar_windows.bat "D:\SteamLibrary\steamapps\common\Hollow Knight"
cd /d "%~dp0"
set "GAME=%~1"
if "%GAME%"=="" set "GAME=C:\Program Files (x86)\Steam\steamapps\common\Hollow Knight"
if not exist "%GAME%\hollow_knight.exe" (
  echo Nao encontrei o jogo em: %GAME%
  set /p "GAME=Cole aqui a pasta do Hollow Knight e aperte Enter: "
)
if not exist "%GAME%\hollow_knight.exe" (
  echo Pasta invalida. Na Steam: botao direito no jogo ^> Gerenciar ^> Ver arquivos locais, e copie o caminho.
  pause
  exit /b 1
)
xcopy /E /I /Y "arquivos\*" "%GAME%\" >nul
echo.
echo Instalado em: %GAME%
echo No Windows nao precisa de opcao de inicializacao. E so abrir o jogo!
pause
