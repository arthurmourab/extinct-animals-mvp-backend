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
cd extinct-animals-backend
```

2. **Suba os containers**
```bash
docker-compose up -d
```

3. **Acesse a API**
- API: `http://localhost:5000`

### Parar a aplicação
```bash
docker-compose down
```

## 🔌 Endpoints

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/favorites` | Lista todos os favoritos |
| GET | `/api/favorites/{id}` | Busca favorito por ID |
| POST | `/api/favorites` | Adiciona favorito |
| PUT | `/api/favorites/{id}` | Atualiza favorito |
| DELETE | `/api/favorites/{id}` | Remove favorito |

### Exemplo de Requisição
```json
POST /api/favorites
{
  "animalId": 42,
  "nickname": "T-Rex Favorito"
}
```

### Exemplo de Resposta
```json
{
  "id": 1,
  "animalId": 42,
  "nickname": "T-Rex Favorito",
  "createdAt": "2024-12-21T10:30:00Z"
}
```