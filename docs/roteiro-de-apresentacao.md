# Roteiro De Apresentação

## Ordem Sugerida

1. Apresentar o problema: controle manual de entrada e saída de promotores.
2. Explicar o objetivo do sistema.
3. Mostrar rapidamente a arquitetura: frontend, API ASP.NET Core e MySQL.
4. Fazer login.
5. Cadastrar ou abrir uma empresa.
6. Cadastrar ou abrir um promotor.
7. Explicar vínculo, promotor comum e promotor exclusivo.
8. Registrar entrada.
9. Mostrar promotor em atendimento.
10. Mencionar que atendimentos ativos são reconstruídos a partir do banco após reinício.
11. Registrar saída.
12. Abrir dashboard com indicadores e gráficos.
13. Abrir histórico/relatórios.
14. Exportar CSV.
15. Mostrar rapidamente que existem testes automatizados xUnit com 14 testes passando.
16. Encerrar com limitações conscientes e melhorias futuras.

## Pontos Fortes Para Mostrar

- Fluxo principal completo e validado.
- Integração com MySQL usando SQL oficial.
- Regras de entrada, saída e dias permitidos.
- Saída permitida para encerrar atendimento aberto.
- Atendimento ativo restaurado após reinício.
- Dashboard com gráficos.
- Relatórios e exportação CSV.
- Testes automatizados com xUnit.
- Separação em camadas no backend.

## Pontos Para Mencionar Com Cautela

- Projeto acadêmico, não produto final de produção.
- Migrations ficaram como melhoria futura; o SQL oficial é a base do banco.
- Segurança/LGPD têm tratamento inicial, mas não compliance completo.
- Segredos reais devem ficar fora do repositório.

## Checklist Rápido Antes Da Apresentação

- API iniciada.
- Banco MySQL disponível.
- Frontend servido localmente.
- Login testado.
- Dados de empresa e promotor disponíveis.
- Entrada/saída testadas.
- Dashboard, relatórios e CSV conferidos.
