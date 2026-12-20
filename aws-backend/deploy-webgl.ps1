param(
    [string]$StackName = "zombie-slayer-backend",
    [string]$Region = "ap-southeast-1",
    [string]$BuildDir = "$PSScriptRoot\..\Build\WebGL"
)

$ErrorActionPreference = "Stop"

if (-not (Test-Path $BuildDir)) {
    Write-Error "WebGL build folder not found: $BuildDir. Run 'Tools -> Zombie Slayer -> Build WebGL for AWS' in Unity first."
    exit 1
}

$outputsJson = aws cloudformation describe-stacks --stack-name $StackName --region $Region --query "Stacks[0].Outputs" --output json
$outputs = $outputsJson | ConvertFrom-Json

$bucket = ($outputs | Where-Object { $_.OutputKey -eq "WebGLBucketName" }).OutputValue
$distId = ($outputs | Where-Object { $_.OutputKey -eq "WebGLDistributionId" }).OutputValue
$url    = ($outputs | Where-Object { $_.OutputKey -eq "WebGLGameUrl" }).OutputValue

if (-not $bucket) {
    Write-Error "Could not find WebGLBucketName in stack outputs."
    exit 1
}

Write-Host "Syncing $BuildDir to s3://$bucket/ ..."
aws s3 sync $BuildDir "s3://$bucket/" --delete --region $Region

Write-Host "Ensuring index.html serves UTF-8 Content-Type ..."
aws s3 cp "$BuildDir\index.html" "s3://$bucket/index.html" --content-type "text/html; charset=utf-8" --metadata-directive REPLACE --region $Region

$manifestPath = "$BuildDir\TemplateData\manifest.webmanifest"
if (Test-Path $manifestPath) {
    aws s3 cp $manifestPath "s3://$bucket/TemplateData/manifest.webmanifest" --content-type "application/manifest+json; charset=utf-8" --metadata-directive REPLACE --region $Region
}

if ($distId) {
    Write-Host "Creating CloudFront invalidation on $distId ..."
    aws cloudfront create-invalidation --distribution-id $distId --paths "/*" | Out-Null
}

Write-Host "Done! WebGL Game URL: $url"
