@echo off
rem echo Source: %~1

for /r "%~dp0" %%F in (%localModDirName%.dll) do echo Found: "%%F"


REM echo Source: @"./obj\Debug\net10.0\"
REM rem C:\Program Files (x86)\Steam\steamapps\common\RimWorld\Mods\[1001]FastPlutonium\1.7\Source\[1001]FastPlutonium\[1001]FastPlutonium\obj\Debug\net10.0
REM rem echo Destination: %~2
REM rem copy /y "%~1" "%~2"
REM set "src=.\obj\Debug\net10.0"
REM set "localModDirName=[1001]FastPlutonium"
REM echo CWD: "%cd%"
REM echo Source: "%src%"
REM dir /b "%src%"