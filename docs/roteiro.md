# Deskly: roteiro de construção

Atualizado em 10/12/2026. Este arquivo vai em `docs/roteiro.md` no repositório.

## Como trabalhar

A cada etapa: aprender o conceito e o porquê, construir à mão, pedir revisão do código. Uma branch e um pull request por entrega. Ao terminar uma etapa, atualizar a linha **Progresso** do bloco de contexto abaixo e abrir um chat novo.

## Contexto para o Claude (colar nas instruções do projeto)

```
Contexto do Deskly
- Estou aprendendo; quero ser GUIADO passo a passo. Explique o conceito e o porquê, diga o que construir, e revise o meu código. Só entregue código pronto se eu pedir.
- IDE: Visual Studio 2022 (17.14), .NET 9. Sem custo. Não uso Angular nem Docker ainda.
- Estrutura: Deskly.sln na raiz; src/ (Deskly.Core, Deskly.Api, Deskly.Worker); tests/ (Deskly.Core.Tests, xUnit); docs/.
- Referências: Api, Worker e Tests referenciam o Core; o Core não referencia ninguém.
- API: ASP.NET Core Web API com controllers (sem MVC).
- Banco: MongoDB com MongoDB.Driver (sem Entity Framework). Docker só para docker-compose (MongoDB + RabbitMQ).
- Decisões fechadas: escada de cargos = Estagiário, Júnior, Pleno, Sênior, Alto escalão ("Não definido" fica fora); admin do app pode assumir qualquer chamado; começar com ~5 palavras-chave por nível de impacto.
- Fluxo de Git: uma branch e um pull request por entrega.
- Documento de projeto: docs/Deskly - Documento de Projeto.docx (regras RN01 a RN20 e casos de uso 1 a 13).
- Progresso: Etapa 0 concluída. Próximo: Etapa 1 (núcleo de regras com testes).
```

## Decisões já tomadas

| Tema | Decisão |
| --- | --- |
| Escada de cargos | Estagiário, Júnior, Pleno, Sênior, Alto escalão; "Não definido" fica fora (RN03) |
| Topo da escada | O admin do app pode assumir qualquer chamado (RN17) |
| Palavras-chave | Cerca de 5 por nível de impacto (Baixo, Médio, Alto); a lista pode crescer (RN10) |
| IDE e .NET | Visual Studio 2022 com .NET 9 (o VS 2022 não suporta .NET 10) |
| Tipo de API | Web API com controllers; sem MVC |
| Banco | MongoDB.Driver; sem Entity Framework |
| Docker | Só para o `docker-compose.yml` (MongoDB e RabbitMQ) |

## Estrutura do repositório

```
deskly/
├── Deskly.sln
├── src/
│   ├── Deskly.Core/      (Class Library)
│   ├── Deskly.Api/       (Web API)
│   └── Deskly.Worker/    (Worker Service)
├── tests/
│   └── Deskly.Core.Tests/  (xUnit)
└── docs/
    ├── roteiro.md
    └── Deskly - Documento de Projeto.docx
```

## As etapas

Estratégia: construir o back-end primeiro, testando por Swagger/Scalar ou por arquivos `.http`, e deixar o Angular para depois. Assim, a cada etapa há só uma tecnologia nova.

### Etapa 0: Ambiente e repositório (concluída)

- [x] SDK do .NET instalado (`dotnet --version` = 9.0.304)
- [x] Repositório `deskly` no GitHub, com README, LICENSE e .gitignore
- [x] Solution com Core, Api, Worker e Core.Tests, com as referências corretas
- [x] Build sem erros e API subindo
- [x] Branch, commit, push e pull request de `feature/estrutura-inicial`

Anotações:

- Em `Deskly.Api/Properties/launchSettings.json`, `launchBrowser` e `launchUrl: "weatherforecast"` foram só para testar e podem sair.
- O controller de exemplo (`WeatherForecastController` e a classe `WeatherForecast`) será apagado quando criarmos os endpoints reais.
- A interface de testes da API (Scalar ou Swagger) entra na Etapa 3.

### Etapa 1: Núcleo de regras (só C#, sem banco, sem API)

Objetivo: o coração do projeto, sem depender de nada externo.

- Entidades: usuário, chamado.
- Enums: estado do chamado, prioridade, impacto, cargo.
- Escada de cargos e comparação "cargo maior que" (RN03, RN17).
- Regras testadas com xUnit: RN03, RN08, RN09, RN10 a RN12, RN15, RN17, RN18, RN19.
- Cada regra com pelo menos um teste que passa e um que falha pelo motivo certo.

Pergunta a decidir aqui: o admin pode assumir o próprio chamado? (sugestão: não)

### Etapa 2: MongoDB + Docker, o mínimo necessário

- Um `docker-compose.yml` que sobe MongoDB e RabbitMQ com um comando.
- Primeiro contato com o `MongoDB.Driver`: guardar e ler um documento.
- Aprender 10% do Docker que resolve 100% do problema. O Docker Desktop é gratuito para uso pessoal.

### Etapa 3: API com cadastro e login (UC 1 e 2)

- Hash de senha, token JWT, RN05 (a API confere permissão em toda ação).
- Primeiro endpoint de verdade; adicionar Scalar ou Swagger.
- Apagar o controller de exemplo.

### Etapa 4: Solicitar chamado e Meus chamados (UC 3, 4, 5)

- Integra Core, API e MongoDB pela primeira vez.

### Etapa 5: RabbitMQ + Worker de triagem (UC 6)

- O chamado nasce Aberto, a API deixa o recado na fila, o worker calcula o impacto e atualiza para Triado.
- É o momento em que a arquitetura "fecha".

### Etapa 6: Atender, assumir e resolver (UC 7, 8, 10, 11, 12, 13)

- O restante do fluxo, já com o log funcionando.

### Etapa 7: Angular

- Com a API pronta e testada, aprender Angular consumindo algo que já funciona.
- Para Angular, o VS Code costuma ser mais confortável que o Visual Studio, e é gratuito. Precisa de Node.js e Angular CLI.
- Opcional: começar o tutorial oficial (angular.dev) em paralelo às etapas 3 a 6.

### Etapa 8: Chat em tempo real (UC 9)

- Por último, com SignalR.
- Sugestão do documento: entregar primeiro com mensagens salvas no chamado e ligar o tempo real depois.
