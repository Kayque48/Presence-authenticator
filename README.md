> [English version](README_EN.md)

# Controle de Promotores

Sistema acadêmico para gerenciamento de acesso e permanência de promotores em empresas, desenvolvido como Trabalho de Conclusão de Curso em Análise e Desenvolvimento de Sistemas.

O projeto demonstra integração entre frontend web, API REST em ASP.NET Core, banco relacional MySQL, autenticação JWT, relatórios, exportação CSV, dashboard com gráficos e testes automatizados.

## Objetivo

Centralizar o controle operacional de promotores, permitindo:

- cadastro de empresas e promotores;
- vínculo entre promotores e empresas;
- distinção entre promotor comum e promotor exclusivo;
- registro de entrada e saída;
- reconstrução de atendimentos ativos após reinício do backend;
- cálculo de permanência;
- consulta de dashboard, histórico e relatórios;
- exportação CSV para análise externa.

## Stack Tecnológico

| Camada | Tecnologia |
| --- | --- |
| Backend | ASP.NET Core (C#) |
| Banco de dados | MySQL com SQL oficial |
| Frontend | HTML5, CSS3 e JavaScript vanilla |
| Autenticação | JWT Bearer Token |
| ORM | Entity Framework Core |
| Segurança de senha | BCrypt |
| Testes | xUnit |

## Estrutura Do Projeto

```text
PromoterAccessControl/
├── backend/
│   ├── ControlePromotores.Api/
│   │   ├── Controllers/
│   │   ├── Services/
│   │   ├── Models/
│   │   ├── DTOs/
│   │   ├── BD/
│   │   ├── Data/
│   │   └── Utils/
│   └── ControlePromotores.Api.Tests/
├── frontend/
│   ├── css/
│   ├── img/
│   ├── js/
│   └── *.html
├── database/
│   └── PromoterAccessControlDB.sql
└── docs/
```

O arquivo `database/PromoterAccessControlDB.sql` é a base oficial do banco MySQL. Migrations do Entity Framework foram avaliadas e ficaram como melhoria futura, não como fonte oficial nesta versão.

## Funcionalidades Implementadas

### Autenticação

- Login com usuário e senha.
- Geração e validação de JWT.
- Controle de acesso por perfil.
- Senhas armazenadas com hash BCrypt.

### Empresas E Promotores

- CRUD de empresas.
- CRUD de promotores.
- Validações de CPF, CNPJ, e-mail e vínculos.
- Suporte a promotor comum e promotor exclusivo.
- Controle de dias permitidos para entrada.

### Registro De Ponto

- Entrada validada por vínculo, empresa ativa, promotor ativo e dia permitido.
- Saída sem validação de dia permitido, para permitir encerramento de atendimento já aberto.
- Atendimento ativo identificado por entrada sem saída posterior do mesmo promotor e empresa.
- Lista de promotores em atendimento reconstruída a partir do banco ao abrir ou recarregar a tela.
- Datas salvas em UTC no banco.
- Horários exibidos em horário local na interface, relatórios e exportação.

### Dashboard, Relatórios E Exportação

- Dashboard com indicadores e gráficos.
- Relatórios por período, empresa e promotor.
- Histórico com entrada, saída, duração e indicação de dia correto.
- Exportação CSV com entrada, saída e duração.
- Nome de arquivo CSV com período e filtros quando aplicável.

## Como Executar

### Pré-requisitos

- .NET SDK compatível com o projeto.
- MySQL Server.
- Servidor HTTP local para o frontend, como Live Server, `http-server` ou `python -m http.server`.

### Banco De Dados

Execute o SQL oficial no MySQL:

```bash
mysql -u root -p < database/PromoterAccessControlDB.sql
```

Configure dados locais em `backend/ControlePromotores.Api/appsettings.Development.json`. Esse arquivo é local e não deve versionar segredos reais:

```json
{
  "UseSqlite": false,
  "ConnectionStrings": {
    "MySqlConnection": "Server=localhost;Port=3306;Database=promoter_checkin;User Id=root;Password=sua_senha;"
  },
  "Jwt": {
    "Key": "sua-chave-secreta-minimo-32-caracteres",
    "Issuer": "ControlePromotoresAPI",
    "Audience": "ControlePromotoresClient",
    "ExpirationMinutes": 1440
  }
}
```

### Backend

```bash
cd backend/ControlePromotores.Api
dotnet restore
dotnet run
```

Endereços locais usuais:

- API HTTP: `http://localhost:5297`
- Swagger: `http://localhost:5297/swagger`

### Frontend

```bash
cd frontend
python -m http.server 8000
```

Depois acesse `http://localhost:8000`.

## Testes E Build

Validação final da branch:

- `dotnet test` aprovado com 14 testes.
- `dotnet build` aprovado com 0 warnings e 0 erros.
- Ultimate Demo aprovada no fluxo principal.

Comandos recomendados:

```bash
dotnet test backend/ControlePromotores.Api.Tests/ControlePromotores.Api.Tests.csproj --no-restore
dotnet build backend/ControlePromotores.Api/ControlePromotores.Api.sln --no-restore
```

Os testes automatizados usam xUnit e cobrem regras centrais de empresas, dias permitidos, registro de entrada/saída, atendimento restaurado e relatórios.

## Fluxo Principal Validado

1. Login.
2. Cadastro de empresa.
3. Cadastro de promotor.
4. Vínculo do promotor à empresa.
5. Registro de entrada.
6. Visualização de promotores em atendimento.
7. Reinício do backend mantendo atendimento ativo.
8. Registro de saída.
9. Consulta de dashboard com gráficos.
10. Consulta de histórico e relatórios.
11. Exportação CSV.

## Status Final

Versão tecnicamente pronta para apresentação e merge, com o código congelado salvo bug crítico.

Implementado e validado:

- ASP.NET Core com arquitetura em camadas.
- MySQL usando SQL oficial.
- Frontend HTML/CSS/JS.
- JWT e BCrypt.
- Dashboard com gráficos.
- Relatórios e CSV.
- Regras de promotor comum/exclusivo.
- Horário UTC no banco e horário local na interface.
- Testes xUnit com 14 testes passando.

Melhorias futuras:

- adoção formal de migrations;
- pipeline de CI;
- testes E2E de navegador;
- tratamento profissional de segredos;
- revisão de CORS e endurecimento para produção;
- refatorações estruturais fora do escopo do TCC.

## Segurança E LGPD

O projeto possui autenticação JWT, hash de senha com BCrypt e validações de entrada. Por ser um TCC, não deve ser apresentado como solução corporativa finalizada em compliance LGPD.

Dados pessoais tratados:

- nome;
- CPF;
- telefone;
- e-mail;
- vínculo com empresa;
- registros de entrada e saída.

Em produção, seriam necessários retenção formal de dados, controle mais rígido de exportação, mascaramento consistente, gestão de segredos e governança de acesso.

## Documentação Adicional

- [Visão Geral](docs/visao-geral.md)
- [Arquitetura](docs/arquitetura.md)
- [Fluxo Funcional](docs/fluxo-funcional.md)
- [Decisões Técnicas](docs/decisoes-tecnicas.md)
- [Manual de Reteste](docs/manual-de-reteste.md)
- [Roteiro de Apresentação](docs/roteiro-de-apresentacao.md)
- [Segurança e LGPD](docs/seguranca-e-lgpd.md)
- [Pendências Técnicas](docs/pendencias-tecnicas.md)

## Equipe

- Camila: desenvolvimento backend
- Kayque: banco de dados
- Mateus: desenvolvimento frontend

TCC em Análise e Desenvolvimento de Sistemas.
