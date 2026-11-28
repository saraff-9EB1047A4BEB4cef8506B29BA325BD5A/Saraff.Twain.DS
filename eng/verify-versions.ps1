# Verifies that the net48 and net8 assembly versions match and derives the NuGet package version.
# Prints the package version to the success stream; diagnostic details go to the host.
$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot
Push-Location $root
try {
    $net48 = "bin\Release\Saraff.Twain.DS.dll"
    $net8 = "bin\Release\net8.0-windows\Saraff.Twain.DS.dll"

    foreach ($path in @($net48, $net8)) {
        if (-not (Test-Path $path)) {
            throw "Assembly not found: $path"
        }
    }

    $asm48 = [System.Reflection.AssemblyName]::GetAssemblyName((Resolve-Path $net48).Path).Version
    $asm8 = [System.Reflection.AssemblyName]::GetAssemblyName((Resolve-Path $net8).Path).Version
    $info48 = (Get-Item $net48).VersionInfo.ProductVersion
    $info8 = (Get-Item $net8).VersionInfo.ProductVersion

    $version = ($info48 -split '\+')[0]
    $core = ($version -split '-')[0]

    [Console]::Error.WriteLine("net48: AssemblyVersion=$asm48 InformationalVersion=$info48")
    [Console]::Error.WriteLine("net8 : AssemblyVersion=$asm8 InformationalVersion=$info8")
    [Console]::Error.WriteLine("package version: $version")

    if (($info8 -split '\+')[0] -ne $version) {
        throw "Informational versions differ: net48='$version', net8='$info8'"
    }
    if ($asm48.ToString(3) -ne $core) {
        throw "net48 assembly version '$asm48' does not match package version '$version'"
    }
    if ($asm8.ToString(3) -ne $core) {
        throw "net8 assembly version '$asm8' does not match package version '$version'"
    }

    Write-Output $version
} finally {
    Pop-Location
}
