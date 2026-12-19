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

**Observação:** A validação atual do PIN não garante, por si só, que ele contenha exatamente seis dígitos numéricos. Recomenda-se adicionar uma expressão regular para essa validação no servidor.

#### ⚙️ Processamento

Após a validação:

1. A senha é armazenada utilizando hash BCrypt.
2. O PIN de transação é armazenado utilizando hash BCrypt.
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

O sistema consulta as transações nas quais o usuário participa, seja como remetente ou destinatário.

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

Além da autenticação, a operação exige a validação do PIN de transação do usuário.

#### 📥 Request

Formulário HTTP (`application/x-www-form-urlencoded`):

```text
ToAccount=98765432100
Amount=200.00
Description=Pagamento
Pin=123456
```

#### 📋 Parâmetros

| Campo | Tipo | Descrição |
|---|---|---|
| ToAccount | string | Documento ou e-mail do destinatário |
| Amount | decimal | Valor da transferência |
| Description | string | Descrição da operação |
| Pin | int (implementação atual) | PIN de autorização da transferência |

#### ⚙️ Processamento

1. Identifica o usuário autenticado através das Claims.
2. Localiza a conta de origem e carrega os dados do usuário proprietário.
3. Verifica se existe saldo suficiente para realizar a transferência.
4. Impede transferências para o próprio usuário, utilizando documento ou e-mail.
5. Compara o PIN informado com o hash armazenado em `User.TransactionPinHash`.
6. Caso o PIN esteja incorreto, adiciona o erro `Wrong Pin` ao ModelState e retorna à View.
7. Localiza a conta de destino através do documento ou e-mail.
8. Cria um novo registro de Transaction.
9. Debita o valor da conta de origem.
10. Credita o valor na conta de destino.
11. Persiste as alterações no banco de dados.

#### 🔐 Autorização da transferência com PIN

O PIN de transação funciona como uma segunda camada de autorização para operações financeiras.

A autenticação por cookie identifica o usuário que está acessando a aplicação. Já o PIN é solicitado novamente no momento da transferência para confirmar que o usuário está autorizando aquela operação.

**Armazenamento do PIN**

Durante o cadastro, o PIN informado pelo usuário é processado pelo BCrypt e armazenado no campo:

`User.TransactionPinHash`

Dessa forma, o banco de dados não precisa armazenar o PIN original em texto puro.

O hash gerado pelo BCrypt não é descriptografado posteriormente. A verificação acontece por meio da comparação entre o PIN informado e o hash armazenado.

**Verificação durante a transferência**

A aplicação utiliza o método `HashMatch` da interface `IHashService`, que encapsula a verificação do BCrypt.

Implementação do serviço:

```csharp
public bool HashMatch(string raw, string hash)
{
    return BCrypt.Net.BCrypt.Verify(raw, hash);
}
```

Utilização no controller:

```csharp
if (!_hashService.HashMatch(
    model.Pin.ToString(),
    userAccount.UserNavigation.TransactionPinHash))
{
    ModelState.AddModelError("", "Wrong Pin");
    return View(model);
}
```

O método `BCrypt.Verify` recebe:

- `raw`: PIN informado pelo usuário.
- `hash`: hash do PIN armazenado no banco.

Se os valores corresponderem, a execução continua. Caso contrário, a aplicação retorna à View com a mensagem de erro.

**Ordem de autorização**

A verificação do PIN acontece antes da localização da conta destinatária e da criação do registro de transação.

Consequentemente, uma tentativa com PIN incorreto não deve chegar às operações de débito e crédito.

**Fluxo simplificado:**

```text
Usuário autenticado
        |
        v
Solicita transferência
        |
        v
Verifica saldo disponível
        |
        v
Valida chave do destinatário
        |
        v
Verifica PIN com BCrypt
        |
        +------ PIN incorreto ------> Retorna erro
        |
        v
Localiza conta destinatária
        |
        v
Cria registro da transação
        |
        v
Debita conta de origem
        |
        v
Credita conta de destino
        |
        v
Salva alterações no banco
        |
        v
Redireciona para os detalhes
```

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

**200 OK — PIN incorreto**

```text
Wrong Pin
```

Ocorre quando o PIN informado não corresponde ao hash BCrypt armazenado para o usuário autenticado.

A aplicação retorna à View de transferência sem prosseguir com a operação financeira.

**200 OK — Dados inválidos**

O DTO define os seguintes atributos:

- ToAccount: obrigatório, máximo de 255 caracteres.
- Amount: obrigatório, intervalo de 0.01 até 99.999.999.
- Pin: obrigatório e definido atualmente como `int`.

**Observação:** O controller deve executar explicitamente `ModelState.IsValid` no início do POST para garantir que todos os atributos de validação do DTO sejam verificados antes do processamento.

#### ⚠️ Limitações e melhorias identificadas

A implementação atual da autorização por PIN funciona como uma segunda verificação de segurança, mas existem melhorias recomendadas:

- Alterar o tipo de PIN de `int` para `string`, preservando zeros à esquerda.
- Validar exatamente seis dígitos numéricos no servidor.
- Utilizar um campo `input type="password"` na View, evitando a exibição do PIN.
- Implementar limite de tentativas consecutivas de PIN.
- Considerar bloqueio temporário após sucessivas tentativas incorretas.
- Implementar transação explícita no banco para garantir atomicidade entre débito, crédito e registro da transferência.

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

**Diferença entre autenticação e autorização por PIN:**

| Mecanismo | Responsabilidade |
|---|---|
| Cookie de autenticação | Identificar o usuário e controlar o acesso às rotas protegidas |
| PIN de transação | Confirmar a autorização do usuário para realizar uma transferência |

Os dois mecanismos possuem funções diferentes e complementares.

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
| transactionPinHash | varchar(60) | Hash do PIN de transação |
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
- Verificação do PIN por meio de `BCrypt.Verify`, encapsulado em `IHashService.HashMatch`.
- Claims utilizadas para identificar o usuário autenticado.
- Documento e e-mail possuem restrições de unicidade no banco.
- Formulários de cadastro, login e transferência utilizam `ValidateAntiForgeryToken`.
- A transferência exige a validação do PIN antes da criação do registro financeiro.

### 📌 Considerações adicionais de segurança

- O PIN não deve ser armazenado em texto puro.
- A aplicação não precisa recuperar o PIN original, apenas verificar sua correspondência com o hash.
- Recomenda-se validar o formato do PIN no servidor, independentemente das restrições visuais do formulário.
- Recomenda-se limitar tentativas consecutivas de autorização para dificultar ataques de força bruta.
- Operações financeiras devem ser executadas com controle transacional para evitar inconsistências entre saldos e registros.

---

## 📌 NOTAS IMPORTANTES

- A aplicação utiliza ASP.NET Core MVC, não uma API REST baseada em JSON.
- As operações são realizadas por formulários HTTP e retornam Views ou redirecionamentos.
- O Entity Framework Core realiza a comunicação com o SQL Server.
- O cadastro cria automaticamente uma conta bancária.
- O saldo inicial é zero.
- As transferências atualizam as contas de origem e destino antes de salvar as alterações.
- O histórico apresenta operações de débito e crédito.
- O usuário só pode consultar transações das quais participa.
- A autenticação possui validade configurada de 30 minutos.
- O PIN de transação é armazenado com BCrypt e verificado durante o POST de transferência.
- A verificação do PIN utiliza o hash associado ao usuário autenticado.
- O erro apresentado quando o PIN está incorreto é `Wrong Pin`.
- O DTO ainda utiliza `int` para representar o PIN, o que pode comprometer a preservação de zeros à esquerda.
- A implementação ainda não possui limitação de tentativas de PIN.
- Recomenda-se implementar transações explícitas no banco para garantir a atomicidade das transferências.
- Não existem endpoints de depósito, saque, edição de usuário ou exclusão de transações nos controllers analisados.

---

**Tecnologias:** C# | ASP.NET Core MVC | Entity Framework Core | SQL Server | BCrypt | Razor Views
