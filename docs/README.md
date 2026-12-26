# Deskly

Central de chamados que recebe pedidos de suporte, calcula o impacto de cada um por palavras-chave e mostra ao atendente uma lista ordenada do mais ao menos urgente.

> **Status:** em desenvolvimento. As Etapas 0 a 4 estão concluídas: núcleo de regras, infraestrutura local (MongoDB e RabbitMQ em Docker), API com cadastro e login com JWT, e **solicitar, acompanhar e cancelar chamados**, com **191 testes automatizados passando**. O worker e o front-end ainda não foram iniciados, então os chamados permanecem em *Aberto*. Veja o [roadmap](#roadmap).

## Sobre o projeto

O Deskly é um **exercício de arquitetura de software**: o fluxo, as regras e as peças são desenhados antes do código, e o código é só o meio. A analogia é uma empresa em que uma pessoa (por exemplo, um dev júnior) abre um chamado e outra, com mais experiência, o atende. Os nomes dos papéis não são fixos: o cargo de cada pessoa é um dado do cadastro.

O que o projeto pratica:

- **Arquitetura:** um núcleo de regras de negócio usado por uma API e por um worker.
- **C# e .NET** no back-end, **Angular** no front-end.
- **RabbitMQ** como fila entre a API e o worker de triagem.
- **MongoDB** como banco de dados.
- **Docker** (só para subir MongoDB e RabbitMQ localmente).
- **Git e GitHub:** uma branch e um pull request por entrega.
- **Agentes de IA:** só entram bem depois, para desenvolver a partir da documentação.

**Custo zero:** tudo roda na máquina do desenvolvedor, sem nada pago.

## Como funciona

1. Uma pessoa cadastrada com cargo definido **solicita um chamado** (assunto, descrição e prioridade). O chamado nasce **Aberto**.
2. A API grava o chamado e deixa um recado na fila (RabbitMQ).
3. O **worker** lê o recado, calcula o **impacto** (Baixo, Médio ou Alto) por palavras-chave e muda o chamado para **Triado**.
4. Os atendentes veem a lista de chamados ordenada por **impacto, prioridade e data de abertura** (mais antigos primeiro).
5. Quem tem **cargo maior** que o de quem abriu (ou o admin do app) **assume** o chamado com o primeiro clique em *Mensagem* ou *Agendar/Ligar*. O chamado passa a **Em atendimento**.
6. O responsável e quem abriu conversam por mensagem. No fim, o responsável **resolve** o chamado, escrevendo o que foi feito.

### Estados do chamado

```
Aberto ──► Triado ──► Em atendimento ──► Resolvido
  │           │
  └───────────┴──────► Cancelado
```

| De | Para | O que provoca |
| --- | --- | --- |
| Aberto | Triado | O worker calcula o impacto (RN12) |
| Aberto | Cancelado | Quem abriu cancela (RN08) |
| Triado | Em atendimento | Quem pode assumir clica em Mensagem ou Agendar/Ligar (RN16, RN17) |
| Triado | Cancelado | Quem abriu cancela (RN08) |
| Em atendimento | Resolvido | O responsável resolve, escrevendo o que foi feito (RN18, RN19) |

*Resolvido* e *Cancelado* são estados finais: na versão 1, o chamado não muda mais depois deles (RN09).

### Perfis e permissões

| Ação | Quem pode |
| --- | --- |
| Cadastrar-se | Qualquer pessoa |
| Solicitar chamado | Qualquer pessoa com cargo definido |
| Ver e cancelar os próprios chamados | Quem abriu; cancelar só antes de alguém assumir |
| Assumir | Quem tem cargo maior que o de quem abriu; o admin do app assume qualquer chamado, menos os que ele mesmo abriu |
| Resolver | Só o responsável, quem assumiu o chamado |
| Definir ou alterar cargos | Sênior, alto escalão e admin do app |

Os cargos formam uma escada, do menor ao maior: **Estagiário, Júnior, Pleno, Sênior e Alto escalão**. Enquanto ninguém define o cargo de uma pessoa, ele aparece como "Não definido", e ela só visualiza o sistema, sem executar nenhuma ação. A API confere login e permissão em **toda** ação: esconder um botão na tela não protege o sistema.

## Arquitetura

```
Angular  ──HTTP──►  API  ──Driver──►  MongoDB
                     │
                     └──►  RabbitMQ  ──►  Worker  ──Driver──►  MongoDB

API e Worker usam o mesmo núcleo de regras (Deskly.Core).
```

- O **Angular** só fala com a API (por HTTP), nunca com o banco nem com o RabbitMQ. O código do navegador pode ser visto e alterado por qualquer pessoa, então não pode ter a senha do banco nem decidir permissões.
- **Somente a API e o worker** falam com o MongoDB, pelo `MongoDB.Driver`. É na API que as regras do núcleo são aplicadas antes de qualquer dado ser gravado (RN05).
- **API** e **worker** são dois programas em C# no mesmo repositório.
- O **Deskly.Core** não referencia ninguém: as regras de negócio não sabem que existem API, banco ou fila. Por isso podem ser usadas pelos dois programas e testadas isoladamente. O que é de banco (como o mapeamento das classes para documentos) fica na API.

### Estrutura do repositório

```
deskly-plataform/
├── Deskly.sln
├── docker-compose.yml      MongoDB e RabbitMQ locais
├── src/
│   ├── Deskly.Core/        Class Library: regras de negócio
│   │   ├── Enums/          Cargo, EstadoChamado, Prioridade, Impacto
│   │   ├── Entidades/      Usuario, Chamado
│   │   └── Regras/         HierarquiaDeCargos, PermissoesDoChamado,
│   │                       ClassificadorDeImpacto, FilaDeAtendimento,
│   │                       FormatoDeEmail, PoliticaDeSenha
│   ├── Deskly.Api/         ASP.NET Core Web API (controllers)
│   │   ├── Contratos/      Requisições e respostas
│   │   ├── Controllers/    AutenticacaoController, UsuariosController,
│   │   │                   ChamadosController
│   │   ├── Persistencia/   MapeamentoDeUsuario, RepositorioDeUsuarios,
│   │   │                   MapeamentoDeChamado, RepositorioDeChamados
│   │   ├── Seguranca/      HashDeSenha, ChaveDeAssinatura, GeradorDeToken
│   │   ├── appsettings.json
│   │   └── Program.cs
│   └── Deskly.Worker/      Worker Service: triagem
├── tests/
│   └── Deskly.Core.Tests/  xUnit; pastas Enums, Entidades e Regras
└── docs/
    └── Deskly - Documento de Projeto.docx
```

`Deskly.Api`, `Deskly.Worker` e `Deskly.Core.Tests` referenciam o `Deskly.Core`.

## Tecnologias

| Camada | Escolha |
| --- | --- |
| Back-end | C# e .NET 9 |
| IDE | Visual Studio 2022 (17.14), que não suporta .NET 10; por isso o projeto usa .NET 9 |
| API | ASP.NET Core Web API com controllers (sem MVC; a tela é do Angular) |
| Documentação e testes da API | OpenAPI (`Microsoft.AspNetCore.OpenApi`) e Scalar (`Scalar.AspNetCore`, linha 2.x; a 3.x exige .NET 10) |
| Banco de dados | MongoDB 8, com o `MongoDB.Driver` oficial 3.14.2 (sem Entity Framework) |
| Senhas | Hash com BCrypt (`BCrypt.Net-Next`) |
| Autenticação | Token JWT (`Microsoft.AspNetCore.Authentication.JwtBearer` 9.x), assinado com HMAC-SHA256 |
| Mensageria | RabbitMQ 4 (imagem `management`, com painel web) |
| Testes | xUnit |
| Front-end | Angular |
| Execução local | Docker Compose só para MongoDB e RabbitMQ; API, worker e Angular rodam direto na máquina |
| Versionamento | Git e GitHub |

## Como rodar

### Pré-requisitos

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Visual Studio 2022 (17.14) ou outro editor de sua preferência
- Git
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (gratuito para uso pessoal; o Docker Compose já vem nele). No Windows ele usa WSL 2 e exige a **virtualização de hardware ligada na BIOS/UEFI** (veja [Problemas comuns](#problemas-comuns)).

Node.js e Angular CLI só serão necessários na Etapa 7.

### Clonar e compilar

```bash
git clone https://github.com/N1colasAntunes/deskly-plataform.git
cd deskly-plataform
dotnet build
```

### Rodar os testes

```bash
dotnet test
```

Resultado esperado: **191 testes aprovados**. No Visual Studio, use *Test > Test Explorer*.

### Subir a infraestrutura (MongoDB e RabbitMQ)

Com o Docker Desktop aberto (no canto inferior esquerdo deve aparecer **Engine running**), na raiz do repositório:

```bash
docker compose up -d
```

O comando é seguro de repetir: o Compose só cria o que falta. Para conferir:

```bash
docker ps
```

Devem aparecer dois containers com status `Up`: `deskly-mongodb` e `deskly-rabbitmq`.

| Serviço | Container | Imagem | Endereço local | Dados |
| --- | --- | --- | --- | --- |
| MongoDB | `deskly-mongodb` | `mongo:8` | `mongodb://localhost:27017` | volume `mongodb_data` |
| RabbitMQ | `deskly-rabbitmq` | `rabbitmq:4-management` | `localhost:5672` (conexões) e http://localhost:15672 (painel) | volume `rabbitmq_data` |

- As portas são publicadas só em `127.0.0.1`, então apenas o seu computador alcança os serviços.
- O MongoDB local está **sem usuário e senha**, e o RabbitMQ usa o login padrão `guest` / `guest`. Isso serve **apenas para desenvolvimento local**, nunca para uma publicação na internet.
- Os containers **não sobem sozinhos** depois de reiniciar o Windows: abra o Docker Desktop e rode `docker compose up -d` de novo.

Comandos úteis:

| Comando | O que faz |
| --- | --- |
| `docker compose up -d` | Sobe tudo em segundo plano |
| `docker compose stop` | Para os containers; os dados continuam nos volumes |
| `docker compose down` | Apaga os containers; os dados continuam nos volumes |
| `docker compose down -v` | Apaga containers **e dados** (volumes). Use só para começar do zero |
| `docker ps` | Lista os containers rodando |
| `docker exec -it deskly-mongodb mongosh` | Abre o terminal do MongoDB dentro do container |

### Rodar a API

Na primeira vez, confie no certificado HTTPS de desenvolvimento:

```bash
dotnet dev-certs https --trust
```

Sem Visual Studio, a API também sobe pelo terminal:

```bash
dotnet run --project src/Deskly.Api --launch-profile https
```

Com o MongoDB de pé (a API cria o índice de e-mail ao iniciar e **não sobe** se o banco estiver parado):

1. No Visual Studio, deixe `Deskly.Api` como **Startup Project** e escolha o perfil **https** na barra superior.
2. Aperte **F5** e espere aparecer `Now listening on: https://localhost:7120` na janela **Output**.
3. O navegador não abre sozinho: acesse https://localhost:7120/scalar/v1.

A API só responde enquanto está rodando. O Scalar só existe no ambiente `Development`.

| Endereço | O que é |
| --- | --- |
| https://localhost:7120/scalar/v1 | Scalar: lista os endpoints e deixa enviar requisições (**Test Request**) |
| https://localhost:7120/openapi/v1.json | Documento OpenAPI gerado pela API |

A connection string fica em `src/Deskly.Api/appsettings.json`:

```json
"MongoDb": {
  "ConnectionString": "mongodb://localhost:27017",
  "NomeDoBanco": "deskly"
}
```

### Endpoints

| Método e rota | O que faz | Respostas |
| --- | --- | --- |
| `POST /api/autenticacao/cadastro` | Cadastra um usuário (UC 1) | `201` (usuário criado, sem senha), `400` (dados inválidos), `409` (e-mail já cadastrado) |
| `POST /api/autenticacao/login` | Entra com e-mail e senha (UC 2) | `200` (token), `401` (e-mail ou senha incorretos) |
| `GET /api/usuarios/eu` | Dados de quem está logado; exige token | `200`, `401` (sem token ou token inválido) |
| `POST /api/chamados` | Solicita um chamado (UC 3); exige token | `201`, `400` (dados inválidos), `401`, `403` (sem cargo definido) |
| `GET /api/chamados/meus` | Chamados que você abriu, do mais recente ao mais antigo (UC 4) | `200`, `401` |
| `POST /api/chamados/{id}/cancelar` | Cancela um chamado seu em Aberto ou Triado (UC 5) | `200`, `401`, `403` (não foi você que abriu), `404`, `409` (estado não permite) |

Corpo da solicitação de chamado (quem abriu vem do token; a prioridade é o nome, não o número):

```json
{
  "assunto": "Computador não liga",
  "descricao": "O computador parou de ligar hoje de manhã.",
  "prioridade": "Alta"
}
```

Corpo do cadastro (só estes três campos; qualquer campo extra é ignorado, e o cargo e o admin nunca são aceitos):

```json
{
  "nome": "Nome da pessoa",
  "email": "pessoa@exemplo.com",
  "senha": "uma senha de 8 a 64 caracteres"
}
```

### Login e token

Envie `email` e `senha` ao login e use o token recebido no cabeçalho das próximas requisições:

```
Authorization: Bearer SEU_TOKEN
```

O token guarda só o `Id` do usuário e a expiração (60 minutos por padrão, configurável em `Jwt:ExpiracaoEmMinutos`). O cargo e o admin são lidos do banco.

**Não é preciso configurar chave para rodar localmente.** Em `Development`, sem `Jwt:ChaveSecreta`, a API gera uma chave ao subir; ao reiniciar, é preciso fazer login de novo. Para manter uma chave fixa, use os *user secrets* (no Visual Studio, *Manage User Secrets*). Fora de `Development`, a API não sobe sem a chave, que precisa ter pelo menos 32 bytes. **Nunca grave a chave no repositório.**

### Criar o primeiro admin

O cadastro nunca cria admin. Cadastre-se pela API e marque o usuário direto no banco (Git Bash, e-mail em minúsculas):

```bash
docker exec deskly-mongodb mongosh --quiet --eval "db.getSiblingDB('deskly').usuarios.updateOne({ Email: 'pessoa@exemplo.com' }, { \$set: { EhAdmin: true } })"
```

### Dar um cargo para testar

Ainda não há endpoint para definir cargos (UC 12). Em ambiente local, marque direto no banco, com o nome do enum (por exemplo, `Junior`):

```bash
docker exec deskly-mongodb mongosh --quiet --eval "db.getSiblingDB('deskly').usuarios.updateOne({ Email: 'pessoa@exemplo.com' }, { \$set: { Cargo: 'Junior' } })"
```

## Como o MongoDB organiza os dados

O MongoDB é um banco de **documentos**, com três níveis:

- **Banco de dados (database):** o conjunto de tudo do projeto. O do Deskly se chama `deskly`.
- **Coleção (collection):** um grupo de documentos do mesmo tipo, parecido com uma tabela. Existem `usuarios` e `chamados`.
- **Documento (document):** um registro, escrito como um JSON, com campos e valores.

Não há tabelas ligadas por chaves: o documento carrega os dados dentro dele. Isso combina com a RN04, em que o chamado guarda uma **cópia** do nome e do cargo de quem abriu. O campo `_id` de cada documento é o `Guid` das entidades. Banco e coleção não precisam ser criados antes: o MongoDB os cria na primeira gravação.

Um usuário gravado fica assim (campos com o mesmo nome das propriedades do C#; o cargo é gravado como texto):

```
{ _id: UUID(...), Nome: 'Ana Teste', Email: 'ana.teste@gmail.com',
  SenhaHash: '$2a$12$...', Cargo: null, EhAdmin: false }
```

O e-mail tem um **índice único** (`email_unico`): o próprio banco recusa dois usuários com o mesmo e-mail, mesmo que dois cadastros cheguem ao mesmo tempo. Para ver o que está gravado:

```bash
docker exec deskly-mongodb mongosh --quiet --eval "db.getSiblingDB('deskly').usuarios.find().toArray()"
```

## Casos de uso da versão 1

| # | Caso de uso | Quem |
| --- | --- | --- |
| 1 | Cadastrar-se | Qualquer pessoa |
| 2 | Entrar | Cadastrado |
| 3 | Solicitar chamado | Cadastrado com cargo definido |
| 4 | Acompanhar meus chamados | Quem abriu |
| 5 | Cancelar chamado | Quem abriu |
| 6 | Triar chamado | Worker |
| 7 | Atender chamados | Cadastrado |
| 8 | Assumir chamado | Cargo maior que o de quem abriu, ou admin |
| 9 | Conversar por Mensagem | Responsável e quem abriu |
| 10 | Agendar/Ligar | Responsável |
| 11 | Resolver chamado | Responsável |
| 12 | Definir cargo | Sênior, alto escalão, admin |
| 13 | Registrar log | Sistema |

## Regras de negócio em destaque

A versão 1 tem 20 regras (RN01 a RN20), detalhadas no documento de projeto. Algumas das que já estão implementadas e testadas no núcleo:

- **Triagem por palavras-chave (RN10, RN11):** o texto de assunto e descrição é comparado com listas de palavras por nível, ignorando maiúsculas e acentos e casando só palavra inteira. Se houver palavras de mais de um nível, **vale o mais alto**. Sem nenhuma palavra, o impacto é **Médio**.
- **Ordem da lista (RN15):** impacto (decrescente), depois prioridade (decrescente), depois data de abertura (crescente, mais antigos primeiro).
- **Assumir (RN17):** quem tem cargo maior que o de quem abriu, ou o admin do app. **Ninguém assume o próprio chamado**, nem o admin.
- **Cancelar (RN08):** só quem abriu, e só em Aberto ou Triado.
- **Resolver (RN18, RN19):** só o responsável, com o chamado Em atendimento, e exige o texto "o que foi feito".
- **Impacto e prioridade (RN13):** o usuário define a prioridade e o worker define o impacto; nenhum altera o campo do outro.

### Regras do cadastro (Etapa 3)

Decisões do projeto para o cadastro de usuário, aplicadas na API:

- **Campos aceitos:** só nome, e-mail e senha. O cargo e o admin **não** são aceitos: todo usuário novo nasce com cargo "Não definido" (`Cargo? = null`) e sem ser admin. O admin só nasce direto no banco, e o cargo só muda por `Usuario.DefinirCargo`.
- **E-mail:** guardado em minúsculas e sem espaços nas pontas. Só o **formato** é conferido (`nome@dominio.sufixo`, por `FormatoDeEmail`): não há lista de provedores permitidos, então e-mails de empresa funcionam. O formato não prova que o endereço existe.
- **E-mail único:** garantido pelo índice do banco; repetido devolve `409`.
- **Senha:** de 8 a 64 caracteres, sem exigência de maiúscula, número ou símbolo (`PoliticaDeSenha`), guardada exatamente como digitada. Há também um limite de 72 bytes em UTF-8, por causa do BCrypt (acentos e emojis ocupam mais de 1 byte). A senha pura nunca chega ao núcleo: a API gera o hash (BCrypt) e o `Usuario` só recebe o hash.
- **Resposta:** nunca inclui o hash da senha.
- **Fora da versão 1:** data de cadastro; confirmação do e-mail por mensagem; "confirmar senha" (é da tela, e não da API).

## Roadmap

A estratégia é construir o back-end primeiro, testando por Scalar ou arquivos `.http`, e deixar o Angular para depois. Assim, a cada etapa há só uma tecnologia nova.

- [x] **Etapa 0:** ambiente e repositório
- [x] **Etapa 1:** núcleo de regras (só C#, sem banco, sem API, sem fila), com 149 testes
- [x] **Etapa 2:** MongoDB e RabbitMQ em Docker Compose; primeiro contato com o `MongoDB.Driver` (gravar e ler um documento)
- [x] **Etapa 3:** API com cadastro e login
  - [x] Scalar, conexão com o MongoDB, mapeamento do `Usuario`, repositório com índice único de e-mail
  - [x] Hash de senha (BCrypt), `FormatoDeEmail` e `PoliticaDeSenha` (191 testes no total)
  - [x] `POST /api/autenticacao/cadastro` escrito
  - [x] Cadastro testado de ponta a ponta no Scalar
  - [x] Login com token JWT e `GET /api/usuarios/eu` protegido
  - [x] Primeiro admin direto no banco; `Usuario.CriarAdmin` visível só aos testes
- [x] **Etapa 4:** solicitar chamado, meus chamados e cancelar
- [ ] **Etapa 5:** RabbitMQ e worker de triagem
- [ ] **Etapa 6:** atender, assumir e resolver, com log
- [ ] **Etapa 7:** Angular
- [ ] **Etapa 8:** chat em tempo real (SignalR)

### Versão 2 (planejada)

- Tela de gerenciar usuários, com a Equipe
- Gerenciar chamados, para admin e sênior
- Idempotência e concorrência

Ideias em avaliação: estados *Aguardando resposta*, *Reaberto* e *Fechado*, e a opção de *devolver chamado*.

## Convenções

### Código

- Nomes semânticos, em português, em PascalCase e sem acento (por exemplo, `EmAtendimento`). A tela traduz para o texto bonito.
- Uma classe por arquivo, com uma responsabilidade clara. O nome da classe descreve uma coisa do domínio ou uma regra, e não o nome de um método.
- O namespace espelha a pasta (por exemplo, `Deskly.Core.Enums`).
- Entidades com `private set` e construtor que valida. O `Usuario` tem também um construtor **privado e vazio**, usado só pelo driver do MongoDB para reconstruir o objeto lido do banco (nenhum código de fora o alcança).
- Erros do núcleo: regra violada gera `InvalidOperationException`; argumento inválido gera `ArgumentException` ou uma derivada.
- Datas sempre em UTC (o MongoDB também guarda datas em UTC).
- Tudo que é de banco (mapeamento, repositórios) fica na `Deskly.Api`, nunca no `Deskly.Core`.
- Métodos que esperam o banco terminam em `Async`.

### Testes

- A estrutura de pastas espelha a do núcleo.
- A classe de teste leva o nome do caso de uso ou da regra (`SolicitarChamadoTests`, `HierarquiaDeCargosTests`, `FormatoDeEmailTests`), e o nome de cada método descreve o comportamento esperado.
- Cada regra tem pelo menos um teste que passa e um que falha pelo motivo certo.
- Todo teste que recusa uma ação também confere que nada mudou.
- Quando a mesma regra tem vários casos, usa-se `[Theory]` com `[InlineData]`.
- Dados de exemplo (nomes e e-mails) existem só dentro dos testes.

### Git

- Uma branch por etapa ou entrega, com nome em inglês e prefixo `feat/` (por exemplo, `feat/ticket-lifecycle`, `feat/docker-infra`, `feat/auth`).
- Um pull request ao final de cada etapa.

## Problemas comuns

**Docker Desktop mostra "Virtualization is disabled in firmware".** A virtualização de hardware está desligada na BIOS/UEFI. Reinicie o computador, entre na BIOS (a tecla varia: F2, Del, F10 ou F12) e ative **Intel Virtualization Technology** (Intel VT-x) ou **SVM Mode** (AMD-V). Em BIOS no estilo AMI Aptio, a opção fica em **Advanced > CPU Configuration**. Salve com F10. Depois, no Gerenciador de Tarefas, aba **Desempenho > CPU**, o campo **Virtualização** deve mostrar **Habilitado**. Em computador gerenciado por uma empresa, fale antes com o TI.

**`Server selection timeout` ao conectar no MongoDB (demora cerca de 30 segundos).** O programa não achou o banco. Confira com `docker ps` se o `deskly-mongodb` está rodando; se não estiver, abra o Docker Desktop e rode `docker compose up -d`. A API não sobe com o banco parado, porque cria o índice de e-mail ao iniciar.

**O painel do RabbitMQ não abre logo depois do `up`.** O RabbitMQ leva alguns segundos para terminar de iniciar. Espere uns 20 segundos e recarregue http://localhost:15672.

**Os nomes dos recursos do Docker começam com o nome da pasta** (por exemplo, `deskly-plataform_mongodb_data`). É normal: o Compose usa o nome da pasta do projeto como prefixo.

**`Package Scalar.AspNetCore 3.x is not compatible with net9.0`.** A linha 3.x do Scalar exige .NET 10 ou 11. No NuGet, escolha na lista **Version** uma versão `2.x`.

**No Scalar, `Failed to fetch` / `net::ERR_CONNECTION_REFUSED`.** A API não está rodando (a aba do Scalar continua aberta depois de parar a API). Suba a API pelo Visual Studio (F5, perfil **https**), espere `Now listening on`, recarregue a aba e envie de novo.

**O `Deskly.Api` não enxerga as classes do `Deskly.Core`.** Falta a referência de projeto: no Solution Explorer, botão direito em **Dependencies > Add Project Reference...** e marque o `Deskly.Core`. (*Build Dependencies > Project Dependencies* é outra coisa: só define a ordem de compilação.)

## Documentação

- [`docs/Deskly - Documento de Projeto.docx`](docs/): visão geral, regras de negócio, casos de uso, telas, arquitetura e decisões.

## Agentes de IA

Os agentes não entram agora. Tudo é criado e documentado à mão, e só muito depois os agentes desenvolverão a partir desta documentação.

## Licença

Veja o arquivo [LICENSE](LICENSE).
