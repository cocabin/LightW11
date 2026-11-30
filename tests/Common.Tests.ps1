# Pester 3.4 (Windows PowerShell 5.1): Invoke-Pester -Script tests
. (Join-Path $PSScriptRoot '..\scripts\Common.ps1')

Describe 'Get-SteamLibraryPaths' {
  It 'vdf içindeki tüm kütüphane yollarını çıkarır' {
    $vdf = "`"libraryfolders`"`n{`n `"0`" { `"path`"  `"C:\\Program Files (x86)\\Steam`" }`n `"1`" { `"path`"  `"D:\\SteamLibrary`" }`n}"
    $p = Get-SteamLibraryPaths $vdf
    $p.Count | Should Be 2
    $p[1] | Should Be 'D:\SteamLibrary'
  }
  It 'boş metinde boş liste döner' {
    @(Get-SteamLibraryPaths '').Count | Should Be 0
  }
}

Describe 'Test-TweakAgainstProtected' {
  $protected = Get-Content -Raw (Join-Path $PSScriptRoot '..\catalog\protected.json') -Encoding UTF8 | ConvertFrom-Json
  It 'izinli Defender tarama script''ine izin verir' {
    $t = [pscustomobject]@{ commands = @([pscustomobject]@{ apply = "& '{SCRIPTS}\Set-DefenderGameScan.ps1' -Action LowPriority"; undo = '' }) }
    Test-TweakAgainstProtected $t $protected | Should Be $null
  }
  It 'katalogdaki varsayılan öğelerin hiçbiri koruma listesine takılmaz' {
    $blocked = foreach ($f in Get-ChildItem (Join-Path $PSScriptRoot '..\catalog\*.json') | Where-Object Name -notin 'protected.json','apps.json','optin.json') {
      (Get-Content -Raw $f.FullName -Encoding UTF8 | ConvertFrom-Json).tweaks | Where-Object { Test-TweakAgainstProtected $_ $protected } | ForEach-Object { $_.id }
    }
    @($blocked) -join ',' | Should Be ''
  }
  It 'başka Defender komutlarını hâlâ engeller' {
    $t = [pscustomobject]@{ commands = @([pscustomobject]@{ apply = 'Set-MpPreference -DisableRealtimeMonitoring $true'; undo = '' }) }
    Test-TweakAgainstProtected $t $protected | Should Not Be $null
  }
}
