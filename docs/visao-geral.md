# Visão Geral Do Projeto

## Nome

Promoter Access Control / Controle de Promotores

## Objetivo

Sistema acadêmico para controle de promotores em empresas, com cadastro, vínculo, entrada, saída, dashboard, relatórios e exportação CSV.

## Stack

- Backend: ASP.NET Core.
- Banco de dados: MySQL.
- Base oficial do banco: `database/PromoterAccessControlDB.sql`.
- Frontend: HTML, CSS e JavaScript.
- Autenticação: JWT.
- Senhas: BCrypt.
- Testes automatizados: xUnit.

## Estado Final

O fluxo principal foi validado na Ultimate Demo e a branch está tecnicamente pronta para apresentação e merge, salvo bug crítico.

Itens validados:

- login;
- empresas;
- promotores comuns e exclusivos;
- vínculo promotor/empresa;
- registro de entrada e saída;
- atendimento ativo reconstruído após reinício;
- dashboard com gráficos;
- histórico e relatórios;
- exportação CSV;
- horário UTC no banco e horário local na interface;
- 14 testes automatizados passando.

## Melhorias Futuras

- migrations formais;
- CI;
- testes E2E;
- endurecimento de segurança para produção;
- refatorações estruturais fora do escopo do TCC.
