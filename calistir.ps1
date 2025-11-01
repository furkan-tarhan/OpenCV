# UTF-8 encoding ayarla
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
$OutputEncoding = [System.Text.Encoding]::UTF8

# Proje dizinine git
$scriptPath = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $scriptPath

# Paketleri yükle ve çalıştır
Write-Host "NuGet paketleri yükleniyor..." -ForegroundColor Green
dotnet restore

if ($LASTEXITCODE -eq 0) {
    Write-Host "`nProje çalıştırılıyor..." -ForegroundColor Green
    dotnet run
} else {
    Write-Host "Hata: Paketler yüklenemedi!" -ForegroundColor Red
}

