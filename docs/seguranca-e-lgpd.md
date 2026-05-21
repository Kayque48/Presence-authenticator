# Segurança e LGPD

## Segurança implementada
- Autenticação com JWT
- Hash de senha com BCrypt
- Controle de acesso por perfil
- Integração com MySQL oficial

## Limitações atuais
- CORS ainda amplo
- Segredos locais ainda precisam de tratamento mais profissional
- Token armazenado no frontend
- Ausência de mecanismos avançados de rate limiting e revogação

## Dados pessoais tratados
- Nome
- CPF
- Telefone
- E-mail
- Vínculo com empresa
- Registros de entrada e saída

## Considerações LGPD
O projeto trata dados pessoais relevantes e, em ambiente real, exigiria:
- minimização de dados
- política de retenção
- controle mais rígido de exportação
- mascaramento parcial de dados em telas e relatórios
- base legal e governança de acesso

## Posição para apresentação
O sistema já demonstra preocupação inicial com segurança, mas não deve ser apresentado como solução corporativa finalizada em compliance.