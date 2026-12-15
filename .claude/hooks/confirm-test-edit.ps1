$payload  = [Console]::In.ReadToEnd() | ConvertFrom-Json
$filePath = $payload.tool_input.file_path
if (-not $filePath) { exit 0 }

$testsDir   = Join-Path $env:CLAUDE_PROJECT_DIR 'web-api.Tests'
$fullPath   = [System.IO.Path]::GetFullPath($filePath)
$isTestFile = $fullPath.StartsWith($testsDir, 'OrdinalIgnoreCase') -and
              $fullPath.EndsWith('.cs') -and
              $fullPath -notmatch '\\(bin|obj)\\'

if ($isTestFile -and (Test-Path $fullPath)) {
    @{
        hookSpecificOutput = @{
            hookEventName            = 'PreToolUse'
            permissionDecision       = 'ask'
            permissionDecisionReason = "Changing an existing test file: $fullPath - approval required"
        }
    } | ConvertTo-Json -Depth 3
}
exit 0
