# Plataforma de Educação Online — DevIO Módulo 3

Este projeto faz parte do terceiro módulo do MBA DevXpert da Desenvolvedor.IO.  
Trata-se de uma **plataforma educacional online**, construída com foco em práticas modernas de arquitetura, como:

- DDD (Domain-Driven Design)
- TDD (Test-Driven Development)
- CQRS (Command Query Responsibility Segregation)
- ASP.NET Core 8
- EF Core com SQLite (para desenvolvimento) e SQL Server (produção)

---

## Estrutura

- **src/Api.Web** — API principal (endpoints, DI, contexto, controllers)
- **src/BC.Conteudo** — Cursos e Aulas
- **src/BC.Alunos** — Alunos, Matrículas e Certificados
- **src/BC.Pagamentos** — Processamento de Pagamentos
- **tests/** — Testes unitários e de integração para cada BC

---

## Como rodar

# Restaurar pacotes
dotnet restore

# Rodar testes
dotnet test

# Rodar API
cd src/Api.Web
dotnet run

# JWT
- Observação: Para acessar endpoints protegidos, o token JWT deve ser enviado no header Authorization no formato Bearer {token}; a ausência do prefixo Bearer resultará em erro 401 (Unauthorized).
