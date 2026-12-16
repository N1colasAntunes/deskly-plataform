# Deskly: roteiro de construção
 
Atualizado em 15/12/2026. Este arquivo vai em `docs/roteiro.md` no repositório.
 
## Como trabalhar
 
O ritmo é lento e guiado, **um passo de cada vez**. Em cada mensagem há uma única ação (criar um arquivo, rodar os testes, olhar um erro). Só depois de eu confirmar o resultado (deu certo, o erro colado, quantos testes passaram) vem o passo seguinte.
 
A cada passo:
 
1. O conceito e o porquê, em poucas linhas e **enxutos**: eu escrevi os requisitos, então o foco é **onde cada regra aparece no código** (qual linha, método ou classe faz valer qual RN).
2. O código completo do arquivo, pronto para colar.
3. O caminho exato no Visual Studio (em inglês), com cada clique.
4. O resultado esperado, incluindo o número de testes verdes.
 
Regras do jeito de trabalhar:
 
- Arquivo entregue é sempre a versão completa e final (Ctrl+A, Delete, colar). Nada de alterar o mesmo arquivo em três rodadas.
- Os nomes das classes, métodos e namespaces são os que existem no projeto. Antes de responder, conferir com este roteiro e com o documento de projeto.
- **Nomes de classes novas: quem decide é o Claude**, seguindo as convenções do documento. Não perguntar o que já está decidido nos documentos.
- Conferir as contas (por exemplo, o total de testes) antes de informar.
- Se algo der erro, pedir o texto completo do erro, e não adivinhar.
- Commit e push são decisão minha. Só entram comandos de Git quando eu pedir.
- Ao terminar uma etapa, atualizar a linha **Progresso** do bloco de contexto abaixo e abrir um chat novo.
 
## Contexto para o Claude (colar nas instruções do projeto)
 
```
Contexto do Deskly
- Estou aprendendo; quero ser GUIADO, bem devagar, UM passo por mensagem. Explique o conceito e o porquê de forma ENXUTA (eu escrevi os requisitos): mostre ONDE cada regra aparece no código. Diga exatamente o que clicar ou criar, entregue o CÓDIGO COMPLETO e revise o meu código.
- Ritmo: cada mensagem tem uma única ação. Depois dela, espere eu confirmar o resultado (deu certo, erro colado, quantos testes passaram) antes do próximo passo. Nunca despeje vários menus ou várias tarefas de uma vez.
- Arquivos: entregue sempre a versão COMPLETA e FINAL do arquivo (eu faço Ctrl+A, Delete, colar).
- Use os nomes REAIS do meu projeto (classes, métodos, namespaces) e as decisões dos documentos; não me pergunte o que já está definido neles. Nomes de classes novas: VOCÊ decide, seguindo as convenções. Confira a consistência e as contas (total de testes) antes de responder.
- IDE: Visual Studio 2022 (17.14), EM INGLÊS (Solution Explorer, Add > Class..., Test > Test Explorer, Build). .NET 9. Sem custo. Git pelo Git Bash. Não uso Angular nem Docker ainda.
- Estrutura: Deskly.sln na raiz; src/ (Deskly.Core, Deskly.Api, Deskly.Worker); tests/ (Deskly.Core.Tests, xUnit); docs/.
- Referências: Api, Worker e Tests referenciam o Core; o Core não referencia ninguém.
- API: ASP.NET Core Web API com controllers (sem MVC).
- Banco: MongoDB com MongoDB.Driver (sem Entity Framework). Docker só para docker-compose (MongoDB + RabbitMQ).
- Git: uma branch por etapa, nomes em inglês com prefixo feat/, um commit por passo, um pull request ao final. Eu decido quando commitar: NÃO mande comandos de commit ou push por conta própria.
- Nomes de código: semânticos, em português, PascalCase sem acento; uma responsabilidade por classe; nunca nome de método como nome de classe. Classe de teste nomeada pelo caso de uso ou pela regra (ex.: SolicitarChamadoTests, HierarquiaDeCargosTests).
- Dados de exemplo (nomes, e-mails) só existem dentro dos testes, em métodos auxiliares.
- Decisões fechadas: escada de cargos = Estagiário, Júnior, Pleno, Sênior, Alto escalão ("Não definido" = Cargo? null, fora do enum); admin do app pode assumir qualquer chamado, menos o que ele mesmo abriu; só quem abriu cancela; só o responsável resolve; palavras de níveis diferentes na triagem: vale o nível mais alto.
- Núcleo pronto (Etapa 1): enums; HierarquiaDeCargos.EhMaiorQue; PermissoesDoChamado.PodeAssumir; Usuario; Chamado (construtor, Triar, Cancelar, Assumir, Resolver); ClassificadorDeImpacto.Classificar(assunto, descricao); FilaDeAtendimento.Montar(chamados). Erros: regra violada = InvalidOperationException; argumento inválido = ArgumentException ou derivada.
- LEMBRETE DE SEGURANÇA: Usuario.CriarAdmin é provisório. Quando o primeiro admin for criado direto no banco (Etapa 3), o PASSO SEGUINTE começa removendo o CriarAdmin do código de produção (deixá-lo visível só ao projeto de testes, com internal + InternalsVisibleTo, nunca à API). Me lembre.
- Documentos: docs/Deskly - Documento de Projeto.docx (regras RN01 a RN20, casos de uso 1 a 13) e docs/roteiro.md.
- Progresso: Etapas 0 e 1 concluídas (149 testes verdes; o commit e o PR da feat/ticket-lifecycle ficam comigo). Próximo: Etapa 2 (docker-compose com MongoDB e RabbitMQ; primeiro contato com o MongoDB.Driver).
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
| Datas nos testes | `AbertoEm` vem do construtor (`UtcNow`); testes de ordem por data usam `Thread.Sleep(20)`. |
| Entidades | `private set` e construtor que valida; `Guid` para o `Id`; senha só como hash; e-mail em minúsculas |
| Como o cargo muda | Só por `Usuario.DefinirCargo(quemDefine, novoCargo)`; pode quem é admin ou Sênior ou acima (RN02) |
| Primeiro admin | `Usuario.CriarAdmin` é provisório (ver lembrete de segurança) |
| Dados copiados no chamado | Nome, cargo e `Id` de quem abriu, copiados na abertura (RN04). Só abre quem tem cargo definido |
| Triar | `Chamado.Triar(impacto)` só grava e muda o estado; o cálculo por palavras-chave é outra peça. Quem chama as duas em sequência é o worker (Etapa 5) |
| Erros do núcleo | Regra violada: `InvalidOperationException`. Argumento inválido: `ArgumentException` ou derivada |
| IDE e .NET | Visual Studio 2022 com .NET 9 (o VS 2022 não suporta .NET 10) |
| Tipo de API | Web API com controllers; sem MVC |
| Banco | MongoDB.Driver; sem Entity Framework |
| Docker | Só para o `docker-compose.yml` (MongoDB e RabbitMQ) |
| Git | Uma branch por etapa, nomes em inglês com `feat/`, um commit por passo, um PR ao final |
 
## Estrutura do repositório
 
```
deskly/
├── Deskly.sln
├── src/
│   ├── Deskly.Core/        (Class Library)
│   │   ├── Enums/          (Cargo, EstadoChamado, Prioridade, Impacto)
│   │   ├── Entidades/      (Usuario, Chamado)
│   │   └── Regras/         (HierarquiaDeCargos, PermissoesDoChamado,
│   │                        ClassificadorDeImpacto, FilaDeAtendimento)
│   ├── Deskly.Api/         (Web API)
│   └── Deskly.Worker/      (Worker Service)
├── tests/
│   └── Deskly.Core.Tests/  (xUnit; pastas Enums, Entidades, Regras)
└── docs/
    ├── roteiro.md
    └── Deskly - Documento de Projeto.docx
```
 
## Ao abrir o próximo chat
 
Antes de seguir para a Etapa 2, conferir no Git Bash e no Visual Studio:
 
- Qual é a branch atual (a esperada é `feat/ticket-lifecycle`, até o PR ser feito).
- Se a `feat/rules` já foi mergeada na `main` pelo pull request. Se não foi, o PR da `feat/ticket-lifecycle` deve usar a `feat/rules` como base.
- Se o Test Explorer mostra **149 testes verdes**.
 
## As etapas
 
Estratégia: construir o back-end primeiro, testando por Swagger/Scalar ou por arquivos `.http`, e deixar o Angular para depois. Assim, a cada etapa há só uma tecnologia nova.
 
### Etapa 0: Ambiente e repositório (concluída)
 
- [x] SDK do .NET instalado (`dotnet --version` = 9.0.304)
- [x] Repositório `deskly` no GitHub, com README, LICENSE e .gitignore
- [x] Solution com Core, Api, Worker e Core.Tests
- [x] Build sem erros e API subindo
- [x] Branch, commit, push e pull request de `feature/estrutura-inicial`
 
Anotações:
 
- O `Deskly.Core.Tests` **não** vinha com a referência ao Core. Ela foi adicionada na Etapa 1, editando o `.csproj` (`<ProjectReference Include="..\..\src\Deskly.Core\Deskly.Core.csproj" />`). Conferir o mesmo nos projetos Api e Worker quando forem usar o Core.
- Em `Deskly.Api/Properties/launchSettings.json`, `launchBrowser` e `launchUrl: "weatherforecast"` foram só para testar e podem sair.
- O controller de exemplo (`WeatherForecastController` e a classe `WeatherForecast`) será apagado quando criarmos os endpoints reais.
- A interface de testes da API (Scalar ou Swagger) entra na Etapa 3.
 
### Etapa 1: Núcleo de regras (concluída, 149 testes verdes)
 
Objetivo: o coração do projeto, só C#, sem banco, sem API e sem fila. Branches: `feat/rules` (passos 1 a 3) e `feat/ticket-lifecycle` (passo 4 em diante).
 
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
- [ ] Commit, push e pull request da etapa para a `main` (decisão do autor), revisão e merge
- [ ] Abrir um chat novo para a Etapa 2, com a linha **Progresso** atualizada nas instruções do projeto
 
Contagem de testes por passo: 3 (passo 1) + 25 (passo 2) + 45 (passo 3) + 42 (passo 4) + 25 (passo 5) + 9 (passo 6) = 149.
 
### Etapa 2: MongoDB + Docker, o mínimo necessário
 
- Um `docker-compose.yml` que sobe MongoDB e RabbitMQ com um comando.
- Primeiro contato com o `MongoDB.Driver`: guardar e ler um documento.
- Aprender 10% do Docker que resolve 100% do problema. O Docker Desktop é gratuito para uso pessoal.
 
### Etapa 3: API com cadastro e login (UC 1 e 2)
 
- Hash de senha, token JWT, RN05 (a API confere permissão em toda ação).
- Primeiro endpoint de verdade; adicionar Scalar ou Swagger.
- Apagar o controller de exemplo.
- Criar o primeiro admin direto no banco (documento de projeto).
- **Passo seguinte a esse: remover o `Usuario.CriarAdmin` do código de produção**, deixando-o visível só ao projeto de testes (`internal` com `InternalsVisibleTo`). O Claude deve lembrar.
 
### Etapa 4: Solicitar chamado e Meus chamados (UC 3, 4, 5)
 
- Integra Core, API e MongoDB pela primeira vez.
 
### Etapa 5: RabbitMQ + Worker de triagem (UC 6)
 
- O chamado nasce Aberto, a API deixa o recado na fila, o worker calcula o impacto e atualiza para Triado.
- É o momento em que a arquitetura "fecha".
 
### Etapa 6: Atender, assumir e resolver (UC 7, 8, 10, 11, 12, 13)
 
- O restante do fluxo, já com o log funcionando.
- Agendar/Ligar usa o mesmo `Assumir` do `Chamado` e ganha código próprio aqui.
- Definir quem pode ver o log.
 
### Etapa 7: Angular
 
- Com a API pronta e testada, aprender Angular consumindo algo que já funciona.
- Para Angular, o VS Code costuma ser mais confortável que o Visual Studio, e é gratuito. Precisa de Node.js e Angular CLI.
- Opcional: começar o tutorial oficial (angular.dev) em paralelo às etapas 3 a 6.
 
### Etapa 8: Chat em tempo real (UC 9)
 
- Por último, com SignalR.
- Sugestão do documento: entregar primeiro com mensagens salvas no chamado e ligar o tempo real depois.
 