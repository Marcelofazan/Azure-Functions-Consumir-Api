## ⚙️ Azure-Functions-Consumir-Rest
Exemplo de consumio REST com HTTP Trigger Azure Functions e PowerShell em C# .NET Core 

#### 🎨 Aqui está uma demonstração do projeto
<img width="700" height="350" alt="PowerShell" src="https://github.com/user-attachments/assets/89b5b650-805f-45c8-8b85-fd5d5c825ce0" />

#### 💬 Requisitos do Projeto
- Necessário Emulador Azurite instalado

#### ⚠️ Alterar URL para a da API no arquivo **Function1**
```bash
 private const string BaseUrl = "https://[SUA_api].tryasp.net/api/Pessoa";
```

#### 🔄 Executar a aplicação
- Pressione **Windows + R** no teclado.
- Digite **powershell_ise** e pressione **Enter**.

Para iniciar o emulador abra o Powershell ou Prompt de Comando como Administrador e Digite : **azurite**


#### 🧪 Executar Endpoints
- Get All
```bash
$ts = [DateTimeOffset]::UtcNow.ToUnixTimeSeconds()
Write-Host "Invocando GET ALL (Buscar Todos)..." -ForegroundColor Cyan

$lista = Invoke-RestMethod -Uri "http://localhost:7146/api/Pessoa/Todos?t=$ts" -Method Get -Headers @{"Cache-Control"="no-cache"}

Write-Host "--- REGISTROS LOCALIZADOS NO BANCO ---" -ForegroundColor Green
$lista | Format-Table idPessoa, razaoSocial, email, telefone
```

- Get ID 
```bash
$ts = [DateTimeOffset]::UtcNow.ToUnixTimeSeconds()
Write-Host "Invocando GET Individual para o ID 17..." -ForegroundColor Cyan

$pessoa = Invoke-RestMethod -Uri "http://localhost:7146/api/Pessoa/17?t=$ts" -Method Get -Headers @{"Cache-Control"="no-cache"}

Write-Host "--- DADOS DA PESSOA SELECIONADA ---" -ForegroundColor Green
$pessoa | Format-List *
```

- Post
```bash
$body = @{
    idPessoa    = 0
    razaoSocial = "Empresa de Teste LTDA"
    cnpjCpf     = "12345678000199"
    email       = "contato@empresa.com"
    telefone    = "11999999999"
    usuario     = "admin_teste"
    senha       = "Password123!"
} | ConvertTo-Json

# Faz a requisição capturando todos os detalhes da resposta HTTP
$response = Invoke-RestMethod -Uri "http://localhost:7146/api/Pessoa" -Method Post -Body $body -ContentType "application/json"

# 1. Verifica o código de status retornado
Write-Host "Status HTTP: $($response.StatusCode)" -ForegroundColor Green

# 2. Verifica o tamanho do conteúdo retornado (se for 0, o corpo está vazio)
Write-Host "Tamanho do Conteúdo (Bytes): $($response.Content.Length)" -ForegroundColor Yellow

# 3. Imprime o texto bruto que veio da API
Write-Host "Conteúdo Bruto:" -ForegroundColor Cyan
$response.Content
```


- Put
```bash
$body = @{
    idPessoa    = 15
    razaoSocial = "Empresa Atualizada via PowerShell"
    cnpjCpf     = "12345678000199"
    email       = "novo_email@empresa.com"
    telefone    = "11988888888"
    usuario     = "admin_alterado"
    senha       = "NovaSenha456!"
} | ConvertTo-Json

Write-Host "Executando PUT (Update)..." -ForegroundColor Cyan

# Faz a requisição PUT
$respostaPut = Invoke-RestMethod -Uri "http://localhost:7146/api/Pessoa" -Method Put -Body $body -ContentType "application/json"

# Exibe o texto de confirmação retornado pela função
Write-Host "--- RESPOSTA DO UPDATE ---" -ForegroundColor Green
$respostaPut
```

- Delete
```bash
Write-Host "Executando DELETE..." -ForegroundColor Red

# Faz a requisição DELETE informando o ID diretamente na URL
$respostaDelete = Invoke-RestMethod -Uri "http://localhost:7146/api/Pessoa/15" -Method Delete

# Exibe o texto de confirmação retornado pela função
Write-Host "--- RESPOSTA DO DELETE ---" -ForegroundColor Green
$respostaDelete
```
