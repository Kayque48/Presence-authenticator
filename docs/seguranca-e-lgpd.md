# Segurança E LGPD

## Segurança Implementada

- Autenticação com JWT.
- Hash de senha com BCrypt.
- Controle de acesso por perfil.
- Validação de entrada em DTOs e services.
- Integração com MySQL oficial.
- Separação entre configuração versionada e configuração local esperada em `appsettings.Development.json`.

## Limitações Atuais

- CORS ainda amplo para facilitar o ambiente acadêmico/local.
- Token armazenado no frontend.
- Rate limiting não implementado.
- Revogação avançada de token não implementada.
- Gestão profissional de segredos fica como melhoria futura.

## Dados Pessoais Tratados

- Nome.
- CPF.
- Telefone.
- E-mail.
- Vínculo com empresa.
- Registros de entrada e saída.

## Considerações LGPD

O projeto demonstra preocupação inicial com segurança, mas não deve ser apresentado como solução corporativa finalizada em compliance LGPD.

Em ambiente real, seriam necessários:

- política formal de retenção;
- minimização de dados;
- mascaramento consistente;
- controle mais rigoroso de exportação;
- governança de acesso;
- documentação de base legal;
- processo de exclusão ou anonimização quando aplicável.

## Posição Para A Banca

Para o TCC, o sistema mostra autenticação, controle de acesso, hash de senha e preocupação com dados pessoais. As limitações restantes devem ser apresentadas como evolução futura para produção.
