$ErrorActionPreference='Stop'
Push-Location (Split-Path -Parent $PSScriptRoot)
try {
  & "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 /out:古墓丽影崛起修改器-手枪免换弹修复版.exe .\源代码\*.cs
  if($LASTEXITCODE){throw 'Build failed'}
  & .\古墓丽影崛起修改器-手枪免换弹修复版.exe --test | Out-Host
  if($LASTEXITCODE){throw 'Tests failed'}
} finally { Pop-Location }
