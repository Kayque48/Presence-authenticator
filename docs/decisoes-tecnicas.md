# Decisões Técnicas

## Banco De Dados

- O MySQL é o banco oficial do projeto.
- O arquivo `database/PromoterAccessControlDB.sql` é a base oficial para criação do banco.
- Migrations do Entity Framework foram avaliadas e ficaram como melhoria futura.
- O projeto não deve apresentar migrations como fonte oficial do schema nesta versão.

## Horário

- Datas e horários são gravados em UTC no banco.
- A interface, os relatórios e a exportação CSV exibem os horários em horário local.
- A validação de dias permitidos para entrada usa o dia local esperado pelo usuário.

## Registro De Ponto

- Entrada valida vínculo, status ativo da empresa/promotor e dia permitido.
- Saída não valida dia permitido, porque deve encerrar um atendimento já aberto.
- Atendimento ativo é identificado por entrada sem saída posterior do mesmo promotor e empresa.
- A tela de registro reconstrói atendimentos ativos a partir do banco após recarregar ou reiniciar o backend.

## Relatórios E Exportação

- A exportação oficial é CSV.
- Não há exportação Excel nativa nesta versão.
- O CSV exporta entrada, saída e duração.
- O nome do arquivo inclui período e filtros quando aplicável.

## Dashboard

- O dashboard final possui indicadores e gráficos.
- A documentação final apresenta o dashboard como recurso ativo da versão aprovada.

## Testes

- Os testes automatizados usam xUnit.
- O estado final validado possui 14 testes passando.
- Os testes cobrem regras principais sem substituir o reteste manual da Ultimate Demo.

## Escopo Acadêmico

- O projeto está pronto para apresentação do TCC.
- Melhorias como CI, migrations formais, testes E2E e hardening de segurança ficam para evolução futura.
