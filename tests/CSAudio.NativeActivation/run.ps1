param(
    [switch]$AggregationOnly
)

$fixture = Join-Path $PSScriptRoot '..\CSAudio.NativeActivation.Fixture'
$publishDirectory = Join-Path $fixture 'bin\native-activation'
$dll = Join-Path $publishDirectory 'CSAudio.NativeActivation.Fixture.dll'

dotnet publish (Join-Path $fixture 'CSAudio.NativeActivation.Fixture.csproj') -c Release -o $publishDirectory
if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

$testArguments = @()
if ($AggregationOnly) {
    $testArguments += '--aggregation-only'
}
$testArguments += $dll

dotnet run --project (Join-Path $PSScriptRoot 'CSAudio.NativeActivation.csproj') -c Release -- @testArguments
exit $LASTEXITCODE