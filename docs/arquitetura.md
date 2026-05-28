# Arquitetura Do Projeto

## Estrutura Atual

### Backend

Local: `backend/ControlePromotores.Api`

Principais pastas:

- `Controllers/`: endpoints HTTP.
- `Services/`: regras de negócio.
- `Models/`: entidades.
- `DTOs/`: contratos de entrada e saída.
- `BD/`: `DbContext`.
- `Data/`: inicialização e sincronizações necessárias.
- `Utils/`: helpers, incluindo horário local e dias permitidos.

### Testes

Local: `backend/ControlePromotores.Api.Tests`

Os testes usam xUnit e validam regras centrais de empresas, dias permitidos, registro de entrada/saída, atendimento restaurado e relatórios. O estado final validado tem 14 testes passando.

### Frontend

Local: `frontend/`

Principais pastas:

- `css/`: estilos.
- `img/`: imagens.
- `js/`: chamadas de API e lógica das telas.
- arquivos `.html`: telas do sistema.

### Banco De Dados

Arquivo oficial:

- `database/PromoterAccessControlDB.sql`

O SQL oficial é a fonte principal do banco nesta versão. Migrations do Entity Framework foram avaliadas e deixadas como melhoria futura.

## Padrão Adotado

O backend segue separação simples em camadas:

- controllers expõem endpoints;
- services concentram regras de negócio;
- DTOs definem contratos;
- models representam entidades;
- `PromotoresContext` configura persistência.

## Decisões Relevantes

- Datas são gravadas em UTC no banco.
- A interface, relatórios e exportação exibem horários em horário local.
- Entrada valida vínculo, empresa/promotor ativos e dias permitidos.
- Saída não valida dia permitido, pois deve encerrar atendimento já aberto.
- Atendimento ativo é reconstruído a partir do banco por entrada sem saída posterior do mesmo promotor e empresa.
- O dashboard usa gráficos no frontend com dados da API.

## Observação

A arquitetura é suficiente para o escopo acadêmico do TCC. Melhorias como migrations formais, CI e testes E2E ficam como evolução futura.
