# Deskly: roteiro de construção

Atualizado em 25/12/2026. Arquivo de apoio para atualizar o contexto do projeto no Claude; não vai para o repositório.

## Onde paramos (ler primeiro)

- **Etapas 0 a 4 de 8 concluídas.** Git da Etapa 4 feito pelo autor.
- **191 testes verdes** (a Etapa 4 não criou testes novos).
- Testados no Scalar: solicitar chamado (403 sem cargo, 201, 400 com prioridade inválida), meus chamados (200) e cancelar (200, 409 ao repetir, 403 com outra conta).
- Contas de teste no banco local: `ana.teste@gmail.com` (admin; senha esquecida) e `bruno.teste@gmail.com` (cargo `Junior` marcado direto no banco).
- O `.docx` ainda não recebeu as decisões das Etapas 3 e 4.
- **Próximo passo:** Etapa 5 (RabbitMQ e worker de triagem), num chat novo.

## Como trabalhar

O ritmo é lento e guiado, **um passo de cada vez**. Em cada mensagem há uma única ação (criar um arquivo, rodar os testes, olhar um erro). Só depois de eu confirmar o resultado (deu certo, o erro colado, quantos testes passaram) vem o passo seguinte.

A cada passo:

1. O conceito e o porquê, em poucas linhas e **enxutos**: eu escrevi os requisitos, então o foco é **onde cada regra aparece no código** (qual linha, método ou classe faz valer qual RN). Quando aparece uma tecnologia que eu nunca usei (Docker, MongoDB, JWT...), explicar também os **conceitos gerais**, partindo do zero.
2. O código completo do arquivo, pronto para colar.
3. **Onde, quando e como**: o caminho exato no Visual Studio (em inglês), com cada clique, ou o comando exato no Git Bash, e em qual pasta rodar.
4. O resultado esperado, incluindo o número de testes verdes.
5. No fim do passo, um bloco **"Onde estamos"**: o checklist da etapa (feito, passo atual, próximos) e a posição da etapa no projeto (por exemplo, "Etapa 3 de 8").

Regras do jeito de trabalhar:

- Arquivo entregue é sempre a versão completa e final (Ctrl+A, Delete, colar). Nada de alterar o mesmo arquivo em três rodadas.
- Os nomes das classes, métodos e namespaces são os que existem no projeto. Antes de responder, conferir com este roteiro e com o documento de projeto.
- **Nomes de classes novas: quem decide é o Claude**, seguindo as convenções do documento. Não perguntar o que já está decidido nos documentos.
- Conferir as contas (por exemplo, o total de testes) antes de informar.
- Se algo der erro, pedir o texto completo do erro, e não adivinhar. Se não souber onde está uma opção de menu ou da BIOS, pedir a foto da tela ou o nome das abas.
- **Não citar número de RN de memória.** Este roteiro e o README bastam como contexto; o `.docx` tem o mesmo conteúdo e não precisa ser pedido.
- Se um arquivo existente do projeto for afetado (por exemplo, um construtor que muda o comportamento dos testes), **pedir o arquivo antes** de entregar a versão final.
- Windows e Visual Studio estão em **inglês**: citar os menus com os nomes em inglês.
- Os comandos rodam no **Git Bash**, na raiz do repositório (a pasta local é `deskly-plataform`), salvo quando o passo disser outra pasta.
- **Git e GitHub ficam comigo** (branch, commit, push, PR e merge): não guiar nem mandar comandos de Git. Docker e outros comandos de terminal continuam guiados.
- Documentos atualizados são entregues só quando eu pedir.
- Ao terminar uma etapa, atualizar a linha **Progresso** do bloco de contexto abaixo e abrir um chat novo.
- Ao abrir um chat novo, o contexto do projeto do Claude precisa estar **igual ao bloco abaixo**. Se estiver desatualizado, o Claude começa na etapa errada (aconteceu na Etapa 3).

## Contexto para o Claude (colar nas instruções do projeto)

```
Contexto do Deskly
- Objetivo: o projeto fica no meu GitHub e quem baixar deve usar do jeito mais simples possível (sem alterar senha, criar banco ou gerar chave; segredos nunca no repositório). Considere isso nas próximas decisões.
- Este roteiro não fica no repositório: serve só para o contexto. O commit e o push eu faço por conta própria.
- Estou aprendendo; quero ser GUIADO, bem devagar, UM passo por mensagem. Sempre diga ONDE fazer, QUANDO e COMO (cada clique ou comando) e entregue o CÓDIGO COMPLETO quando houver código. Explique o conceito e o porquê de forma ENXUTA (eu escrevi os requisitos): mostre ONDE cada regra aparece no código. Quando surgir uma tecnologia nova para mim (Docker, MongoDB, JWT...), explique também os conceitos gerais, do zero. Revise o meu código.
- Ritmo: cada mensagem tem uma única ação. Depois dela, espere eu confirmar o resultado (deu certo, erro colado, quantos testes passaram) antes do próximo passo. Nunca despeje vários menus ou várias tarefas de uma vez. No fim de cada passo, mostre "Onde estamos": o checklist da etapa e a posição da etapa no projeto.
- Arquivos: entregue sempre a versão COMPLETA e FINAL do arquivo (eu faço Ctrl+A, Delete, colar). Se o passo alterar um arquivo existente que você não viu, peça o arquivo antes.
- Use os nomes REAIS do meu projeto (classes, métodos, namespaces) e as decisões dos documentos; não me pergunte o que já está definido neles. Nomes de classes novas: VOCÊ decide, seguindo as convenções. Confira a consistência e as contas (total de testes) antes de responder. NÃO cite números de RN de memória: se precisar, peça o trecho do documento.
- IDE: Visual Studio 2022 (17.14), EM INGLÊS (Solution Explorer, Add > Class..., Test > Test Explorer, Build). Windows também em inglês. .NET 9. Sem custo. Git pelo Git Bash. Docker Desktop instalado e funcionando. Não uso Angular ainda.
- Estrutura: Deskly.sln e docker-compose.yml na raiz (pasta local deskly-plataform; repositório GitHub N1colasAntunes/deskly-plataform); src/ (Deskly.Core, Deskly.Api, Deskly.Worker); tests/ (Deskly.Core.Tests, xUnit); docs/.
- Referências: Api, Worker e Tests referenciam o Core; o Core não referencia ninguém. (Conferir a referência no Worker quando ele for usar o Core.)
- API: ASP.NET Core Web API com controllers (sem MVC). Portas locais: https://localhost:7120 e http://localhost:5289. Scalar em https://localhost:7120/scalar/v1 (só em Development); documento OpenAPI em /openapi/v1.json. Scalar.AspNetCore na linha 2.x (a 3.x exige .NET 10). A API só responde enquanto roda no Visual Studio (F5, perfil https).
- Banco: MongoDB com MongoDB.Driver 3.14.2 (sem Entity Framework). Só a API e o worker falam com o banco; o Angular só fala com a API. Banco "deskly", coleções "usuarios" e "chamados". Connection string em appsettings.json, seção MongoDb (ConnectionString e NomeDoBanco).
- Infra local (Etapa 2, pronta): docker-compose.yml na raiz com mongo:8 (container deskly-mongodb, porta 127.0.0.1:27017, volume mongodb_data) e rabbitmq:4-management (container deskly-rabbitmq, portas 127.0.0.1:5672 e 127.0.0.1:15672, volume rabbitmq_data). Sem usuário/senha no MongoDB; RabbitMQ guest/guest; só para uso local. Subir com `docker compose up -d` (não sobe sozinho após reiniciar o Windows). Painel: http://localhost:15672. Connection string local: mongodb://localhost:27017.
- Git: uma branch por etapa, nomes em inglês com prefixo feat/, um pull request ao final. O Git e o GitHub são TODOS comigo (branch, commit, push, PR, merge): não me guie nem mande comandos de Git. Docker e outros comandos de terminal, me guie.
- Nomes de código: semânticos, em português, PascalCase sem acento; uma responsabilidade por classe; nunca nome de método como nome de classe. Classe de teste nomeada pelo caso de uso ou pela regra (ex.: SolicitarChamadoTests, HierarquiaDeCargosTests, FormatoDeEmailTests). Testes com [Theory] e [InlineData] quando a mesma regra tem vários casos.
- Dados de exemplo (nomes, e-mails) só existem dentro dos testes, em métodos auxiliares.
- Decisões fechadas: escada de cargos = Estagiário, Júnior, Pleno, Sênior, Alto escalão ("Não definido" = Cargo? null, fora do enum); admin do app pode assumir qualquer chamado, menos o que ele mesmo abriu; só quem abriu cancela; só o responsável resolve; palavras de níveis diferentes na triagem: vale o nível mais alto.
- Núcleo pronto (191 testes): enums; HierarquiaDeCargos.EhMaiorQue; PermissoesDoChamado.PodeAssumir; Usuario (construtor PRIVADO vazio para o driver; CriarAdmin é internal, com InternalsVisibleTo só para Deskly.Core.Tests; PodeDefinirCargos e DefinirCargo); Chamado (construtor, Triar, Cancelar, Assumir, Resolver); ClassificadorDeImpacto.Classificar(assunto, descricao); FilaDeAtendimento.Montar(chamados); FormatoDeEmail.EhValido(email); PoliticaDeSenha.Validar(senha). Erros: regra violada = InvalidOperationException; argumento inválido = ArgumentException ou derivada.
- API (Etapa 3, pronta): Persistencia (MapeamentoDeUsuario; RepositorioDeUsuarios com CriarIndicesAsync, InserirAsync, BuscarPorEmailAsync, BuscarPorIdAsync), Seguranca (HashDeSenha BCrypt custo 12; ChaveDeAssinatura; GeradorDeToken), Contratos (CadastroDeUsuarioRequisicao, UsuarioResposta, LoginRequisicao, LoginResposta), Controllers (AutenticacaoController: POST api/autenticacao/cadastro e login; UsuariosController: GET api/usuarios/eu com [Authorize]). Program.cs: GuidSerializer, mapeamento, MongoClient, IMongoDatabase, repositório, chave e GeradorDeToken como Singleton, AddAuthentication/AddJwtBearer (MapInboundClaims false) e UseAuthentication antes de UseAuthorization.
- JWT: pacote Microsoft.AspNetCore.Authentication.JwtBearer 9.0.23; HMAC-SHA256; claims só sub (Id) e expiração (60 min, Jwt:ExpiracaoEmMinutos); cargo e admin lidos do banco. Chave: Jwt:ChaveSecreta (user secrets, nunca no Git); sem ela, em Development é gerada ao subir; fora de Development a API não sobe. Quem clonar não precisa configurar nada.
- Regras do cadastro (decisões minhas): o corpo recebe SÓ nome, e-mail e senha; cargo e ehAdmin NÃO são aceitos (campos extras no JSON são ignorados); todo usuário novo nasce com Cargo? null e EhAdmin false; "confirmar senha" é da tela; Id e hash são do servidor; e-mail em minúsculas; o nome é validado pelo construtor do Usuario (sem regra nova na API); senha de 8 a 64 caracteres, sem exigência de maiúscula, número ou símbolo, guardada exatamente como digitada (sem Trim), e no máximo 72 bytes em UTF-8 (limite do BCrypt). E-mail: só o FORMATO (A), validado no controller de cadastro, e não no construtor do Usuario (para não quebrar os testes existentes, que usam e-mails de exemplo sem sufixo). Data de cadastro: FORA da v1.
- Respostas do cadastro: 201 (UsuarioResposta, sem hash), 400 (e-mail, senha ou nome inválidos), 409 (e-mail repetido; a unicidade é garantida pelo índice do banco, sem busca prévia).
- MongoDB.Driver 3.x: para gravar Guid é preciso registrar BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard)) uma vez, no início do programa. O driver só mapeia sozinho classe com construtor sem argumentos (pode ser privado). O Cargo é gravado como TEXTO ("Senior"), via NullableSerializer<Cargo>(EnumSerializer<Cargo>(BsonType.String)). Datas sempre em UTC.
- O primeiro admin é marcado direto no banco (mongosh, EhAdmin true). Documento escrito à mão não passa por validação nenhuma.
- Chamados (Etapa 4, pronta): Core: Chamado com construtor privado vazio para o driver. Persistencia: MapeamentoDeChamado (Prioridade, Impacto, Estado e CargoDeQuemAbriu como texto) e RepositorioDeChamados (InserirAsync, ListarPorSolicitanteAsync, BuscarPorIdAsync, AtualizarAsync com ReplaceOne). Contratos: SolicitacaoDeChamadoRequisicao (Assunto, Descricao, Prioridade como texto) e ChamadoResposta. Conversão para resposta se chama Desde (como UsuarioResposta.Desde). ChamadosController ([Authorize], api/chamados): POST (201/400/401/403), GET meus (200/401, mais recente primeiro), POST {id}/cancelar (200/401/403/404/409). Program.cs registra MapeamentoDeChamado e o repositório (Singleton).
- Definir cargo ainda não tem endpoint (UC 12): para testar, marcar o campo Cargo direto no banco com o nome do enum (ex.: Junior).
- Documentos: README.md no repositório; este roteiro serve só para o contexto do Claude. O .docx não precisa ser pedido. Só me entregue documentos atualizados quando eu pedir.
- Progresso: Etapas 0 a 4 concluídas (191 testes). PRÓXIMA: Etapa 5 (RabbitMQ e worker de triagem, UC 6), branch própria com prefixo feat/.
```

## Decisões já tomadas

| Tema | Decisão |
| --- | --- |
| Escada de cargos | Estagiário, Júnior, Pleno, Sênior, Alto escalão; "Não definido" fica fora (RN03) |
| Cargo "Não definido" | Fora do enum: `Cargo?` com `null`. `null` nunca é maior nem menor que ninguém (RN01, RN03) |
| Números dos enums | Começam em 1 e crescem do menor para o maior; 0 é "não preenchido" e é recusado |
| Ordem da lista | Decrescente por impacto e prioridade, crescente por data (RN15) |
| Topo da escada | O admin do app pode assumir qualquer chamado (RN17) |
| Admin e o próprio chamado | O admin não assume o próprio chamado (RN17); a checagem do próprio chamado vem antes da do admin |
| Cancelar | Só quem abriu; nem o admin nem cargo superior cancelam o chamado de outra pessoa (RN08) |
| Resolver | Só o responsável, nem o admin; exige o texto "o que foi feito" (RN18, RN19) |
| Separação da `EscadaDeCargos` (15/12) | `HierarquiaDeCargos` compara cargos (RN03); `PermissoesDoChamado` decide quem assume (RN17) e usa a hierarquia. Uma responsabilidade por classe; nenhuma regra mudou |
| Cálculo do impacto | `ClassificadorDeImpacto.Classificar(assunto, descricao)`: junta os textos, ignora maiúsculas e acentos, casa só palavra inteira; vale o nível mais alto (Alto, Médio, Baixo); sem palavra, Médio (RN10, RN11) |
| Palavras-chave | 3 `HashSet` no código, 22 palavras por nível, sem acento e em minúsculas, com plural e flexões. A lista pode crescer; os testes não dependem dela inteira |
| Fila de atender | `FilaDeAtendimento.Montar(chamados)`: filtra Triado e Em atendimento e ordena (RN15). Quem pode ver a lista (RN14) é da API |
| Datas nos testes | `AbertoEm` vem do construtor (`UtcNow`); testes de ordem por data usam `Thread.Sleep(20)` |
| Entidades | `private set` e construtor que valida; `Guid` para o `Id`; senha só como hash; e-mail em minúsculas |
| Construtor privado do `Usuario` (Etapa 3) | O driver só mapeia sozinho classe com construtor sem argumentos (pode ser privado). Foi acrescentado `private Usuario()` no Core, sem nada de MongoDB nele. Descartado o atributo `[BsonConstructor]`, porque é código do MongoDB dentro do Core. Nenhum código C# de fora consegue usar o construtor privado, então não há nova forma de criar `Usuario` inválido. Na leitura, o driver não revalida |
| Como o cargo muda | Só por `Usuario.DefinirCargo(quemDefine, novoCargo)`; pode quem é admin ou Sênior ou acima (RN02) |
| Primeiro admin | Cadastrado pela API e marcado direto no banco (`EhAdmin: true`). `Usuario.CriarAdmin` é `internal`, só para os testes |
| Login | E-mail e senha; 200 com o token; mesmo 401 para e-mail inexistente e senha errada |
| Token JWT | HMAC-SHA256; só `sub` (Id) e expiração de 60 minutos; cargo e admin são consultados no banco |
| Chave do token | User secrets ou variável de ambiente; em `Development` sem chave, é gerada ao subir; fora dele a API não sobe |
| Dados copiados no chamado | Nome, cargo e `Id` de quem abriu, copiados na abertura (RN04). Só abre quem tem cargo definido |
| Triar | `Chamado.Triar(impacto)` só grava e muda o estado; o cálculo por palavras-chave é outra peça. Quem chama as duas em sequência é o worker (Etapa 5) |
| Erros do núcleo | Regra violada: `InvalidOperationException`. Argumento inválido: `ArgumentException` ou derivada |
| IDE e .NET | Visual Studio 2022 com .NET 9 (o VS 2022 não suporta .NET 10) |
| Tipo de API | Web API com controllers; sem MVC |
| Banco | MongoDB.Driver (versão 3.14.2); sem Entity Framework |
| Quem fala com o banco | Só a API e o worker, pelo `MongoDB.Driver`. O Angular só fala com a API (HTTP), porque o código do navegador é visível e alterável e a API é quem aplica as regras (RN05) |
| Docker | Só para o `docker-compose.yml` (MongoDB e RabbitMQ); API, worker e Angular rodam direto na máquina |
| Imagens do Docker | `mongo:8` e `rabbitmq:4-management` (a variante `management` traz o painel web na porta 15672) |
| Portas e segurança local | Todas as portas publicadas em `127.0.0.1`, para só o próprio computador alcançar os serviços. MongoDB sem usuário e senha; RabbitMQ com `guest`/`guest`. Aceitável só para desenvolvimento local |
| Dados dos containers | Volumes nomeados (`mongodb_data` e `rabbitmq_data`), para os dados sobreviverem a parar ou apagar os containers |
| Nomes no Docker | Containers `deskly-mongodb` e `deskly-rabbitmq`. Volumes e rede levam o nome da pasta como prefixo (`deskly-plataform_...`) |
| Banco e coleções | Banco `deskly`; coleções `usuarios` (Etapa 3) e `chamados` (Etapa 4). O `Id` (`Guid`) das entidades vira o `_id` do documento. O MongoDB cria banco e coleção na primeira gravação (ou no primeiro índice) |
| Campos no documento | Têm o mesmo nome das propriedades do C#: `Nome`, `Email`, `SenhaHash`, `Cargo`, `EhAdmin`. O `Cargo` é gravado como texto (`"Senior"`) ou `null` |
| `Guid` no driver 3.x | Registrar uma vez, no início do programa: `BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard))`. Sem isso o driver recusa gravar `Guid` |
| Connection string | `mongodb://localhost:27017`, no `appsettings.json` da API (seção `MongoDb`, chaves `ConnectionString` e `NomeDoBanco`). Se uma das chaves faltar, a API para na inicialização com mensagem clara |
| Mapeamento do banco | Na API (`Persistencia/MapeamentoDeUsuario`), nunca no Core: `BsonClassMap` com `AutoMap()` e o `Cargo` como texto |
| Repositório | `RepositorioDeUsuarios` é o único que conhece a coleção `usuarios`. `InserirAsync` devolve `bool` (`false` = e-mail repetido); `BuscarPorEmailAsync` normaliza o e-mail (Trim e minúsculas) antes de buscar |
| E-mail único | Garantido por **índice único** no MongoDB (`email_unico`, criado ao iniciar a API; seguro de repetir). Não há busca prévia: o banco decide, sem a brecha de duas requisições simultâneas |
| Hash de senha | `BCrypt.Net-Next`, na classe `HashDeSenha` (`Gerar` e `Conferir`), com fator de custo 12. Fica na API: o Core nunca vê a senha pura, só o hash |
| Campos do cadastro | Só nome, e-mail e senha. Cargo e admin não são aceitos; campos extras são ignorados; todo usuário novo nasce com `Cargo? = null` e `EhAdmin = false` |
| Nome no cadastro | Validado pelo construtor do `Usuario`, sem regra nova na API |
| E-mail no cadastro | Só o **formato** (`nome@dominio.sufixo`), por `FormatoDeEmail.EhValido`. Não é lista de provedores (barraria e-mail de empresa). A validação fica no controller, **não** no construtor do `Usuario`, para não quebrar os testes existentes. Consequência: o `Usuario` ainda aceita qualquer e-mail não vazio; só o cadastro da API valida o formato |
| Senha no cadastro | De 8 a 64 caracteres, sem exigência de maiúscula, número ou símbolo, guardada exatamente como digitada (sem `Trim`). Máximo de 72 bytes em UTF-8, por causa do limite do BCrypt. Regra em `PoliticaDeSenha.Validar` (Core), chamada pelo controller |
| Data de cadastro | Fora da v1 |
| "Confirmar senha" | Responsabilidade da tela (Angular), não da API |
| Respostas do cadastro | 201 com `UsuarioResposta` (sem hash; `Cargo` como texto ou `null`), 400 para dados inválidos, 409 para e-mail repetido. O 409 revela que o e-mail já tem conta: aceitável na v1 |
| Scalar | `Scalar.AspNetCore` na linha **2.x** (a 3.x exige .NET 10). Só em `Development`. `Microsoft.AspNetCore.OpenApi` já vem do template |
| Laboratório descartável | O projeto `Deskly.Laboratorio` serviu só para o primeiro contato com o driver e foi apagado (projeto, pasta e banco `laboratorio`) antes do fim da etapa |
| Git | Uma branch por etapa, nomes em inglês com `feat/`, um PR ao final; tudo feito pelo autor |
| Quem abre o chamado | Vem do token, nunca do corpo; o corpo tem só assunto, descrição e prioridade |
| Prioridade na API | Texto com o nome do enum (ex.: `Alta`), sem diferenciar maiúsculas; número é recusado (400) |
| Meus chamados | Só os que a própria pessoa abriu, do mais recente para o mais antigo. A fila de atender é outra lista (Etapa 6) |
| Cancelar na API | `POST /api/chamados/{id}/cancelar`: 404 se não existe, 403 se não foi quem abriu, 409 se o estado não permite. Não apaga o documento |

## Estrutura do repositório

```
deskly-plataform/
├── Deskly.sln
├── docker-compose.yml
├── src/
│   ├── Deskly.Core/        (Class Library)
│   │   ├── Enums/          (Cargo, EstadoChamado, Prioridade, Impacto)
│   │   ├── Entidades/      (Usuario, Chamado)
│   │   └── Regras/         (HierarquiaDeCargos, PermissoesDoChamado,
│   │                        ClassificadorDeImpacto, FilaDeAtendimento,
│   │                        FormatoDeEmail, PoliticaDeSenha)
│   ├── Deskly.Api/         (Web API)
│   │   ├── Contratos/      (CadastroDeUsuarioRequisicao, UsuarioResposta,
│   │   │                    LoginRequisicao, LoginResposta,
│   │   │                    SolicitacaoDeChamadoRequisicao, ChamadoResposta)
│   │   ├── Controllers/    (AutenticacaoController, UsuariosController,
│   │   │                    ChamadosController)
│   │   ├── Persistencia/   (MapeamentoDeUsuario, RepositorioDeUsuarios,
│   │   │                    MapeamentoDeChamado, RepositorioDeChamados)
│   │   ├── Seguranca/      (HashDeSenha, ChaveDeAssinatura, GeradorDeToken)
│   │   ├── appsettings.json
│   │   └── Program.cs
│   └── Deskly.Worker/      (Worker Service)
├── tests/
│   └── Deskly.Core.Tests/  (xUnit; pastas Enums, Entidades, Regras)
└── docs/
    └── Deskly - Documento de Projeto.docx
```

## Ao abrir o próximo chat

1. Colar o bloco "Contexto para o Claude" acima nas instruções do projeto (apagar o antigo) e substituir os arquivos `roteiro.md` e `README.md` do projeto.
2. Criar a branch da Etapa 5 a partir da `main` atualizada (autor).
3. Test Explorer com **191 testes verdes**.
4. Docker Desktop aberto e `docker compose up -d` na raiz.
5. Subir a API (F5, perfil `https`) e abrir https://localhost:7120/scalar/v1.

## As etapas

Estratégia: construir o back-end primeiro, testando por Scalar ou por arquivos `.http`, e deixar o Angular para depois. Assim, a cada etapa há só uma tecnologia nova.

### Etapa 0: Ambiente e repositório (concluída)

- [x] SDK do .NET instalado (`dotnet --version` = 9.0.304)
- [x] Repositório no GitHub (`N1colasAntunes/deskly-plataform`), com README, LICENSE e .gitignore
- [x] Solution com Core, Api, Worker e Core.Tests
- [x] Build sem erros e API subindo
- [x] Branch, commit, push e pull request de `feature/estrutura-inicial`

Anotações:

- O `Deskly.Core.Tests` **não** vinha com a referência ao Core. Ela foi adicionada na Etapa 1, editando o `.csproj` (`<ProjectReference Include="..\..\src\Deskly.Core\Deskly.Core.csproj" />`). O `Deskly.Api` também não vinha com ela (adicionada na Etapa 3, por *Dependencies > Add Project Reference...*). **Conferir o mesmo no Worker** quando ele for usar o Core. Atenção: *Build Dependencies > Project Dependencies* é outra coisa (só a ordem de compilação).
- O controller de exemplo (`WeatherForecastController` e a classe `WeatherForecast`) foi apagado na Etapa 3.

### Etapa 1: Núcleo de regras (concluída, 149 testes verdes)

Objetivo: o coração do projeto, só C#, sem banco, sem API e sem fila. Branches `feat/rules` (passos 1 a 3) e `feat/ticket-lifecycle` (passo 4 em diante), ambas mergeadas na `main`.

**Passo 1: Enums** (3 testes)

- [x] `Cargo`, `EstadoChamado`, `Prioridade` e `Impacto`, com números a partir de 1
- [x] `OrdemDosEnumsTests`: protege a ordem dos valores

**Passo 2: Hierarquia de cargos e permissão de assumir** (25 testes)

- [x] `HierarquiaDeCargos.EhMaiorQue` (RN03) e `HierarquiaDeCargosTests` (13 testes)
- [x] `PermissoesDoChamado.PodeAssumir` (RN17) e `PermissoesDoChamadoTests` (12 testes)
- Esses dois nasceram juntos na `EscadaDeCargos` e foram separados no fechamento da etapa.

**Passo 3: Entidades** (45 testes)

- [x] `Usuario`: construtor que valida, `CriarAdmin` (provisório), `PodeDefinirCargos` e `DefinirCargo`
- [x] `UsuarioTests` (15 testes) e `DefinirCargoTests` (10 testes)
- [x] `Chamado`: construtor que valida (RN04, RN06, RN07, RN13)
- [x] `SolicitarChamadoTests` (20 testes)

**Passo 4: Transições do `Chamado`** (42 testes)

- [x] `Triar`, `Cancelar`, `Assumir` e `Resolver` no `Chamado.cs` (o `Assumir` usa `PermissoesDoChamado.PodeAssumir`)
- [x] `TriarChamadoTests` (9 testes)
- [x] `CancelarChamadoTests` (8 testes)
- [x] `AssumirChamadoTests` (13 testes): inclui o teste do admin que não assume o próprio chamado
- [x] `ResolverChamadoTests` (12 testes)

**Passo 5: Triagem por palavras-chave** (25 testes)

- [x] `ClassificadorDeImpacto.Classificar(assunto, descricao)` (RN10, RN11)
- [x] 22 palavras por nível; sem palavra, Médio; nível mais alto vence; palavra inteira, sem acento e sem maiúsculas
- [x] `ClassificadorDeImpactoTests` (25 testes)

**Passo 6: Ordenação da lista de atender** (9 testes)

- [x] `FilaDeAtendimento.Montar(chamados)`: só Triados e Em atendimento, ordem impacto, prioridade, data (RN14 no que cabe ao núcleo, RN15)
- [x] `FilaDeAtendimentoTests` (9 testes)

**Fechamento da etapa**

- [x] Todos os testes verdes (149)
- [x] Separação da `EscadaDeCargos` em `HierarquiaDeCargos` e `PermissoesDoChamado`
- [x] Documento de projeto e roteiro atualizados
- [x] Commit, push e pull request da etapa para a `main`, revisão e merge

Contagem de testes por passo: 3 (passo 1) + 25 (passo 2) + 45 (passo 3) + 42 (passo 4) + 25 (passo 5) + 9 (passo 6) = 149.

### Etapa 2: MongoDB + Docker, o mínimo necessário (concluída)

Branch `feat/docker-infra`, mergeada na `main`. Os 149 testes continuaram verdes.

- [x] Docker Desktop instalado e funcionando (`docker run hello-world` deu certo)
- [x] Virtualização de hardware ligada na BIOS (ver "Problemas já encontrados")
- [x] `docker-compose.yml` com MongoDB e RabbitMQ, ambos rodando
- [x] Painel do RabbitMQ acessado em http://localhost:15672 (`guest`/`guest`)
- [x] Primeiro contato com o `MongoDB.Driver` 3.14.2: gravar e ler um documento, num projeto de laboratório descartável
- [x] Laboratório removido (projeto, pasta e banco `laboratorio`)
- [x] Commit, pull request e merge

**Conceitos aprendidos**

- **Imagem:** o "pacote pronto" de um programa. **Container:** uma imagem em execução. **Docker Compose:** um arquivo (`docker-compose.yml`) que descreve vários containers de uma vez. **Volume:** pasta gerenciada pelo Docker, fora do container, que guarda os dados quando o container é apagado. **Docker Desktop:** o aplicativo do Windows que traz o Docker e o Compose.
- O Docker tem duas partes: o **client** (o comando `docker` que digitamos) e o **daemon** (o serviço em segundo plano, mantido pelo Docker Desktop, que faz o trabalho).
- YAML organiza por indentação: usar 2 espaços, nunca Tab.
- `ports: "127.0.0.1:27017:27017"` liga `máquina:container`; o `127.0.0.1` restringe ao próprio computador.
- MongoDB: banco (`database`) contém coleções (`collection`), que contêm documentos (JSON). Banco e coleção nascem na primeira gravação.
- RabbitMQ é um *message broker*: a API deixa o recado numa fila e responde na hora; o worker pega o recado quando puder. Porta 5672 para os programas, 15672 para o painel.

**O arquivo final** (`docker-compose.yml`, na raiz do repositório):

```yaml
services:
  mongodb:
    image: mongo:8
    container_name: deskly-mongodb
    ports:
      - "127.0.0.1:27017:27017"
    volumes:
      - mongodb_data:/data/db

  rabbitmq:
    image: rabbitmq:4-management
    container_name: deskly-rabbitmq
    ports:
      - "127.0.0.1:5672:5672"
      - "127.0.0.1:15672:15672"
    volumes:
      - rabbitmq_data:/var/lib/rabbitmq

volumes:
  mongodb_data:
  rabbitmq_data:
```

**O que o laboratório mostrou** (o que foi reaproveitado na API, na Etapa 3):

```csharp
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;

// uma vez, no início do programa (driver 3.x não grava Guid sem isso)
BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

var cliente = new MongoClient("mongodb://localhost:27017");   // a conexão
var banco = cliente.GetDatabase("laboratorio");                // o banco
var colecao = banco.GetCollection<Anotacao>("anotacoes");      // a coleção e a classe C#

await colecao.InsertOneAsync(anotacao);                        // gravar
var todas = await colecao.Find(_ => true).ToListAsync();       // ler tudo
// ler um só: colecao.Find(a => a.Id == id).FirstOrDefaultAsync()
```

A propriedade `Id` da classe vira o campo `_id` do documento por convenção. O driver converte objeto C# em documento (BSON) e o inverso.

**Comandos do dia a dia**

| Comando | O que faz |
| --- | --- |
| `docker compose up -d` | Sobe o que está no arquivo, em segundo plano. Seguro de repetir |
| `docker compose stop` | Para os containers; os dados continuam |
| `docker compose down` | Apaga os containers; os dados continuam nos volumes |
| `docker compose down -v` | Apaga containers **e dados**. Só para recomeçar do zero |
| `docker ps` | Lista os containers rodando |
| `docker exec -it deskly-mongodb mongosh` | Abre o terminal do MongoDB dentro do container |
| `docker exec deskly-mongodb mongosh --quiet --eval "db.getSiblingDB('NOME').dropDatabase()"` | Apaga um banco pelo nome (foi usado para apagar o `laboratorio`) |

Os containers **não sobem sozinhos** depois de reiniciar o Windows: abrir o Docker Desktop e rodar `docker compose up -d`.

**Problemas já encontrados**

- *"Virtualization is disabled in firmware"* ao abrir o Docker Desktop: a virtualização estava desligada na BIOS. No Windows deste computador, o menu *Troubleshoot > Advanced options* não tinha "UEFI Firmware Settings"; a saída foi apertar a tecla da BIOS ao ligar. A BIOS é AMI Aptio e a opção (Intel Virtualization Technology) fica em **Advanced > CPU Configuration**; salvar com F10. Conferir depois em Task Manager > Performance > CPU > Virtualization = Enabled.
- A conexão com o MongoDB, se falhar, demora cerca de 30 segundos e termina em `Server selection timeout`: quase sempre é container parado.

### Etapa 3: API com cadastro e login (UC 1 e 2), concluída

Branch `feat/auth`. **191 testes verdes** (149 + 29 do `FormatoDeEmailTests` + 13 do `PoliticaDeSenhaTests`).

- [x] Scalar (linha 2.x), `MongoDB.Driver`, mapeamento do `Usuario`, repositório com índice único `email_unico`
- [x] Hash BCrypt, `FormatoDeEmail` e `PoliticaDeSenha`
- [x] Cadastro, testado: 201, documento no banco, 409, 400 e campos extras ignorados
- [x] JWT: `ChaveDeAssinatura`, `GeradorDeToken`, `Program.cs` e `POST login` (200 e 401)
- [x] `GET /api/usuarios/eu` protegido (401 sem token, 200 com token)
- [x] Primeiro admin no banco e `CriarAdmin` restrito aos testes
- [x] README e roteiro atualizados
- [x] Commit, pull request e merge

**Conceitos aprendidos:** JWT (cabeçalho, dados e assinatura; assinado, mas não escondido), cabeçalho `Authorization: Bearer`, user secrets e `[Authorize]`.

**Pendências sem pressa:** testar a subida sem `Jwt:ChaveSecreta` (a chave gerada ainda não foi exercitada); mensagem do nome em 400 sem o sufixo `(Parameter 'nome')`; teste automatizado dos controllers.

**Problemas já encontrados**

- *Scalar 3.x incompatível com net9.0*: usar a linha 2.x.
- *`ERR_CONNECTION_REFUSED` no Scalar*: a API não está rodando.
- *`Now listening on` não aparece no Output*: trocar a fonte em **Show output from:** para a do ASP.NET Core Web Server.
- *`modifiedCount: 0` no `updateOne`*: o campo já tinha o valor pedido.

### Etapa 4: Solicitar chamado e Meus chamados (UC 3, 4, 5), concluída

- [x] Construtor privado no `Chamado`, `MapeamentoDeChamado` e `RepositorioDeChamados`
- [x] Contratos e `ChamadosController` (solicitar, meus, cancelar), testados no Scalar

**Problemas já encontrados:** token deixa de valer quando a API reinicia sem chave fixa (fazer login de novo); senha esquecida não se recupera (só há o hash: cadastrar outra conta).

### Etapa 5: RabbitMQ + Worker de triagem (UC 6)

- O chamado nasce Aberto, a API deixa o recado na fila, o worker calcula o impacto e atualiza para Triado.
- O RabbitMQ já está rodando (Etapa 2); aqui entram o pacote de cliente do RabbitMQ, a fila e o consumo no worker.
- É o momento em que a arquitetura "fecha".

**Pontos a resolver no início da etapa**

- Conferir a referência do Worker ao Core.
- Mapeamento e repositório estão na `Deskly.Api`; decidir como o Worker vai usá-los sem duplicar nem pôr MongoDB no Core.
- Chamados já gravados como `Aberto` não têm recado na fila: não serão triados sozinhos.
- `AtualizarAsync` substitui o documento inteiro: se um cancelamento ocorrer durante a triagem, um pode sobrescrever o outro.

### Etapa 6: Atender, assumir e resolver (UC 7, 8, 10, 11, 12, 13)

- O restante do fluxo, já com o log funcionando.
- Agendar/Ligar usa o mesmo `Assumir` do `Chamado` e ganha código próprio aqui.
- Definir quem pode ver o log.

### Etapa 7: Angular

- Com a API pronta e testada, aprender Angular consumindo algo que já funciona.
- Para Angular, o VS Code costuma ser mais confortável que o Visual Studio, e é gratuito. Precisa de Node.js e Angular CLI.
- Opcional: começar o tutorial oficial (angular.dev) em paralelo às etapas 3 a 6.
- Quando o Angular chamar a API pelo navegador, vai ser preciso configurar o **CORS** na API (hoje o Scalar roda no mesmo endereço da API, então não precisa).

### Etapa 8: Chat em tempo real (UC 9)

- Por último, com SignalR.
- Sugestão do documento: entregar primeiro com mensagens salvas no chamado e ligar o tempo real depois.
