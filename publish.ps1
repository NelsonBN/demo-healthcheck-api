param(
    [Parameter(Mandatory = $true)]
    [string]$Version,

    [Parameter(Mandatory = $false)]
    [string]$DockerUsername = "nelsonbn",

    [Parameter(Mandatory = $false)]
    [string]$ImageName = "demo-healthcheck-api"
)

# Validate version format (semantic versioning)
if ($Version -notmatch '^\d+\.\d+\.\d+') {
    Write-Host "Error: Version must be in semantic versioning format (e.g., 1.0.0)" -ForegroundColor Red
    exit 1
}

# Define image names
$FullImageName = "${DockerUsername}/${ImageName}"
$VersionedTag = "${FullImageName}:${Version}"
$LatestTag = "${FullImageName}:latest"

Write-Host "Building Docker image for Demo HealthCheck API" -ForegroundColor Cyan
Write-Host "Version: $Version" -ForegroundColor Cyan
Write-Host "Image: $FullImageName" -ForegroundColor Cyan
Write-Host ""

# Step 1: Build the image with version argument
Write-Host "Step 1: Building Docker image..." -ForegroundColor Yellow
docker build `
    --build-arg VERSION=$Version `
    -t $VersionedTag `
    -t $LatestTag `
    .

if ($LASTEXITCODE -ne 0) {
    Write-Host "Error: Docker build failed" -ForegroundColor Red
    exit 1
}

Write-Host "✓ Docker image built successfully" -ForegroundColor Green
Write-Host ""

# Step 2: Push versioned tag
Write-Host "Step 2: Pushing versioned tag ($Version)..." -ForegroundColor Yellow
docker push $VersionedTag

if ($LASTEXITCODE -ne 0) {
    Write-Host "Error: Docker push for versioned tag failed" -ForegroundColor Red
    exit 1
}

Write-Host "✓ Versioned tag pushed successfully" -ForegroundColor Green
Write-Host ""

# Step 3: Push latest tag
Write-Host "Step 3: Pushing latest tag..." -ForegroundColor Yellow
docker push $LatestTag

if ($LASTEXITCODE -ne 0) {
    Write-Host "Error: Docker push for latest tag failed" -ForegroundColor Red
    exit 1
}

Write-Host "✓ Latest tag pushed successfully" -ForegroundColor Green
Write-Host ""

# Summary
Write-Host "=== BUILD AND PUSH COMPLETE ===" -ForegroundColor Green
Write-Host "Repository: $FullImageName" -ForegroundColor Cyan
Write-Host "Tags pushed:" -ForegroundColor Cyan
Write-Host "  - $VersionedTag" -ForegroundColor Green
Write-Host "  - $LatestTag" -ForegroundColor Green
Write-Host ""
Write-Host "To run the image:" -ForegroundColor Cyan
Write-Host "  docker run -p 8080:8080 $VersionedTag" -ForegroundColor White
