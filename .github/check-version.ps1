param([string]$Tag)

$ErrorActionPreference = 'Stop'
$version = dotnet msbuild "$PSScriptRoot/../src/Akira/Akira.csproj" -getProperty:Version
if ($LASTEXITCODE -ne 0) {
    throw "Could not read the package version."
}

$pattern = '\Av(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)(-(alpha|beta|rc)(\.([2-9]|[1-9][0-9]+))?)?\z'
if ("v$version" -cnotmatch $pattern) {
    throw "Invalid package version '$version' in src/Directory.Build.props."
}

if ($PSBoundParameters.ContainsKey('Tag') -and $Tag -cne "v$version") {
    throw "Release tag '$Tag' must be 'v$version'."
}
