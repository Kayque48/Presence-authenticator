# Fluxo Funcional

## Fluxo Principal Validado

1. Login no sistema.
2. Cadastro de empresa.
3. Cadastro de promotor.
4. Vinculação do promotor à empresa.
5. Configuração de promotor comum ou exclusivo.
6. Registro de entrada.
7. Visualização de promotores em atendimento.
8. Reinício do backend com atendimento aberto.
9. Recarregamento da tela e reconstrução dos atendimentos ativos.
10. Registro de saída.
11. Consulta do dashboard com gráficos.
12. Consulta de histórico e relatórios.
13. Exportação CSV.

## Regras Principais

- Promotor comum depende de vínculo com empresa e dias permitidos.
- Promotor exclusivo segue sua regra de vínculo exclusivo.
- Entrada valida o dia permitido usando o dia local esperado para o usuário.
- Saída encerra atendimento aberto e não valida dia permitido.
- O sistema considera atendimento ativo quando existe entrada sem saída posterior do mesmo promotor e empresa.
- Entrada e saída são armazenadas em UTC.
- Interface, relatórios e CSV exibem horário local.

## Fluxos Validados

- Autenticação.
- Empresas.
- Promotores.
- Entrada.
- Atendimento ativo.
- Atendimento restaurado após reinício.
- Saída.
- Dashboard.
- Relatórios.
- CSV.

## Observação

O fluxo principal está pronto para apresentação. Ajustes futuros devem ser tratados como evolução, não como bloqueio da banca.
