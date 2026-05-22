# Script para executar frontend e backend simultaneamente
Write-Host "Iniciando desenvolvimento..." -ForegroundColor Green

# Inicia o backend em background
Write-Host "Iniciando Backend API..." -ForegroundColor Yellow
$backendJob = Start-Job -ScriptBlock {
    Set-Location "c:\Desenvolvimento\AutoGestor\BackendAPI\src\Apresentacao"
    dotnet run
} -Name "Apresentacao"

# Aguarda um pouco para o backend iniciar
Start-Sleep -Seconds 5

# Inicia o frontend em background
Write-Host "Iniciando Frontend PWA..." -ForegroundColor Yellow
$frontendJob = Start-Job -ScriptBlock {
    Set-Location "c:\Desenvolvimento\AutoGestor\FrontendPWA"
    ng serve
} -Name "FrontendPWA"

# Monitora os jobs
Write-Host "Aplicações iniciadas!" -ForegroundColor Green
Write-Host "Backend: https://localhost:5019" -ForegroundColor Cyan
Write-Host "Frontend: http://localhost:4200" -ForegroundColor Cyan
Write-Host "Pressione Ctrl+C para parar" -ForegroundColor Yellow

try {
    while ($true) {
        # Verifica se os jobs ainda estão rodando
        $backendStatus = Receive-Job -Job $backendJob -Keep
        $frontendStatus = Receive-Job -Job $frontendJob -Keep
        
        if ($backendStatus.State -eq "Failed" -or $frontendStatus.State -eq "Failed") {
            Write-Host "Erro ao iniciar aplicações!" -ForegroundColor Red
            break
        }
        
        Start-Sleep -Seconds 2
    }
}
catch {
    Write-Host "Interrompido pelo usuário" -ForegroundColor Yellow
}
finally {
    # Para os jobs
    Stop-Job -Job $backendJob -Force
    Stop-Job -Job $frontendJob -Force
    Remove-Job -Job $backendJob -Force
    Remove-Job -Job $frontendJob -Force
    Write-Host "Aplicações paradas" -ForegroundColor Red
}
