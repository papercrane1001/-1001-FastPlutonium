@echo off
rem echo Source: %~1
rem C:\Program Files (x86)\Steam\steamapps\common\RimWorld\Mods\[1001]FastPlutonium\1.7\Source\[1001]FastPlutonium\[1001]FastPlutonium\obj\Debug\net10.0
rem echo Destination: %~2
rem copy /y "%~1" "%~2"
set "src=.\obj\Debug\net10.0"
set "localModDirName=[1001]FastPlutonium"
echo CWD: "%cd%"
echo Source: "%src%"
dir /b "%src%"