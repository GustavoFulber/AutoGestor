@echo off
echo Iniciando desenvolvimento...
echo.

echo Iniciando Backend API...
start "Backend API" cmd /k "cd BackendAPI\src\Apresentacao && dotnet run"

timeout /t 3 /nobreak >nul

echo Iniciando Frontend PWA...
start "Frontend PWA" cmd /k "cd FrontendPWA && ng serve"

echo.
echo Aplicacoes iniciadas!
echo Backend: https://localhost:5019
echo Frontend: http://localhost:4200
echo Pressione qualquer tecla para fechar esta janela...
pause >nul
