@echo off
chcp 65001 >nul
setlocal
pushd "%~dp0" || exit /b 1
where dotnet >nul 2>&1
if errorlevel 1 (
    echo Не найден .NET. Установите .NET 8 SDK и повторите запуск.
    pause
    popd
    exit /b 1
)
echo Подождите сборку, затем откройте ссылку «Сайт» из консоли.
echo Для остановки нажмите Ctrl+C.
dotnet run --project RoomBooking.csproj
if errorlevel 1 echo Приложение не запустилось. Текст ошибки указан выше.
popd
pause
endlocal
