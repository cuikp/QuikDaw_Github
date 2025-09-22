pushd %~dp0

ECHO OFF

IF NOT exist runtimes\win10-x64\native\Ijwhost.dll (
md runtimes\win10-x64\native
copy Ijwhost.dll runtimes\win10-x64\native\Ijwhost.dll
 ) 
 
::pause

::del "%~f0" & exit
