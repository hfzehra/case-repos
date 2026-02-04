# Yerel geliştirme ortamı için çalıştırma scripti

Write-Host "=== Microservices App - Yerel Çalıştırma ===" -ForegroundColor Green
Write-Host ""

# Solution'ı derle
Write-Host "1. Solution derleniyor..." -ForegroundColor Yellow
dotnet build MicroservicesApp.sln

if ($LASTEXITCODE -ne 0) {
    Write-Host "Build başarısız!" -ForegroundColor Red
    exit 1
}

Write-Host "Build başarılı!" -ForegroundColor Green
Write-Host ""

# Servisleri çalıştır
Write-Host "2. Servisler başlatılıyor..." -ForegroundColor Yellow
Write-Host "   Port 5001: Auth Service" -ForegroundColor Cyan
Write-Host "   Port 5002: Product Service" -ForegroundColor Cyan  
Write-Host "   Port 5003: Log Service" -ForegroundColor Cyan
Write-Host "   Port 5000: API Gateway" -ForegroundColor Cyan
Write-Host ""

# Auth Service
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PWD\src\Services\Auth\Auth.API\Auth.API'; Write-Host 'Auth Service (5001)' -ForegroundColor Green; dotnet run"

# Kısa bekleme
Start-Sleep 3

# Product Service  
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PWD\src\Services\Product\Product.API\Product.API'; Write-Host 'Product Service (5002)' -ForegroundColor Green; dotnet run"

# Kısa bekleme
Start-Sleep 3

# Log Service
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PWD\src\Services\Log\Log.API\Log.API'; Write-Host 'Log Service (5003)' -ForegroundColor Green; dotnet run"

# Kısa bekleme
Start-Sleep 3

# API Gateway
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PWD\src\ApiGateway\ApiGateway'; Write-Host 'API Gateway (5000)' -ForegroundColor Green; dotnet run"

Write-Host ""
Write-Host "=== Servisler Başlatıldı ===" -ForegroundColor Green
Write-Host "API Gateway: http://localhost:5000" -ForegroundColor Cyan
Write-Host "Auth Service: http://localhost:5001" -ForegroundColor Cyan
Write-Host "Product Service: http://localhost:5002" -ForegroundColor Cyan
Write-Host "Log Service: http://localhost:5003" -ForegroundColor Cyan
Write-Host ""
Write-Host "Swagger UI'lara erişmek için yukarıdaki URL'leri kullanın." -ForegroundColor Yellow
Write-Host "Durdurmak için her terminal penceresinde Ctrl+C basın." -ForegroundColor Yellow
