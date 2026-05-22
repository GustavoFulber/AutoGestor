#!/bin/bash

echo "🚀 Iniciando desenvolvimento..."

# Inicia o backend em background
echo "🔧 Iniciando Backend API..."
cd BackendAPI/src/Apresentacao
dotnet run &
BACKEND_PID=$!

# Aguarda o backend iniciar
sleep 5

# Inicia o frontend em background
echo "🎨 Iniciando Frontend PWA..."
cd ../FrontendPWA
ng serve &
FRONTEND_PID=$!

echo ""
echo "✅ Aplicações iniciadas!"
echo "🔗 Backend: https://localhost:5019"
echo "🔗 Frontend: http://localhost:4200"
echo "⏹️  Pressione Ctrl+C para parar"

# Função para limpar os processos
cleanup() {
    echo ""
    echo "🛑 Parando aplicações..."
    kill $BACKEND_PID 2>/dev/null
    kill $FRONTEND_PID 2>/dev/null
    echo "✅ Aplicações paradas"
    exit 0
}

# Captura o sinal de interrupção
trap cleanup SIGINT SIGTERM

# Mantém o script rodando
wait
