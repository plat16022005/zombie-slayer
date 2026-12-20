param(
    [string]$StackName = "zombie-slayer-backend",
    [string]$Region = "ap-southeast-1",
    [string]$ConfigFile = "$PSScriptRoot\remote-config\game-config.json"
)

$ErrorActionPreference = "Stop"

if (-not (Test-Path $ConfigFile)) {
    Write-Error "Config file not found: $ConfigFile"
    exit 1
}

$outputsJson = aws cloudformation describe-stacks --stack-name $StackName --region $Region --query "Stacks[0].Outputs" --output json
$outputs = $outputsJson | ConvertFrom-Json

$bucket = ($outputs | Where-Object { $_.OutputKey -eq "RemoteConfigBucketName" }).OutputValue
$distId = ($outputs | Where-Object { $_.OutputKey -eq "RemoteConfigDistributionId" }).OutputValue
$rcUrl  = ($outputs | Where-Object { $_.OutputKey -eq "RemoteConfigUrl" }).OutputValue

if (-not $bucket) {
    Write-Error "Could not find RemoteConfigBucketName in stack outputs."
    exit 1
}

Write-Host "Uploading $ConfigFile to s3://$bucket/game-config.json ..."
aws s3 cp $ConfigFile "s3://$bucket/game-config.json" --content-type "application/json" --region $Region

if ($distId) {
    Write-Host "Creating CloudFront invalidation on $distId ..."
    aws cloudfront create-invalidation --distribution-id $distId --paths "/game-config.json" | Out-Null
}

Write-Host "Done! Remote Config URL: $rcUrl"
