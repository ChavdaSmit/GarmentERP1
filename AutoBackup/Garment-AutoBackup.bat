@echo off
cls

rem Set these variables to the desired values
set SqlServer=DESKTOP-SMIT\SUNRISE
set InstanceName=MSSQLSERVER
set Database=dbGarment_VTown
set LocalFolder=C:\TEMP
set NetworkFolder=%~dp0


rem ************************************
rem * Don't touch anything below here. *
rem ************************************

rem Check if the C:\SoftBackup folder exists, if not, create it
if not exist %LocalFolder% (
    mkdir %LocalFolder%
)

echo Getting current date and time...
echo.
for /f %%a in ('sqlcmd -S %SqlServer% -Q "SET NOCOUNT ON select ltrim(convert(date, getdate()))" -h -1') do set CurrentDate=%%a
for /f %%a in ('sqlcmd -S %SqlServer% -Q "SET NOCOUNT ON select right('00' + ltrim(datepart(hour, getdate())), 2)" -h -1') do set CurrentHour=%%a
for /f %%a in ('sqlcmd -S %SqlServer% -Q "SET NOCOUNT ON select right('00' + ltrim(datepart(minute, getdate())), 2)" -h -1') do set CurrentMinute=%%a
for /f %%a in ('sqlcmd -S %SqlServer% -Q "SET NOCOUNT ON select right('00' + ltrim(datepart(second, getdate())), 2)" -h -1') do set CurrentSecond=%%a

echo.
echo Backing up database to %LocalFolder%
echo.
SqlCmd -S %SqlServer% -Q "Backup Database %Database% To Disk='%LocalFolder%\%Database%-%CurrentDate%_%CurrentHour%%CurrentMinute%%CurrentSecond%.bak'"

rem Check if the backup file was created
if exist "%LocalFolder%\%Database%-%CurrentDate%_%CurrentHour%%CurrentMinute%%CurrentSecond%.bak" (
    echo Backup created successfully.
) else (
    echo Backup creation failed.
    exit /b
)

rem Debug: Show what file will be moved
echo.
echo Moving backup file from %LocalFolder%\%Database%-%CurrentDate%_%CurrentHour%%CurrentMinute%%CurrentSecond%.bak
echo to %NetworkFolder%


rem Move the backup to the network folder
move /Y "%LocalFolder%\%Database%-%CurrentDate%_%CurrentHour%%CurrentMinute%%CurrentSecond%.bak" "%NetworkFolder%"

rem Check if the move was successful
if errorlevel 1 (
    echo Error occurred while moving the backup file.
) else (
    echo Backup file moved successfully.
)

echo Script execution completed.
