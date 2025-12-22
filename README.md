# Extinct Animals API - Backend

API RESTful em .NET para gerenciamento de favoritos de animais extintos com PostgreSQL.

## 📋 Descrição

Backend que permite aos usuários salvar, visualizar, editar e remover animais extintos favoritos com apelidos personalizados.

**Tecnologias:** .NET 8.0 | Entity Framework Core | PostgreSQL

## 🐳 Instalação com Docker

### Pré-requisitos
- Docker
- Docker Compose

### Executar a aplicação

1. **Clone o repositório**
```bash
git clone <url-do-repositorio>
cd extinct-animals-mvp-api
```

2. **Suba os containers**
```bash
docker-compose up -d
```

3. **Acesse a API**
- API: `http://localhost:44398/v0/`

### Parar a aplicação
```bash
docker-compose down
```

## 🔌 Endpoints

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/v0/animal/all` | Lista todos os favoritos |
| GET | `/v0/animal/` | Busca favorito por nome (nos parâmetros) |
| POST | `/v0/animal` | Adiciona favorito |
| PATCH | `/v0/animal/{id}` | Atualiza favorito |
| DELETE | `/v0/animal/{id}` | Remove favorito |
