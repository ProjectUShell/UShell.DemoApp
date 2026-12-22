<#
  Builds the U-Shell designer (ushell-designer of the sibling repository UShell.ReactFrontend) and
  copies it to dotnet/src/DemoApp.Host/designer-dist, which the demo host serves at /designer/
  (see DesignerHosting.cs). The folder is not in git.

    .\build-designer.ps1
    .\build-designer.ps1 -DesignerPath D:\repos\UShell.ReactFrontend\ushell-designer -Packages

  -Packages builds with the npm package of the CommonComponents instead of the sources of the
  sibling repository UShell.CommonComponents.JS.
#>
param(
  [string]$DesignerPath = (Join-Path $PSScriptRoot '..\UShell.ReactFrontend\ushell-designer'),
  [switch]$Packages
)
$ErrorActionPreference = 'Stop'

$designer = Resolve-Path $DesignerPath
$target = Join-Path $PSScriptRoot 'dotnet\src\DemoApp.Host\designer-dist'

Push-Location $designer
try {
  if (-not (Test-Path 'node_modules')) { npm install; if ($LASTEXITCODE -ne 0) { throw 'npm install failed' } }
  if ($Packages) { npx webpack --mode production }
  else { npx webpack --mode production --env localLibs }
  if ($LASTEXITCODE -ne 0) { throw 'The build of the designer failed.' }
}
finally {
  Pop-Location
}

if (Test-Path $target) { Remove-Item -Recurse -Force $target }
Copy-Item -Recurse (Join-Path $designer 'dist') $target
Write-Host "Designer copied to $target - open http://localhost:5300/designer/ after starting the demo host."
