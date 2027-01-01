param(
    [switch]$RegenerateCertificate
)

$ErrorActionPreference = 'Stop'

# ErrorActionPreference does not cover native commands, so check each one. Otherwise a failed publish would
# package whatever an earlier run left in artifacts\publish.
function Assert-LastExitCode([string]$Step) {
    if ($LASTEXITCODE -ne 0) {
        throw "$Step failed with exit code $LASTEXITCODE."
    }
}

$repoRoot = Split-Path $PSScriptRoot -Parent
$projectPath = Join-Path $repoRoot 'src\MoE.ModelManager\MoE.ModelManager.csproj'
$manifestPath = Join-Path $repoRoot 'src\MoE.ModelManager\Package.appxmanifest'
$artifactDirectory = Join-Path $repoRoot 'artifacts'
$publishDirectory = Join-Path $artifactDirectory 'publish'
$manifest = [xml](Get-Content -LiteralPath $manifestPath -Raw)
$packageVersion = [string]$manifest.Package.Identity.Version
if ($packageVersion -notmatch '^\d+\.\d+\.\d+\.\d+$') {
    throw "Invalid MSIX version in Package.appxmanifest: $packageVersion"
}
$packagePath = Join-Path $artifactDirectory "MoE.ModelManager_${packageVersion}_x64.msix"
$certificatePath = Join-Path $repoRoot 'devcert.pfx'
$publicCertificatePath = Join-Path $repoRoot 'devcert.cer'
$certificatePassword = if ($env:MOE_CERTIFICATE_PASSWORD) { $env:MOE_CERTIFICATE_PASSWORD } else { 'password' }
$winAppPath = Join-Path $env:USERPROFILE '.nuget\packages\microsoft.windows.sdk.buildtools.winapp\0.5.0\tools\win-x64\winapp.exe'

if (-not (Test-Path -LiteralPath $winAppPath)) {
    dotnet restore $projectPath
    Assert-LastExitCode 'dotnet restore'
}
if (-not (Test-Path -LiteralPath $winAppPath)) {
    throw "winapp.exe was not restored at $winAppPath"
}

New-Item -ItemType Directory -Force -Path $artifactDirectory,$publishDirectory | Out-Null
dotnet publish $projectPath -c Release -p:Platform=x64 -r win-x64 --self-contained true -o $publishDirectory
Assert-LastExitCode 'dotnet publish'

if ($RegenerateCertificate -or -not (Test-Path -LiteralPath $certificatePath)) {
    & $winAppPath cert generate `
        --manifest $manifestPath `
        --output $certificatePath `
        --export-cer `
        --valid-days 1095 `
        --if-exists Overwrite
    Assert-LastExitCode 'winapp cert generate'
}
if (-not (Test-Path -LiteralPath $publicCertificatePath)) {
    $certificate = [Security.Cryptography.X509Certificates.X509Certificate2]::new(
        $certificatePath,
        $certificatePassword,
        [Security.Cryptography.X509Certificates.X509KeyStorageFlags]::EphemeralKeySet)
    [IO.File]::WriteAllBytes(
        $publicCertificatePath,
        $certificate.Export([Security.Cryptography.X509Certificates.X509ContentType]::Cert))
}

$resolvedArtifactDirectory = (Resolve-Path -LiteralPath $artifactDirectory).Path
if (Test-Path -LiteralPath $packagePath) {
    $resolvedPackage = (Resolve-Path -LiteralPath $packagePath).Path
    if (-not $resolvedPackage.StartsWith($resolvedArtifactDirectory, [System.StringComparison]::OrdinalIgnoreCase)) {
        throw "Refusing to replace an installer outside $resolvedArtifactDirectory"
    }

    Remove-Item -LiteralPath $resolvedPackage -Force
}

& $winAppPath package $publishDirectory `
    --manifest $manifestPath `
    --exe 'MoE.ModelManager.exe' `
    --output $packagePath `
    --cert $certificatePath `
    --cert-password $certificatePassword
Assert-LastExitCode 'winapp package'

Copy-Item -LiteralPath $publicCertificatePath -Destination (Join-Path $artifactDirectory 'MoE.ModelManager-devcert.cer') -Force

$hash = Get-FileHash -LiteralPath $packagePath -Algorithm SHA256
Write-Host "Installer: $packagePath"
Write-Host "SHA256: $($hash.Hash)"
Write-Host 'Install with: .\scripts\install-app.ps1'
