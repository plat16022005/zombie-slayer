param(
    [Parameter(Mandatory = $true)]
    [string]$GoogleClientId,

    [Parameter(Mandatory = $true)]
    [string]$GoogleClientSecret,

    [string]$AlertEmail = "",

    [ValidateSet("true", "false")]
    [string]$EnableWaf = "false"
)

$ErrorActionPreference = "Stop"

Set-Location $PSScriptRoot

$params = @(
    "GoogleClientId=$GoogleClientId",
    "GoogleClientSecret=$GoogleClientSecret",
    "EnableWaf=$EnableWaf"
)

if ($AlertEmail) {
    $params += "AlertEmail=$AlertEmail"
}

Write-Host "Building & deploying SAM stack with Google OAuth enabled (EnableWaf=$EnableWaf)..."
sam build
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

sam deploy --no-confirm-changeset --capabilities CAPABILITY_IAM --parameter-overrides @params
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host "Done! Google Sign-In is now active on Zombie Slayer."
