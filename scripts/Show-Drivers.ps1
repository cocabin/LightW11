# Sürücü sürümlerini listeler. Güncellemeyi kullanıcı üretici sitesinden yapar.
Get-CimInstance Win32_PnPSignedDriver |
  Where-Object { $_.DeviceClass -in 'DISPLAY','NET','SYSTEM','MEDIA' -and $_.DeviceName } |
  Sort-Object DeviceClass, DeviceName |
  ForEach-Object { Write-Output ("{0,-8} {1}  sürücü {2} ({3})" -f $_.DeviceClass, $_.DeviceName, $_.DriverVersion, $_.DriverDate) }
