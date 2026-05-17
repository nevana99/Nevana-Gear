# Nevana Gear

Sistema de gestão de ferramentas de almoxarifado. Controle de inventário, retiradas, devoluções e perdas de ferramentas, com relatórios e exportação para Excel.

---

## Stack

| Camada      | Tecnologia                                      |
|-------------|------------------------------------------------|
| Backend     | .NET 10 · Clean Architecture · Dapper · MySQL  |
| Auth        | JWT · Argon2                                   |
| Frontend    | Vue 3 · TypeScript · Tailwind CSS 4 · Heroicons |
| PWA         | vite-plugin-pwa                                |
| Banco       | MySQL 8.4 via Docker                           |

---

## Estrutura do Projeto

```
Nevana-Gear/
├── backend/
│   ├── NevanaGear.Api/          # Controllers, Program.cs, appsettings
│   ├── NevanaGear.Application/  # Services, DTOs, Interfaces
│   ├── NevanaGear.Domain/       # Entidades e Enums
│   └── NevanaGear.Infrastructure/ # Dapper, Repositórios, JWT, Argon2, Excel
├── frontend/
│   └── src/
│       ├── core/
│       │   ├── config/          # environment.ts
│       │   ├── components/      # AppLayout, AppToast, AppConfirmDialog, etc.
│       │   ├── models/          # Interfaces e tipos TypeScript
│       │   ├── services/        # Comunicação com a API (Axios)
│       │   └── shared/          # Composables, formatters, auth helpers
│       └── pages/               # Views da aplicação
├── docker-compose.yml
└── README.md
```

---

## Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js 20+](https://nodejs.org/)
- [Docker](https://www.docker.com/)

---

## Como Rodar

### 1. Subir o banco de dados MySQL

```bash
docker compose up -d
```

Aguarde o container ficar saudável (cerca de 15 segundos).

### 2. Criar o banco e as tabelas

Conecte-se ao MySQL e execute o **Script SQL** disponível no final deste arquivo:

```bash
# Acesso via container
docker exec -it nevana-gear-mysql mysql -unevana -pnevana123 nevana_gear
```

Cole e execute o script SQL abaixo na sessão aberta.

### 3. Rodar o backend

```bash
cd backend
dotnet run --project NevanaGear.Api/NevanaGear.Api.csproj
```

A API ficará disponível em: **http://localhost:5194**

### 4. Rodar o frontend

```bash
cd frontend
npm install
npm run dev
```

O frontend ficará disponível em: **http://localhost:5173**

---

## Configuração

### Backend — `backend/NevanaGear.Api/appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=nevana_gear;User=nevana;Password=nevana123;TreatTinyAsBoolean=true;"
  },
  "Jwt": {
    "Issuer": "NevanaGear",
    "Audience": "NevanaGear",
    "ExpiresMinutes": 480,
    "Key": "NevanaGear-Dev-Key-Change-Me-At-Least-32-Chars"
  }
}
```

> **Importante:** Troque `Jwt:Key` por uma chave aleatória e segura antes de publicar em produção.

### Frontend — `frontend/src/core/config/environment.ts`

```typescript
export const env = {
  apiBaseUrl: import.meta.env.VITE_API_URL ?? 'http://localhost:5194/api'
}
```

---

## Enums

| Enum                  | Valores                                                    |
|-----------------------|------------------------------------------------------------|
| `ToolStatus`          | `1 = Disponível`, `2 = Em Uso`, `3 = Perdida`, `4 = Inativa` |
| `CollaboratorStatus`  | `1 = Ativo`, `2 = Inativo`                                 |
| `ToolMovementType`    | `1 = Retirada`, `2 = Devolução`, `3 = Perda`              |

---

## Perguntas Secretas

| ID | Pergunta                                           |
|----|----------------------------------------------------|
| 1  | Qual era o nome do seu primeiro animal de estimação? |
| 2  | Qual é o nome da cidade onde você nasceu?          |
| 3  | Qual era o apelido da sua infância?                |
| 4  | Qual é o nome da sua primeira escola?              |
| 5  | Qual é o nome do seu melhor amigo de infância?     |

---

## Endpoints da API

Todos os endpoints abaixo (exceto `/api/auth/*`) exigem o header:
```
Authorization: Bearer <token>
```

### Autenticação

| Método | Rota                                   | Descrição                        |
|--------|----------------------------------------|----------------------------------|
| GET    | `/api/auth/secret-questions`           | Lista as perguntas secretas      |
| POST   | `/api/auth/register`                   | Cadastro de novo usuário         |
| POST   | `/api/auth/login`                      | Login e geração de token JWT     |
| GET    | `/api/auth/recovery-question/{user}`   | Retorna a pergunta secreta do usuário |
| POST   | `/api/auth/reset-password`             | Redefine a senha via pergunta secreta |

### Dashboard

| Método | Rota                    | Descrição                        |
|--------|-------------------------|----------------------------------|
| GET    | `/api/dashboard/stats`  | Indicadores gerais do almoxarifado |

### Endereços (Almoxarifado)

| Método | Rota                          | Descrição                        |
|--------|-------------------------------|----------------------------------|
| GET    | `/api/storage-locations`      | Lista todos os endereços         |
| GET    | `/api/storage-locations/{id}` | Busca endereço por ID            |
| POST   | `/api/storage-locations`      | Cria novo endereço               |
| PUT    | `/api/storage-locations/{id}` | Atualiza endereço                |
| DELETE | `/api/storage-locations/{id}` | Remove endereço                  |

### Ferramentas

| Método | Rota                        | Descrição                              |
|--------|-----------------------------|----------------------------------------|
| GET    | `/api/tools`                | Lista ferramentas (filtros: search, status, storageLocationId) |
| POST   | `/api/tools`                | Cadastra nova ferramenta               |
| PUT    | `/api/tools/{id}`           | Atualiza ferramenta                    |
| DELETE | `/api/tools/{id}`           | Inativa ferramenta                     |
| POST   | `/api/tools/{id}/checkout`  | Registra retirada                      |
| POST   | `/api/tools/{id}/return`    | Registra devolução                     |
| POST   | `/api/tools/{id}/lost`      | Registra ferramenta como perdida       |

### Colaboradores

| Método | Rota                       | Descrição                        |
|--------|----------------------------|----------------------------------|
| GET    | `/api/collaborators`       | Lista todos os colaboradores     |
| GET    | `/api/collaborators/{id}`  | Busca colaborador por ID         |
| POST   | `/api/collaborators`       | Cadastra novo colaborador        |
| PUT    | `/api/collaborators/{id}`  | Atualiza colaborador             |
| DELETE | `/api/collaborators/{id}`  | Remove colaborador               |

### Relatórios

| Método | Rota                              | Descrição                              |
|--------|-----------------------------------|----------------------------------------|
| GET    | `/api/reports/inventory`          | Relatório de inventário ativo (JSON)   |
| GET    | `/api/reports/inventory/export`   | Exporta inventário (.xlsx)             |
| GET    | `/api/reports/movements`          | Relatório de movimentações por período |
| GET    | `/api/reports/movements/export`   | Exporta movimentações (.xlsx)          |

> Parâmetros de movimentação: `?startDate=2026-05-01&endDate=2026-05-17`

---

## Script SQL

Execute no banco `nevana_gear` após subir o container:

```sql
CREATE DATABASE IF NOT EXISTS nevana_gear
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE nevana_gear;

CREATE TABLE IF NOT EXISTS users (
  id                  INT          NOT NULL AUTO_INCREMENT,
  name                VARCHAR(150) NOT NULL,
  username            VARCHAR(80)  NOT NULL,
  password_hash       VARCHAR(255) NOT NULL,
  secret_question_id  TINYINT      NOT NULL,
  secret_answer_hash  VARCHAR(255) NOT NULL,
  created_at          DATETIME     NOT NULL,
  updated_at          DATETIME     NULL,
  PRIMARY KEY (id),
  UNIQUE KEY ux_users_username (username)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS storage_locations (
  id          INT          NOT NULL AUTO_INCREMENT,
  code        VARCHAR(40)  NOT NULL,
  description VARCHAR(255) NULL,
  is_active   TINYINT(1)   NOT NULL DEFAULT 1,
  created_at  DATETIME     NOT NULL,
  updated_at  DATETIME     NULL,
  PRIMARY KEY (id),
  UNIQUE KEY ux_storage_locations_code (code)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS collaborators (
  id          INT          NOT NULL AUTO_INCREMENT,
  full_name   VARCHAR(180) NOT NULL,
  role        VARCHAR(100) NOT NULL,
  department  VARCHAR(100) NOT NULL,
  status      TINYINT      NOT NULL,
  created_at  DATETIME     NOT NULL,
  updated_at  DATETIME     NULL,
  PRIMARY KEY (id),
  KEY ix_collaborators_status (status)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS tools (
  id                                INT          NOT NULL AUTO_INCREMENT,
  name                              VARCHAR(150) NOT NULL,
  brand                             VARCHAR(100) NOT NULL,
  serial_number                     VARCHAR(100) NOT NULL,
  status                            TINYINT      NOT NULL,
  storage_location_id               INT          NOT NULL,
  last_borrowed_by_collaborator_id  INT          NULL,
  created_at                        DATETIME     NOT NULL,
  updated_at                        DATETIME     NULL,
  PRIMARY KEY (id),
  UNIQUE KEY ux_tools_serial_number (serial_number),
  KEY ix_tools_status (status),
  KEY ix_tools_storage_location_id (storage_location_id),
  KEY ix_tools_last_borrowed_by_collaborator_id (last_borrowed_by_collaborator_id),
  CONSTRAINT fk_tools_storage_locations
    FOREIGN KEY (storage_location_id) REFERENCES storage_locations (id),
  CONSTRAINT fk_tools_last_borrowed_collaborator
    FOREIGN KEY (last_borrowed_by_collaborator_id) REFERENCES collaborators (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS tool_movements (
  id               INT          NOT NULL AUTO_INCREMENT,
  tool_id          INT          NOT NULL,
  collaborator_id  INT          NOT NULL,
  type             TINYINT      NOT NULL,
  occurred_at      DATETIME     NOT NULL,
  notes            VARCHAR(500) NULL,
  PRIMARY KEY (id),
  KEY ix_tool_movements_tool_id (tool_id),
  KEY ix_tool_movements_collaborator_id (collaborator_id),
  KEY ix_tool_movements_occurred_at (occurred_at),
  CONSTRAINT fk_tool_movements_tools
    FOREIGN KEY (tool_id) REFERENCES tools (id),
  CONSTRAINT fk_tool_movements_collaborators
    FOREIGN KEY (collaborator_id) REFERENCES collaborators (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
```

---

## Build para Produção

```bash
# Backend
cd backend
dotnet publish -c Release -o ./publish

# Frontend
cd frontend
npm run build
# Arquivos gerados em frontend/dist/
```

---

*Powered by Nevana*
