# Manual De Reteste

## Objetivo

Validar rapidamente o fluxo principal antes da apresentação ou merge final.

## Comandos Técnicos

Rodar testes:

```bash
dotnet test backend/ControlePromotores.Api.Tests/ControlePromotores.Api.Tests.csproj --no-restore
```

Resultado esperado:

- 14 testes aprovados.
- 0 falhas.

Rodar build:

```bash
dotnet build backend/ControlePromotores.Api/ControlePromotores.Api.sln --no-restore
```

Resultado esperado:

- 0 warnings.
- 0 erros.

## Checklist Manual

1. Iniciar MySQL com o banco criado a partir de `database/PromoterAccessControlDB.sql`.
2. Iniciar a API.
3. Servir o frontend localmente.
4. Fazer login.
5. Conferir empresas.
6. Criar ou editar empresa com CNPJ válido.
7. Conferir mensagem de CNPJ duplicado quando aplicável.
8. Conferir busca de CEP e mensagem de CEP não encontrado quando aplicável.
9. Criar ou editar promotor comum.
10. Vincular promotor a empresa e configurar dias permitidos.
11. Registrar entrada em dia permitido.
12. Confirmar que o promotor aparece em atendimento.
13. Reiniciar o backend com atendimento aberto.
14. Recarregar Registro de Ponto.
15. Confirmar que o atendimento aberto reaparece.
16. Alterar dias permitidos para simular dia não permitido.
17. Registrar saída e confirmar que ela encerra o atendimento.
18. Confirmar que entrada em dia não permitido é bloqueada.
19. Abrir dashboard e conferir indicadores e gráficos.
20. Abrir histórico/relatórios.
21. Conferir entrada, saída, duração e texto "Não" quando aplicável.
22. Exportar CSV.
23. Conferir nome do arquivo, entrada, saída e duração.

## Critério De Aprovação

O reteste é aprovado se:

- login funciona;
- entrada e saída funcionam;
- atendimento ativo reaparece após reinício;
- dashboard carrega indicadores e gráficos;
- relatórios mostram dados coerentes;
- CSV exporta entrada, saída e duração;
- testes e build passam.

## Observações

- O banco salva horários em UTC.
- A interface, relatórios e CSV exibem horários em horário local.
- A saída não valida dia permitido.
- Migrations são melhoria futura e não fazem parte do reteste final.
