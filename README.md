# Sistema de Gestão de Biblioteca Universitária (SGBU)

## Projeto de Bloco — Desenvolvimento Back-End

- **Instituição:** Instituto Infnet
- **Professor:** Orlando Fonseca
- **Aluno:** Bruno César Pimentel Vieira
- **E-mail:** brunoc.vieira@al.infnet.edu.br
- **Entrega:** TP2, com o protótipo do TP1 preservado
- **Linguagem:** C#
- **Framework:** .NET 10

## Sobre o projeto

O projeto tem como objetivo desenvolver um Sistema de Gestão de Biblioteca Universitária que contemple o gerenciamento do acervo bibliográfico, dos membros e das operações de empréstimo, devolução, reserva e cobrança de multas.

No TP2, os casos de uso do TP1 orientam a implementação em C# de um console com armazenamento em memória. O objetivo é demonstrar como as entidades, as coleções privadas e o comportamento polimórfico dos papéis de acesso realizam as regras do modelo aprovado pelo estudante.

## Base desenvolvida no TP1

O TP1 reuniu os seguintes materiais.

1. Documento de requisitos funcionais e não funcionais.
2. Documentação das regras de negócio.
3. Identificação dos atores.
4. Especificação de três casos de uso.
5. Diagrama UML de casos de uso.
6. Configuração do ambiente C#.
7. Programa standalone inicial.
8. Justificativa do escopo e registro de suposições.

## Tecnologias

- C#
- .NET 10 SDK
- Visual Studio Code
- Visual Studio Community — IDE prevista no enunciado
- Markdown
- PlantUML

## Executar e testar

Na raiz do repositório, com o SDK .NET 10 indicado em `global.json`, execute os comandos abaixo.

```powershell
dotnet build src/BibliotecaStandaloneTP1
dotnet run --project src/BibliotecaStandaloneTP1
```

Os comandos a seguir executam os cenários de verificação e abrem o verificador original do TP1, respectivamente.

```powershell
dotnet run --project testes/VerificacaoTP2
dotnet run --project src/BibliotecaStandaloneTP1 -- --tp1
```

## Usar o console TP2

1. Informe a diária da multa em reais. O console aceita vírgula decimal e datas no formato `dd/mm/aaaa`.
2. Selecione **Bibliotecário**. Em **Acervo**, cadastre um livro e depois um exemplar da obra. Em **Membros**, cadastre um integrante da comunidade acadêmica.
3. Processe um empréstimo indicando a matrícula, o exemplar e a data da retirada. O prazo aparece na confirmação.
4. Use **Trocar papel** para entrar como membro pela matrícula. Consulte o acervo ou reserve um livro que tenha pelo menos um exemplar emprestado.
5. Volte ao papel de bibliotecário para processar a devolução, consultar multas, registrar pagamento, cancelar ou atender uma reserva. As operações de gestão também permitem atualizar e remover cadastros conforme seus vínculos.

A escolha de papel simula a autorização no console. O domínio verifica `PodeAdministrar()` antes de cada operação administrativa. A mesma chamada recebe respostas diferentes para um membro e para um bibliotecário. As solicitações de empréstimo e devolução são feitas ao bibliotecário, conforme os casos de uso do TP1.

## Decisões e limites

Os registros existem durante a execução. A disponibilidade combina liberação administrativa, conservação e ausência de empréstimo ativo. O cancelamento e o atendimento preservam o histórico da reserva. A devolução calcula a multa antes de encerrar o empréstimo. A biblioteca recusa a exclusão de um cadastro que possua vínculos. ISBN, matrícula e patrimônio são únicos. A comparação despreza espaços nas extremidades e diferenças de caixa. Para ISBN também são desconsiderados espaços e hífens de apresentação. O sistema utiliza as mesmas regras de circulação para os três tipos de membro.

## Estrutura e documentação

| Caminho | Conteúdo |
|---|---|
| [Requisitos](docs/requisitos.md) e [modelagem](docs/modelagem.md) | Regras, contratos e cobertura dos 11 casos de uso. |
| [Rastreabilidade](docs/rastreabilidade.md) e [registro de alterações](docs/registro_alteracoes.md) | Correspondência modelo–código, decisões e resultados dos testes. |
| [Ambiente e protótipo](docs/ambiente_e_prototipo.md) e [revisão do TP1](docs/revisão_e_entrega.md) | Documentação histórica da primeira entrega. |
| [Biblioteca.Dominio](src/Biblioteca.Dominio/Biblioteca.Dominio.csproj) | Entidades, enumerações, papéis e coordenadora em memória. |
| [BibliotecaStandaloneTP1](src/BibliotecaStandaloneTP1/Program.cs) | Ponto de entrada TP2 e opção de execução do verificador original. |
| [VerificacaoTP2](testes/VerificacaoTP2/Program.cs) | Bateria executável de testes do domínio e do console. |

## Diagramas

O PDF reúne os sete diagramas do TP2 e o relatório de rastreabilidade. [Baixar o PDF de modelagem e rastreabilidade](docs/TP2_Modelagem_e_Rastreabilidade.pdf)

| Diagrama | Fonte PlantUML | Exportação |
|---|---|---|
| Casos de uso do TP1 | [Fonte](docs/diagramas/casos_de_uso.puml) | [PNG](docs/diagramas/casos_de_uso.png) |
| Classes do TP2 | [Fonte](docs/diagramas/classes.puml) | [PNG](docs/diagramas/classes.png) |
| Sequência de empréstimo | [Fonte](docs/diagramas/sequencia/emprestimo.puml) | [PNG](docs/diagramas/sequencia/sequencia_emprestimo.png) |
| Sequência de devolução | [Fonte](docs/diagramas/sequencia/devolucao.puml) | [PNG](docs/diagramas/sequencia/sequencia_devolucao.png) |
| Sequência de reserva | [Fonte](docs/diagramas/sequencia/reserva.puml) | [PNG](docs/diagramas/sequencia/sequencia_reserva.png) |
| Comunicação de empréstimo | [Fonte](docs/diagramas/comunicacao/emprestimo.puml) | [PNG](docs/diagramas/comunicacao/comunicacao_emprestimo.png) |
| Comunicação de devolução | [Fonte](docs/diagramas/comunicacao/devolucao.puml) | [PNG](docs/diagramas/comunicacao/comunicacao_devolucao.png) |
| Comunicação de reserva | [Fonte](docs/diagramas/comunicacao/reserva.puml) | [PNG](docs/diagramas/comunicacao/comunicacao_reserva.png) |

## Repositório GitHub

[TP1 e TP2 — Sistema de Gestão de Biblioteca Universitária](https://github.com/fivebruno/TP1_Biblioteca)
