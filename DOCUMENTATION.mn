# 📘 FULLSTACK WEBAPP BANK — DOCUMENTAÇÃO DE ROTAS

Aplicação bancária desenvolvida com ASP.NET Core MVC, Entity Framework Core e SQL Server, permitindo cadastro, autenticação de usuários e transferências entre contas.

---

## 🔐 AUTH — AUTENTICAÇÃO

---

### 📍 GET `/Auth/Login`

Exibe a página de autenticação do usuário.

#### 📤 Response (200 OK)

Retorna a View de Login.

#### 🔄 Comportamento adicional

Caso o usuário já esteja autenticado, será redirecionado para:

`/Transactions/Index`

---

### 📍 POST `/Auth/Login`

Autentica um usuário utilizando documento ou e-mail e senha.

#### 📥 Request

Formulário HTTP (`application/x-www-form-urlencoded`):

```text
Username=12345678900
Password=123456
```

#### 📋 Validações

- O usuário deve existir no banco de dados.
- O campo Username aceita documento ou e-mail.
- A senha informada deve corresponder ao hash armazenado.
- A validação da senha utiliza BCrypt.

#### 📤 Response (302 Found)

Em caso de sucesso:

Redirecionamento para:

`/Transactions/Index`

Também é criado um cookie de autenticação contendo as claims do usuário:

- NameIdentifier
- Name
- Document
- Email

#### ❌ Erros

**200 OK — Credenciais inválidas**

Retorna novamente a View de Login com a mensagem:

```text
Invalid Credentials
```

O mesmo erro é apresentado quando o usuário não existe ou quando a senha está incorreta.

---

### 📍 GET `/Auth/Register`

Exibe a página de cadastro de novos usuários.

#### 📤 Response (200 OK)

Retorna a View de Register.

---

### 📍 POST `/Auth/Register`

Cadastra um novo usuário e cria automaticamente sua conta bancária.

#### 📥 Request

Formulário HTTP (`application/x-www-form-urlencoded`):

```text
Name=João Silva
Document=12345678900
Email=joao@email.com
Password=123456
ConfirmPassword=123456
TransactionPin=123456
```

#### 📋 Validações

- Name: obrigatório, máximo de 150 caracteres.
- Document: obrigatório, máximo de 14 caracteres.
- Email: obrigatório, máximo de 255 caracteres.
- Password: obrigatório.
- ConfirmPassword: obrigatório.
- TransactionPin: obrigatório, máximo de 6 caracteres.
- Documento e e-mail não podem pertencer a outro usuário.
- Password e ConfirmPassword devem ser iguais.

#### ⚙️ Processamento

Após a validação:

1. A senha é criptografada utilizando BCrypt.
2. O PIN de transação é criptografado utilizando BCrypt.
3. O usuário é criado com IsActive = true.
4. A data de criação é registrada em UTC.
5. Uma conta bancária é criada automaticamente com saldo inicial igual a zero.
6. O usuário é autenticado automaticamente.

#### 📤 Response (302 Found)

Redirecionamento para:

`/Transactions/Index`

#### ❌ Erros

**200 OK — Usuário já existente**

```text
Existing User
```

**200 OK — Senhas diferentes**

```text
Passwords Must Be Equal
```

**200 OK — Dados inválidos**

Retorna novamente a View de Register com os erros de validação do ModelState.

---

### 📍 GET `/Auth/Logout`

Encerra a sessão autenticada do usuário.

#### ⚙️ Processamento

- Remove o cookie de autenticação.
- Finaliza a sessão atual.

#### 📤 Response (302 Found)

Redirecionamento para:

`/Auth/Login`

---

## 👤 ACCOUNT — CONTA BANCÁRIA

A conta bancária é criada automaticamente durante o cadastro do usuário.

Não existe, nos controllers analisados, um endpoint específico para consultar ou modificar diretamente os dados da conta.

#### 📋 Estrutura da conta

```json
{
  "id": 1,
  "user": 1,
  "balance": 0.00
}
```

#### 📌 Propriedades

| Campo | Descrição |
|---|---|
| id | Identificador da conta |
| user | Identificador do usuário proprietário |
| balance | Saldo disponível |

#### ⚙️ Regras

- Cada cadastro cria uma nova conta.
- O saldo inicial é 0.
- O saldo é atualizado durante as transferências.
- O saldo utiliza o tipo decimal(8,2) no SQL Server.

---

## 💸 TRANSACTIONS — TRANSFERÊNCIAS

---

### 📍 GET `/Transactions/Index`

Exibe o histórico de transações do usuário autenticado.

#### 🔐 Autenticação

Requer cookie de autenticação válido.

#### ⚙️ Processamento

O sistema consulta todas as transações nas quais o usuário participa, seja como remetente ou destinatário.

As transações são ordenadas pela data de criação, da mais recente para a mais antiga.

Cada registro é convertido para PublicTransactionDTO.

#### 📤 Response (200 OK)

Retorna a View com uma lista de transações.

Exemplo conceitual dos dados utilizados pela View:

```json
[
  {
    "id": 1,
    "nature": "Debit",
    "amount": 200.00,
    "description": "Transferência",
    "createdAt": "2026-05-06T12:00:00"
  },
  {
    "id": 2,
    "nature": "Credit",
    "amount": 150.00,
    "description": "Pagamento",
    "createdAt": "2026-05-07T14:30:00"
  }
]
```

#### 📌 Natureza da transação

- Debit: transferência enviada pelo usuário.
- Credit: transferência recebida pelo usuário.

**Observação:** O JSON acima representa os dados do DTO, não uma resposta JSON efetivamente retornada pelo controller. O endpoint retorna uma View HTML.

---

### 📍 GET `/Transactions/Create`

Exibe a página de criação de uma nova transferência.

#### 🔐 Autenticação

Requer cookie de autenticação válido.

#### 📤 Response (200 OK)

Retorna a View de criação de transferência.

---

### 📍 POST `/Transactions/Create`

Realiza uma transferência bancária entre duas contas.

#### 🔐 Autenticação

Requer cookie de autenticação válido.

#### 📥 Request

Formulário HTTP (`application/x-www-form-urlencoded`):

```text
ToAccount=98765432100
Amount=200.00
Description=Pagamento
```

#### 📋 Parâmetros

| Campo | Tipo | Descrição |
|---|---|---|
| ToAccount | string | Documento ou e-mail do destinatário |
| Amount | decimal | Valor da transferência |
| Description | string | Descrição da operação |

#### ⚙️ Processamento

1. Identifica o usuário autenticado através das Claims.
2. Localiza a conta de origem.
3. Verifica se existe saldo suficiente.
4. Impede transferências para o próprio usuário.
5. Localiza a conta de destino através do documento ou e-mail.
6. Cria um novo registro de Transaction.
7. Debita o valor da conta de origem.
8. Credita o valor na conta de destino.
9. Persiste as alterações no banco de dados.

#### 📤 Response (302 Found)

Em caso de sucesso, redireciona para:

`/Transactions/Details/{id}`

O identificador corresponde à transação criada.

#### ❌ Erros

**200 OK — Saldo insuficiente**

```text
Insufficient Balance
```

**200 OK — Chave de destino inválida**

```text
Invalid Key
```

Essa mensagem também é apresentada quando o usuário tenta transferir para sua própria conta.

**200 OK — Dados inválidos**

O DTO define os seguintes atributos:

- ToAccount: obrigatório, máximo de 255 caracteres.
- Amount: obrigatório, intervalo de 0.01 até 99.999.999.

A View apresenta os erros de ModelState quando existentes.

---

### 📍 GET `/Transactions/Details/{id}`

Consulta os detalhes de uma transação específica.

#### 🔐 Autenticação

Requer cookie de autenticação válido.

#### 📥 Request

```text
/Transactions/Details/1
```

#### ⚙️ Processamento

O sistema procura a transação pelo identificador informado.

Também verifica se o usuário autenticado participa da operação como remetente ou destinatário.

#### 📤 Response (200 OK)

Retorna a View com os dados da transação.

Exemplo conceitual do DTO:

```json
{
  "id": 1,
  "nature": "Debit",
  "amount": 200.00,
  "formatedAmount": "$200.00",
  "description": "Pagamento",
  "createdAt": "2026-05-06T12:00:00"
}
```

#### ❌ Erros

**404 Not Found**

Retornado quando:

- A transação não existe.
- O usuário não participa da transação consultada.

---

## 🔑 AUTENTICAÇÃO GLOBAL

A aplicação utiliza autenticação baseada em cookies, através de:

```csharp
CookieAuthenticationDefaults.AuthenticationScheme
```

#### ⚙️ Configurações

| Propriedade | Configuração |
|---|---|
| Authentication | Cookie |
| LoginPath | /Auth/Login |
| AccessDeniedPath | /Auth/Login |
| Expiração | 30 minutos |

#### 📌 Proteção das rotas

O controller Transactions possui:

```csharp
[Authorize]
```

Portanto, todas as suas actions exigem autenticação.

A autenticação é realizada automaticamente pelo middleware ASP.NET Core.

---

## 🗄️ DATABASE — ESTRUTURA DO BANCO

Banco de dados: `dbBank`

SGBD: Microsoft SQL Server

ORM: Entity Framework Core

### 👤 Tabela `user`

| Campo | Tipo | Descrição |
|---|---|---|
| id | int | Identificador |
| name | varchar(150) | Nome |
| document | varchar(14) | Documento único |
| email | varchar(255) | E-mail único |
| passwordHash | varchar(60) | Hash da senha |
| transactionPinHash | varchar(60) | Hash do PIN |
| isActive | bit | Estado do usuário |
| createdAt | datetime | Data de criação |

### 🏦 Tabela `account`

| Campo | Tipo | Descrição |
|---|---|---|
| id | int | Identificador |
| user | int | FK para user |
| balance | decimal(8,2) | Saldo |

### 💸 Tabela `transaction`

| Campo | Tipo | Descrição |
|---|---|---|
| id | int | Identificador |
| fromAccount | int | Conta de origem |
| toAccount | int | Conta de destino |
| description | text | Descrição |
| amount | decimal(8,2) | Valor |
| createdAt | datetime | Data da operação |

---

## 🔒 SEGURANÇA

- Autenticação baseada em cookies.
- Proteção de rotas através de `[Authorize]`.
- Senhas armazenadas utilizando hash BCrypt.
- PIN de transação armazenado utilizando hash BCrypt.
- Claims utilizadas para identificar o usuário autenticado.
- Documento e e-mail possuem restrições de unicidade no banco.
- Formulários de cadastro, login e transferência utilizam `ValidateAntiForgeryToken`.

---

## 📌 NOTAS IMPORTANTES

- A aplicação utiliza ASP.NET Core MVC, não uma API REST baseada em JSON.
- As operações são realizadas por formulários HTTP e retornam Views ou redirecionamentos.
- O Entity Framework Core realiza a comunicação com o SQL Server.
- O cadastro cria automaticamente uma conta bancária.
- O saldo inicial é zero.
- As transferências atualizam simultaneamente as contas de origem e destino antes de salvar as alterações.
- O histórico apresenta operações de débito e crédito.
- O usuário só pode consultar transações das quais participa.
- A autenticação possui validade configurada de 30 minutos.
- O PIN de transação é armazenado com BCrypt, mas ainda não é validado durante as transferências.
- Não existem endpoints de depósito, saque, edição de usuário ou exclusão de transações nos controllers analisados.

---

**Tecnologias:** C# | ASP.NET Core MVC | Entity Framework Core | SQL Server | BCrypt | Razor Views
