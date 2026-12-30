param([Parameter(Mandatory)][string]$Version)

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
Set-Location (Join-Path $PSScriptRoot '..')

$runtime = 'win-x64'
$publish = "publish/$runtime"
if (Test-Path $publish) {
	Remove-Item $publish -Recurse -Force
}

dotnet tool restore

if ($LASTEXITCODE) {
	exit $LASTEXITCODE
}

dotnet publish src/PolytoriaLauncher -c Release -r $runtime -p:Version=$Version -o $publish

if ($LASTEXITCODE) {
	exit $LASTEXITCODE
}

dotnet vpk pack `
  --packId PolytoriaLauncher `
  --packTitle 'Polytoria Launcher' `
  --packAuthors 'Polytoria' `
  --packVersion $Version `
  --packDir $publish `
  --mainExe PolytoriaLauncher.exe `
  --runtime $runtime `
  --channel $runtime `
  --exclude '.*\.pdb' `
  --outputDir "releases/$runtime"

exit $LASTEXITCODE
