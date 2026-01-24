set WORKSPACE=..
set LUBAN_DLL=%WORKSPACE%\Tools\Luban\Luban.dll
set CONF_ROOT=.

dotnet %LUBAN_DLL% ^
    -t all ^
    -d json ^
    --conf %CONF_ROOT%\luban.conf ^
    -x outputDataDir=%WORKSPACE%\Arknight_Fight\Asset\Data\Json ^
    -x outputCodeDir=%WORKSPACE%\Arknight_Fight\Codes\Config

pause