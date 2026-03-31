# -----------------------------
# run-ilanga-api.ps1
# Build and run Ilanga Web API in Docker on custom ports 8080/8081
# -----------------------------

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

# Paths
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Definition
$solutionRoot = Resolve-Path "$scriptDir\.."

# Variables
$imageName = "ilanga.web.api"
$containerName = "ilanga_web_api"
$httpPort = 8080          # Host port for HTTP
$httpsPort = 8081         # Host port for HTTPS
$certPath = "$solutionRoot\certs\dev.pfx"
$certPassword = "P@ssw0rd"

# Check certificate exists
if (-not (Test-Path $certPath)) {
    Write-Error "Certificate not found at $certPath"
    exit 1
}

# Stop and remove existing container
$existing = docker ps -a --format "{{.Names}}" | Select-String -SimpleMatch $containerName
if ($existing) {
    Write-Host "Stopping existing container..."
    docker stop $containerName | Out-Null
    Write-Host "Removing existing container..."
    docker rm $containerName | Out-Null
}

# Build Docker image
Write-Host "Building Docker image: $imageName..."
docker build -t $imageName $solutionRoot

# Run container with custom ports
# Run container with custom ports
Write-Host "Running Docker container on ports $httpPort/$httpsPort..."
docker run -d `
    --name $containerName `
    -p ${httpPort}:${httpPort} `
    -p ${httpsPort}:${httpsPort} `
    -v "$solutionRoot\certs:/https:ro" `
    -e "ASPNETCORE_URLS=https://+:${httpsPort};http://+:${httpPort}" `
    -e "ASPNETCORE_Kestrel__Certificates__Default__Path=/https/dev.pfx" `
    -e "ASPNETCORE_Kestrel__Certificates__Default__Password=$certPassword" `
    $imageName


Write-Host "-----------------------------------------"
Write-Host "API is running!"
Write-Host "HTTP  -> http://localhost:$httpPort"
Write-Host "HTTPS -> https://localhost:$httpsPort"
Write-Host "-----------------------------------------"
