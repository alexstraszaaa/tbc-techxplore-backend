param(
    [string]$BaseUrl = "http://localhost:5231",
    [string]$DocumentName = "v1",
    [string]$OutputPath = ".\\openapi.json"
)

$baseUri = $BaseUrl.TrimEnd("/")
$endpoint = "$baseUri/docs/$DocumentName/openapi.json"

try {
    $resolvedOutput = [System.IO.Path]::GetFullPath($OutputPath)
    $outputDirectory = [System.IO.Path]::GetDirectoryName($resolvedOutput)

    if (-not [string]::IsNullOrWhiteSpace($outputDirectory)) {
        New-Item -Path $outputDirectory -ItemType Directory -Force | Out-Null
    }

    Invoke-WebRequest -Uri $endpoint -OutFile $resolvedOutput -UseBasicParsing
    Write-Host "OpenAPI exported to: $resolvedOutput"
}
catch {
    Write-Error "Failed to export OpenAPI from '$endpoint'. Make sure the API is running and Swagger is enabled."
    throw
}
