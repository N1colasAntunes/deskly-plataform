# Deskly

Central de chamados que recebe pedidos de suporte, calcula o impacto de cada um por palavras-chave e mostra ao atendente uma lista ordenada do mais ao menos urgente.

> **Status:** em desenvolvimento. A Etapa 1 (núcleo de regras de negócio) está concluída, com **149 testes automatizados passando**. Banco, API, fila, worker e front-end ainda não foram iniciados. Veja o [roadmap](#roadmap).

## Sobre o projeto

O Deskly é um **exercício de arquitetura de software**: o fluxo, as regras e as peças são desenhados antes do código, e o código é só o meio. A analogia é uma empresa em que uma pessoa (por exemplo, um dev júnior) abre um chamado e outra, com mais experiência, o atende. Os nomes dos papéis não são fixos: o cargo de cada pessoa é um dado do cadastro.

O que o projeto pratica:

- **Arquitetura:** um núcleo de regras de negócio usado por uma API e por um worker.
- **C# e .NET** no back-end, **Angular** no front-end.
- **RabbitMQ** como fila entre a API e o worker de triagem.
- **MongoDB** como banco de dados.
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
Angular  ──►  API  ──►  MongoDB
               │
               └──►  RabbitMQ  ──►  Worker  ──►  MongoDB

API e Worker usam o mesmo núcleo de regras (Deskly.Core).
```

- O **Angular** só fala com a API, nunca com o banco nem com o RabbitMQ.
- **API** e **worker** são dois programas em C# no mesmo repositório.
- O **Deskly.Core** não referencia ninguém: as regras de negócio não sabem que existem API, banco ou fila. Por isso podem ser usadas pelos dois programas e testadas isoladamente.

### Estrutura do repositório

```
deskly/
├── Deskly.sln
├── src/
│   ├── Deskly.Core/        Class Library: regras de negócio
│   │   ├── Enums/          Cargo, EstadoChamado, Prioridade, Impacto
│   │   ├── Entidades/      Usuario, Chamado
│   │   └── Regras/         HierarquiaDeCargos, PermissoesDoChamado,
│   │                       ClassificadorDeImpacto, FilaDeAtendimento
│   ├── Deskly.Api/         ASP.NET Core Web API (controllers)
│   └── Deskly.Worker/      Worker Service: triagem
├── tests/
│   └── Deskly.Core.Tests/  xUnit; pastas Enums, Entidades e Regras
└── docs/
    ├── roteiro.md
    └── Deskly - Documento de Projeto.docx
```

`Deskly.Api`, `Deskly.Worker` e `Deskly.Core.Tests` referenciam o `Deskly.Core`.

## Tecnologias

| Camada | Escolha |
| --- | --- |
| Back-end | C# e .NET 9 |
| IDE | Visual Studio 2022 (17.14), que não suporta .NET 10; por isso o projeto usa .NET 9 |
| API | ASP.NET Core Web API com controllers (sem MVC; a tela é do Angular) |
| Banco de dados | MongoDB, com o `MongoDB.Driver` oficial (sem Entity Framework) |
| Mensageria | RabbitMQ |
| Testes | xUnit |
| Front-end | Angular |
| Execução local | Docker só para o `docker-compose.yml` que sobe MongoDB e RabbitMQ; API, worker e Angular rodam direto na máquina |
| Versionamento | Git e GitHub |

## Como rodar

### Pré-requisitos

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Visual Studio 2022 (17.14) ou outro editor de sua preferência
- Git

Docker, Node.js e Angular CLI só serão necessários nas etapas seguintes.

### Clonar e compilar

```bash
git clone https://github.com/<seu-usuario>/deskly.git
cd deskly
dotnet build
```

### Rodar os testes

Por enquanto, o que há para executar é o núcleo de regras:

```bash
dotnet test
```

Resultado esperado: **149 testes aprovados**. No Visual Studio, use *Test > Test Explorer*.

> A API e o worker ainda não têm funcionalidades reais. As instruções para subir o MongoDB e o RabbitMQ com Docker Compose entram na Etapa 2.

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

## Roadmap

A estratégia é construir o back-end primeiro, testando por Swagger/Scalar ou arquivos `.http`, e deixar o Angular para depois. Assim, a cada etapa há só uma tecnologia nova.

- [x] **Etapa 0:** ambiente e repositório
- [x] **Etapa 1:** núcleo de regras (só C#, sem banco, sem API, sem fila), com 149 testes
- [ ] **Etapa 2:** MongoDB e Docker (`docker-compose.yml` com MongoDB e RabbitMQ; primeiro contato com o `MongoDB.Driver`)
- [ ] **Etapa 3:** API com cadastro e login (hash de senha, JWT, Scalar ou Swagger)
- [ ] **Etapa 4:** solicitar chamado e meus chamados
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
- Entidades com `private set` e construtor que valida.
- Erros do núcleo: regra violada gera `InvalidOperationException`; argumento inválido gera `ArgumentException` ou uma derivada.

### Testes

- A estrutura de pastas espelha a do núcleo.
- A classe de teste leva o nome do caso de uso ou da regra (`SolicitarChamadoTests`, `HierarquiaDeCargosTests`), e o nome de cada método descreve o comportamento esperado.
- Cada regra tem pelo menos um teste que passa e um que falha pelo motivo certo.
- Todo teste que recusa uma ação também confere que nada mudou.
- Dados de exemplo (nomes e e-mails) existem só dentro dos testes.

### Git

- Uma branch por etapa ou entrega, com nome em inglês e prefixo `feat/` (por exemplo, `feat/ticket-lifecycle`).
- Um commit por passo e um pull request ao final.

## Documentação

- [`docs/Deskly - Documento de Projeto.docx`](docs/): visão geral, regras de negócio, casos de uso, telas, arquitetura e decisões.
- [`docs/roteiro.md`](docs/roteiro.md): roteiro de construção, etapa por etapa.

## Agentes de IA

Os agentes não entram agora. Tudo é criado e documentado à mão, e só muito depois os agentes desenvolverão a partir desta documentação.

## Licença

Veja o arquivo [LICENSE](LICENSE).