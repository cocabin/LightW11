#Requires -RunAsAdministrator
<#
  Uygulama kaldırma motoru.
  -Action Preview : hiçbir şey yapmadan kontrolleri ve kaldırılacakları listeler
  -Action Run     : kontrolleri geçerse geri yükleme noktası alır ve kaldırır
  Parametreler: -RemoveEdge, -RemoveOneDrive (seçili olanlar kaldırılır)
#>
param(
  [ValidateSet('Preview','Run')]
  [string]$Action = 'Preview',
  [switch]$RemoveEdge,
  [switch]$RemoveOneDrive,
  [switch]$RestorePoint,
  [switch]$SkipAppx,
  [string]$AppxList = '',
  [string]$CatalogPath = (Join-Path $PSScriptRoot '..\catalog\apps.json')
)

$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Common.ps1')
$catalog = Get-Content -Raw -Path $CatalogPath -Encoding UTF8 | ConvertFrom-Json
$blockers = @()

# 1) Windows sürümü (ortak kontrol)
$ver = Test-WindowsSupport
if (-not $ver.Ok) { $blockers += $ver.Message }

# 2) Varsayılan tarayıcı Edge ise Edge kaldırılamaz
if ($RemoveEdge) {
  $browser = (Get-ItemProperty 'HKCU:\Software\Microsoft\Windows\Shell\Associations\UrlAssociations\http\UserChoice' -ErrorAction SilentlyContinue).ProgId
  if ($browser -like 'MSEdge*') {
    Write-Output "UYARI: Edge varsayılan tarayıcı, Edge kaldırılmadı. Önce başka bir tarayıcıyı varsayılan yap ve tekrar dene."
    $RemoveEdge = $false
  }
}

# 3) Masaüstü/Belgeler OneDrive'a yönlendirilmişse OneDrive kaldırılamaz (dosyalar kaybolur)
if ($RemoveOneDrive) {
  $shell = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Explorer\User Shell Folders'
  $redirected = @()
  foreach ($n in 'Desktop','Personal','My Pictures') {
    $p = (Get-ItemProperty $shell -Name $n -ErrorAction SilentlyContinue).$n
    if ($p -and $p -match 'OneDrive') { $redirected += $n }
  }
  if ($redirected.Count -gt 0) {
    Write-Output "UYARI: OneDrive'a yönlendirilmiş klasörler var ($($redirected -join ', ')), OneDrive kaldırılmadı. Önce bu klasörleri yerel konuma taşı."
    $RemoveOneDrive = $false
  }
}

if ($blockers.Count -gt 0) {
  Write-Output "ENGELLENDİ:"
  $blockers | ForEach-Object { Write-Output " - $_" }
  return
}

# Önizleme
Write-Output "Kaldırılacak AppX paketleri:"
$selectedAppx = if ($SkipAppx) { @() } elseif ($AppxList) {
  $wanted = @($AppxList -split ',' | ForEach-Object { $_.Trim() } | Where-Object { $_ })
  @($catalog.appx | Where-Object { $wanted -contains $_.name })
} else { @($catalog.appx) }
foreach ($a in $selectedAppx) { Write-Output (" - {0} ({1})" -f $a.title, $a.name) }
if ($RemoveEdge)     { Write-Output " - Microsoft Edge (WebView2 korunur)" }
if ($RemoveOneDrive) { Write-Output " - OneDrive" }

if ($Action -eq 'Preview') { return }

# 4) Geri yükleme noktası (UI kullanıcıya sorar; -RestorePoint ile çağrılır)
if ($RestorePoint) { New-RestorePoint }

# 5) AppX paketleri
foreach ($a in $selectedAppx) {
  Get-AppxPackage -AllUsers -Name $a.name -ErrorAction SilentlyContinue | Remove-AppxPackage -AllUsers -ErrorAction SilentlyContinue
  Get-AppxProvisionedPackage -Online | Where-Object DisplayName -eq $a.name |
    Remove-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue | Out-Null
  Write-Output "Kaldırıldı: $($a.title)"
}

# 6) OneDrive (resmi kaldırma komutu)
if ($RemoveOneDrive) {
  Get-Process OneDrive -ErrorAction SilentlyContinue | Stop-Process -Force
  $setup = Join-Path $env:SystemRoot 'SysWOW64\OneDriveSetup.exe'
  if (-not (Test-Path $setup)) { $setup = Join-Path $env:SystemRoot 'System32\OneDriveSetup.exe' }
  if (Test-Path $setup) { Start-Process $setup -ArgumentList '/uninstall' -Wait }
  Write-Output "OneDrive kaldırıldı."
}

# 7) Edge (deneysel: sistem kurulum aracı; VM'de doğrulanmalı)
if ($RemoveEdge) {
  Get-Process msedge -ErrorAction SilentlyContinue | Stop-Process -Force
  $edgeRoot = Join-Path ${env:ProgramFiles(x86)} 'Microsoft\Edge\Application'
  $setup = Get-ChildItem -Path $edgeRoot -Recurse -Filter setup.exe -ErrorAction SilentlyContinue |
           Where-Object FullName -match 'Installer' | Select-Object -First 1
  if ($setup) {
    # Edge güncellemesinin kendini geri yüklemesini azaltmak için politika (kalıcı, geri alınabilir)
    $upd = 'HKLM:\SOFTWARE\Microsoft\EdgeUpdate'
    if (-not (Test-Path $upd)) { New-Item -Path $upd -Force | Out-Null }
    New-ItemProperty -Path $upd -Name 'DoNotUpdateToEdgeWithChromium' -PropertyType DWord -Value 1 -Force | Out-Null
    Start-Process $setup.FullName -ArgumentList '--uninstall --system-level --force-uninstall --verbose-logging' -Wait
    Write-Output "Edge kaldırma komutu çalıştırıldı. Güncellemeler Edge'i geri getirebilir."
  } else {
    Write-Output "Edge kurulum dosyası bulunamadı, atlandı."
  }
}

Write-Output "Tamamlandı. Yeniden başlatma önerilir."
