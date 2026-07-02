# Guia de Instalação e Uso — Primo Auto Elétrica (Migração Linux / Avalonia)

Este guia detalha o passo a passo para configurar, compilar, instalar e executar o projeto `PrimoAutoEletricaAvalonia` em um ambiente Linux.

---

## 1. Visão geral do projeto

### Estrutura relevante

- `/home/ciro/Projetos/PrimoAutoEletrica/PrimoAutoEletricaAvalonia/PrimoAutoEletricaAvalonia`
  - `PrimoAutoEletricaAvalonia.csproj` — projeto Avalonia atual para Linux
  - `Program.cs` — ponto de entrada com modo headless e inicialização de dados
  - `MainWindow.axaml` / `MainWindow.axaml.cs` — shell principal da interface
  - `Views/` — telas paginadas como `PdvView`, `EstoqueView`, `OrcamentosView`
  - `ViewModels/` — view model principal e navegação
  - `Services/` — serviço de persistência SQLite local

- `Installer/` — scripts e configurações para empacotamento e instalação (principalmente Windows/Arch)
- `Docs/` — documentação do projeto e guias de suporte

### O que está funcionando

- Aplicação compilável com .NET 10
- Interface Avalonia para Linux/desktop
- Persistência local usando SQLite (`primoauto.sqlite`)
- Modo headless para validação em ambientes sem display gráfico
- Simulação de fluxo de inicialização e navegação exibida no terminal

---

## 2. Pré-requisitos do ambiente Linux

### Dependências mínimas

1. `bash`
2. .NET SDK 10.0
3. `curl` ou `wget` para instalar o .NET local, se necessário
4. Um terminal com acesso a `~/.dotnet`

### Instalação recomendada do .NET local

O projeto foi validado com um SDK local em `~/.dotnet`. Se você ainda não tiver instalado:

```bash
mkdir -p "$HOME/.dotnet"
cd /tmp
curl -sSL https://dot.net/v1/dotnet-install.sh -o dotnet-install.sh
bash dotnet-install.sh --channel 10.0 --install-dir "$HOME/.dotnet" --architecture x64
```

Em seguida, carregue o runtime no terminal:

```bash
export DOTNET_ROOT="$HOME/.dotnet"
export PATH="$HOME/.dotnet:$HOME/.dotnet/tools:$PATH"
```

> Se você usa `~/.bashrc` ou `~/.zshrc`, adicione essas linhas para manter o ambiente persistente.

---

## 3. Como preparar o projeto

### Passo 1: Entrar na pasta do projeto Avalonia

```bash
cd /home/ciro/Projetos/PrimoAutoEletrica/PrimoAutoEletricaAvalonia/PrimoAutoEletricaAvalonia
```

### Passo 2: Restaurar pacotes NuGet

```bash
dotnet restore
```

### Passo 3: Compilar o projeto

```bash
dotnet build -c Debug
```

Se tudo estiver correto, você verá uma saída como:

- `PrimoAutoEletricaAvalonia net10.0 êxito(s)`

---

## 4. Como executar a aplicação

### 4.1 Modo gráfico (quando há display disponível)

Se você estiver em uma sessão X11/Wayland, use:

```bash
cd /home/ciro/Projetos/PrimoAutoEletrica/PrimoAutoEletricaAvalonia/PrimoAutoEletricaAvalonia
export DOTNET_ROOT="$HOME/.dotnet"
export PATH="$HOME/.dotnet:$HOME/.dotnet/tools:$PATH"
dotnet run -c Debug
```

### 4.2 Modo headless / validação no terminal

Este é o modo recomendado em servidores ou quando não há display gráfico.

```bash
cd /home/ciro/Projetos/PrimoAutoEletrica/PrimoAutoEletricaAvalonia/PrimoAutoEletricaAvalonia
export DOTNET_ROOT="$HOME/.dotnet"
export PATH="$HOME/.dotnet:$HOME/.dotnet/tools:$PATH"
dotnet run -c Debug -- --headless
```

A execução em headless exibirá no terminal:

- inicialização da aplicação
- criação do banco SQLite
- simulação de fluxo de navegação
- gravação de dados de status

---

## 5. Onde fica o banco de dados SQLite

O arquivo é criado automaticamente no diretório de saída do build:

```text
/home/ciro/Projetos/PrimoAutoEletrica/PrimoAutoEletricaAvalonia/PrimoAutoEletricaAvalonia/bin/Debug/net10.0/primoauto.sqlite
```

Se desejar usar outro local, edite `PrimoAutoEletricaAvalonia/Services/LocalDataService.cs` e passe um caminho customizado no construtor.

---

## 6. Comandos úteis de diagnóstico

### Verificar .NET instalado corretamente

```bash
export DOTNET_ROOT="$HOME/.dotnet"
export PATH="$HOME/.dotnet:$HOME/.dotnet/tools:$PATH"
dotnet --info
```

### Verificar o arquivo `global.json`

O projeto Avalonia não depende diretamente do `global.json` do projeto original. Mas se você estiver no root do repositório, use:

```bash
cd /home/ciro/Projetos/PrimoAutoEletrica/PrimoAutoEletricaAvalonia/PrimoAutoEletricaAvalonia
dotnet build -c Debug
```

### Limpar build anterior

```bash
dotnet clean
```

---

## 7. Como gerar uma versão pública

### Publicar a aplicação

```bash
cd /home/ciro/Projetos/PrimoAutoEletrica/PrimoAutoEletricaAvalonia/PrimoAutoEletricaAvalonia
dotnet publish -c Release -r linux-x64 --self-contained false --output ./publish
```

Isso criará uma versão pronta para execução em `./publish`.

### Executar a versão publicada

```bash
cd /home/ciro/Projetos/PrimoAutoEletrica/PrimoAutoEletricaAvalonia/PrimoAutoEletricaAvalonia/publish
export DOTNET_ROOT="$HOME/.dotnet"
export PATH="$HOME/.dotnet:$HOME/.dotnet/tools:$PATH"
dotnet PrimoAutoEletricaAvalonia.dll --headless
```

---

## 8. Passo a passo de instalação completa

### Passo 1: Preparar diretório

```bash
mkdir -p "$HOME/Projetos/PrimoAutoEletrica"
cd "$HOME/Projetos/PrimoAutoEletrica"
```

### Passo 2: Clonar ou copiar o repositório

```bash
# se for via git
git clone <url-do-repositorio> .
```

### Passo 3: Instalar dotnet local

```bash
mkdir -p "$HOME/.dotnet"
cd /tmp
curl -sSL https://dot.net/v1/dotnet-install.sh -o dotnet-install.sh
bash dotnet-install.sh --channel 10.0 --install-dir "$HOME/.dotnet" --architecture x64
```

### Passo 4: Configurar variáveis

```bash
export DOTNET_ROOT="$HOME/.dotnet"
export PATH="$HOME/.dotnet:$HOME/.dotnet/tools:$PATH"
```

### Passo 5: Compilar o projeto Avalonia

```bash
cd /home/ciro/Projetos/PrimoAutoEletrica/PrimoAutoEletricaAvalonia/PrimoAutoEletricaAvalonia
dotnet restore
dotnet build -c Debug
```

### Passo 6: Executar em modo de validação

```bash
dotnet run -c Debug -- --headless
```

### Passo 7: Verificar banco SQLite

```bash
ls -l bin/Debug/net10.0/primoauto.sqlite
sqlite3 bin/Debug/net10.0/primoauto.sqlite ".tables"
```

---

## 9. Problemas comuns e soluções

### 9.1 Erro de display gráfico

Se aparecer erro de display, use o modo headless:

```bash
dotnet run -c Debug -- --headless
```

### 9.2 Erros de SDK ou global.json

Se o SDK errado for usado, confirme:

```bash
dotnet --version
```

E rode o build dentro do diretório Avalonia:

```bash
cd /home/ciro/Projetos/PrimoAutoEletrica/PrimoAutoEletricaAvalonia/PrimoAutoEletricaAvalonia
dotnet build -c Debug
```

### 9.3 Dependências do SQLite

O projeto usa `System.Data.SQLite`. Se houver erro no runtime, instale o pacote base da sua distribuição ou use a versão x64 do `.NET`.

---

## 10. Estrutura de pastas e arquivos importantes

```text
/home/ciro/Projetos/PrimoAutoEletrica/
  Docs/
  Installer/
  PrimoAutoEletricaAvalonia/
    PrimoAutoEletricaAvalonia/
      PrimoAutoEletricaAvalonia.csproj
      Program.cs
      App.axaml
      MainWindow.axaml
      Views/
      ViewModels/
      Services/
      bin/Debug/net10.0/
  PrimoAutoEletrica/
    PrimoAutoEletrica.csproj
    ... (projeto WPF original)
```

### Arquivos chave no projeto Avalonia

- `Program.cs` — inicialização e modo headless
- `MainWindow.axaml` — interface principal do shell
- `MainWindow.axaml.cs` — lógica de navegação
- `Services/LocalDataService.cs` — persistência SQLite local
- `Services/SimulationService.cs` — simulação de fluxo observável

---

## 11. Observações finais

- Este guia é específico para o projeto `PrimoAutoEletricaAvalonia`, que é a versão Linux/Avalonia do sistema.
- O projeto original `PrimoAutoEletrica` é um aplicativo WPF Windows e não roda nativamente no Linux.
- Sempre execute os comandos acima dentro de `PrimoAutoEletricaAvalonia/PrimoAutoEletricaAvalonia` para evitar conflito com `global.json` ou outras configurações do root.

---

### Contato técnico

Se precisar de suporte adicional, documente o comando usado e a saída de erro.

---

*Documento criado com base no estado atual do repositório e nos arquivos de instalação existentes.*
