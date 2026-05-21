# Arquitetura do Projeto

## Estrutura atual

### Backend
Local: `backend/ControlePromotores.Api`

Principais pastas:
- `Controllers/`
- `Services/`
- `Models/`
- `DTOs/`
- `Data/`
- `BD/`
- `Utils/`

### Frontend
Local: `frontend/`

Principais pastas:
- `css/`
- `img/`
- `js/`

### Banco de dados
Local principal relacionado ao schema:
- `BD/PromoterAccessControlDB.sql`

## Padrão adotado
O backend segue uma separação por camadas simples:
- Controllers para exposição de endpoints
- Services para regras de negócio
- Models para entidades
- DTOs para entrada/saída de dados
- DbContext para persistência

## Observações
A arquitetura atual é suficiente para TCC e manutenção inicial, embora ainda existam oportunidades de refinamento futuro.