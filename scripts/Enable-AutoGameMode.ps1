#Requires -RunAsAdministrator
# Oturum açılınca LightW11'yu gizli modda (--watch) başlatan görev oluşturur/siler.
param(
  [ValidateSet('Enable','Disable')][string]$Action = 'Enable',
  [string]$ExePath
)
$task = 'LightW11-Watch'
if ($Action -eq 'Enable') {
  if (-not $ExePath -or -not (Test-Path $ExePath)) { Write-Output "Exe yolu bulunamadı: $ExePath"; return }
  # Pilde de çalışır ve süre sınırı yoktur (varsayılan görev 3 gün sonra kapanır, pilde hiç başlamazdı)
  $user = [Security.Principal.WindowsIdentity]::GetCurrent().Name
  Register-ScheduledTask -TaskName $task -Force `
    -Action (New-ScheduledTaskAction -Execute $ExePath -Argument '--watch') `
    -Trigger (New-ScheduledTaskTrigger -AtLogOn -User $user) `
    -Principal (New-ScheduledTaskPrincipal -UserId $user -LogonType Interactive -RunLevel Highest) `
    -Settings (New-ScheduledTaskSettingsSet -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries -ExecutionTimeLimit ([TimeSpan]::Zero)) | Out-Null
  Start-Process -FilePath $ExePath -ArgumentList '--watch' -WindowStyle Hidden
  Write-Output 'Otomatik oyun modu etkin. Oturum açılınca otomatik başlar.'
} else {
  Unregister-ScheduledTask -TaskName $task -Confirm:$false -ErrorAction SilentlyContinue
  Get-CimInstance Win32_Process -Filter "Name='LightW11.exe'" -ErrorAction SilentlyContinue |
    Where-Object { $_.CommandLine -match '--watch' } |
    ForEach-Object { Invoke-CimMethod -InputObject $_ -MethodName Terminate | Out-Null }
  Write-Output 'Otomatik oyun modu kapatıldı.'
}
