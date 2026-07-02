# Plano de migração Linux para Primo Auto Eletrica

## Objetivo
Deixar a nova base Avalonia funcional no Linux, com inicialização, navegação básica, dados e módulos operacionais mínimos.

## Fase 1 — Base e infraestrutura
- [x] Criar projeto Avalonia Linux
- [x] Ajustar startup para headless/simulação
- [x] Criar shell principal da aplicação
- [x] Criar módulo PDV inicial
- [x] Validar build e simulação de startup

## Fase 2 — Estrutura de navegação
- [x] Criar menu lateral e navegação entre módulos
- [x] Implementar view model base para telas
- [ ] Implementar estado de carregamento/erro

## Fase 3 — Persistência e dados
- [x] Integrar SQLite local compatível com Linux
- [ ] Criar seed inicial de dados básicos
- [x] Garantir que a aplicação abra sem depender de Windows

## Fase 4 — Módulos operacionais
- [ ] Portar estoque
- [ ] Portar orçamentos
- [ ] Portar clientes
- [ ] Portar fornecedores

## Fase 5 — Qualidade e validação
- [ ] Rodar smoke tests de inicialização
- [ ] Rodar simulações de navegação
- [ ] Rodar validação de persistência
- [ ] Documentar limitações do ambiente
