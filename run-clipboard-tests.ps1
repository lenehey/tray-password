$ErrorActionPreference = 'Stop'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$testExecutable = Join-Path $env:TEMP ('TrayPasswordClipboardTest-' + [guid]::NewGuid().ToString('N') + '.exe')
& $compiler /nologo /target:exe /main:ClipboardDiagnostic /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Xml.dll /r:System.Security.dll /out:$testExecutable "$PSScriptRoot\TrayPassword.cs" "$PSScriptRoot\ClipboardTests.cs"
if ($LASTEXITCODE -ne 0) { throw 'Clipboard test compilation failed.' }
& $testExecutable
if ($LASTEXITCODE -ne 0) { throw 'Clipboard tests failed.' }