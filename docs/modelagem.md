# Modelagem do Sistema de Gestão de Biblioteca Universitária

A modelagem parte das entidades, dos casos de uso e das regras de negócio documentados no [levantamento de requisitos](requisitos.md).

## Modelo de classes

| Entidade | Responsabilidade |
|---|---|
| `Livro` | Identifica a obra bibliográfica por título, autor e ISBN. |
| `Exemplar` | Identifica a unidade física pelo patrimônio e registra sua disponibilidade e conservação. Cada exemplar pertence a um livro. |
| `Membro` | Identifica o aluno, professor ou funcionário pela matrícula e registra a validade do cadastro. |
| `Emprestimo` | Vincula um membro a um exemplar e registra as datas de retirada, prazo e devolução. |
| `Reserva` | Vincula um membro a um livro e registra a data da solicitação. |
| `Multa` | Registra o valor e o pagamento da cobrança por atraso. O membro responsável é obtido pelo empréstimo. |

As multiplicidades do histórico incluem empréstimos ativos e encerrados. A biblioteca deve limitar os ativos a três por membro e a um por exemplar. Uma reserva é vinculada ao livro e exige pelo menos um exemplar emprestado no momento da solicitação. [Diagrama de classes](diagramas/classes.puml)

## Decisões aprovadas pelo estudante para o TP2

`Biblioteca` coordenará as operações e manterá em memória coleções privadas de livros, exemplares, membros, empréstimos, reservas e multas. O histórico de empréstimos permitirá contar os ativos de um membro e verificar se um exemplar está emprestado. As entidades conservarão seus comportamentos próprios, como registrar a devolução e calcular o valor de uma multa a partir da diária fornecida.

As operações administrativas de `Biblioteca` consultarão o papel de acesso antes de alterar o estado. Os papéis de membro e de bibliotecário/administrador especializarão uma abstração comum de verificação de permissão. A mesma operação poderá assim ser recusada ou autorizada conforme o papel usado na chamada.

A entidade `Membro` representa a pessoa cadastrada e participa de empréstimos e reservas. O papel de acesso representa a autorização de quem solicita uma operação. A enumeração `TipoMembro` identifica aluno, professor ou funcionário. As três categorias seguem os mesmos prazos, limites e critérios de multa.

## Diagramas por caso de uso

Os diagramas de sequência mostram a ordem das chamadas e os fluxos alternativos. Os diagramas de comunicação usam mensagens numeradas para mostrar como os participantes colaboram.

| Caso de uso | Sequência | Comunicação | Regras principais |
|---|---|---|---|
| UC-04 — Processar empréstimo | [Empréstimo](diagramas/sequencia/emprestimo.puml) | [Empréstimo](diagramas/comunicacao/emprestimo.puml) | Cadastro válido, limite de três empréstimos ativos, exemplar disponível e adequado, prazo de 14 dias corridos. |
| UC-06 — Processar devolução | [Devolução](diagramas/sequencia/devolucao.puml) | [Devolução](diagramas/comunicacao/devolucao.puml) | Encerramento do empréstimo ativo, registro da data efetiva e multa proporcional aos dias de atraso. |
| UC-07 — Realizar reserva | [Reserva](diagramas/sequencia/reserva.puml) | [Reserva](diagramas/comunicacao/reserva.puml) | Cadastro válido, livro com exemplar emprestado e reserva vinculada ao livro. |

## Relação com o código

Os contratos de circulação, papéis e disponibilidade foram aprovados pelo estudante. O console TP2 seleciona o papel como simulação acadêmica de autorização. Cada operação administrativa confere o papel recebido. [Correspondência modelo–código](rastreabilidade.md)

## Contratos aprovados

| Operação de `Biblioteca` | Responsabilidade e resultado |
|---|---|
| `Biblioteca(decimal valorDiarioMulta)` | Receber e validar uma diária positiva na inicialização. O valor monetário será fornecido pela aplicação. |
| `bool EstaDisponivel(Exemplar exemplar)` | Consultar liberação administrativa, conservação adequada e ausência de empréstimo ativo. A decisão vale para o exemplar consultado. |
| `Emprestimo ProcessarEmprestimo(PapelAcesso papel, Membro membro, Exemplar exemplar, DateOnly dataRetirada)` | Verificar permissão, cadastro, quantidade de ativos e disponibilidade. Registrar o empréstimo e devolver o objeto com o prazo calculado. |
| `Multa? ProcessarDevolucao(PapelAcesso papel, Exemplar exemplar, DateOnly dataDevolucao)` | Verificar permissão, localizar o empréstimo ativo e registrar a data efetiva. No sucesso, devolver a multa registrada ou nulo para devolução em dia. Uma recusa segue o fluxo de erro. |
| `Reserva RealizarReserva(PapelMembro papel, Livro livro, DateOnly dataReserva)` | Obter o membro identificado pelo papel, verificar cadastro e existência de pelo menos um exemplar do livro com empréstimo ativo. Registrar e devolver a reserva. |
| `void RegistrarPagamento(PapelAcesso papel, Multa multa)` | Verificar permissão e delegar a baixa à multa registrada. |

**Papéis e encapsulamento.** A assinatura aprovada `bool PodeAdministrar()` expressa a distinção de permissões de RN-011. O papel de membro responde falso e o de bibliotecário responde verdadeiro. As operações administrativas consultam essa mesma abstração antes de modificar qualquer registro. A reserva recebe o papel de membro identificado. A aplicação local fornece os papéis segundo o ator do cenário. O membro beneficiário de um empréstimo pode ser diferente da pessoa que processa a operação.

As consultas públicas devolvem listas para leitura. Os objetos recebidos para circulação ou alteração devem pertencer aos registros da biblioteca. Os construtores de livro, exemplar e membro validam os dados de cadastro. O cadastro efetivo depende da operação administrativa. Criar empréstimos, multas e reservas ou alterar dados de entidades registradas é interno ao projeto de domínio. As assinaturas de cadastro, consulta, atualização e remoção estão no [diagrama de classes](diagramas/classes.puml).

**Disponibilidade e histórico.** O atributo aprovado `LiberadoParaUso` guarda a decisão administrativa. `EstaDisponivel` combina essa decisão com conservação e histórico. Após uma devolução, a busca por empréstimo ativo deixa de localizar aquele empréstimo. A liberação administrativa e a conservação continuam participando da consulta. O histórico admite vários empréstimos por membro e por exemplar. Os limites simultâneos são três e um, respectivamente.

**Resultado da devolução.** `Emprestimo.RegistrarDevolucao` registra a data e retorna `void`. Antes do encerramento, `CalcularDiasDeAtraso(dataDevolucao)` valida a data e permite preparar a eventual multa. Um erro no cálculo monetário mantém o empréstimo ativo. A multa obtém o membro pelo empréstimo. Encerramento e eventual registro da multa devem ter sucesso juntos. Uma segunda devolução encontra o empréstimo encerrado. [Regras de negócio](requisitos.md#7-regras-de-negócio)

## Cobertura dos casos de uso do TP1

| Caso de uso | Responsabilidade no TP2 | Regras centrais |
|---|---|---|
| UC-01 — Consultar acervo | `Biblioteca.ConsultarAcervo` permite selecionar uma obra. | RF-004 |
| UC-02 — Verificar disponibilidade | `ConsultarExemplares` identifica as unidades da obra e `EstaDisponivel` verifica cada unidade. | RF-005, RN-004, RN-005, RN-010 |
| UC-03 — Solicitar empréstimo | O membro apresenta o pedido ao bibliotecário. A primeira mensagem de UC-04 representa essa solicitação presencial. | RF-006 |
| UC-04 — Processar empréstimo | `Biblioteca.ProcessarEmprestimo` valida e registra. `Emprestimo` determina o prazo de 14 dias corridos. | RN-001, RN-003, RN-004, RN-005, RN-010, RN-011, RN-012 |
| UC-05 — Solicitar devolução | O membro entrega o exemplar e solicita a devolução ao bibliotecário na primeira mensagem de UC-06. | RF-008 |
| UC-06 — Processar devolução | `Biblioteca.ProcessarDevolucao` coordena encerramento, dias de atraso e eventual multa. | RN-002, RN-008, RN-009, RN-010, RN-011 |
| UC-07 — Realizar reserva | `Biblioteca.RealizarReserva` registra livro, membro e data. Um exemplar emprestado basta, mesmo que outro esteja disponível. Zero exemplares impede a reserva. | RN-006, RN-007, RN-012 |
| UC-08 — Gerenciar acervo | Cadastro, atualização e remoção de livros e exemplares em `Biblioteca`. A atualização da condição do exemplar permite sua regularização. | RF-001, RF-002, RN-010, RN-011 |
| UC-09 — Gerenciar membros | Cadastro, consulta, atualização e remoção em `Biblioteca`. A atualização alcança a validade do cadastro. | RF-003, RN-011 |
| UC-10 — Gerenciar reservas | O bibliotecário consulta as reservas e pode cancelar ou registrar o atendimento de uma reserva ativa. O histórico conserva as situações Ativa, Cancelada e Atendida. | RF-013, RN-011, SUP-003, SUP-004 |
| UC-11 — Gerenciar multas | `ProcessarDevolucao` registra a multa por atraso. `ConsultarMultas` e `RegistrarPagamento` permitem ao bibliotecário consultar e dar baixa. | RF-010, RF-011, RN-009, RN-011 |

Os casos de uso de solicitação foram representados como comunicação entre atores, conforme o fluxo do TP1. A biblioteca recusa a remoção de cadastros com vínculos e identifica a causa. ISBN, matrícula e patrimônio são únicos em suas respectivas coleções. Cancelar ou atender uma reserva encerra o registro e preserva seu histórico. O atendimento não abre empréstimo. A expiração automática está fora do escopo. [Casos de uso do TP1](diagramas/casos_de_uso.puml) · [Suposições pendentes](requisitos.md#11-suposições-e-pontos-pendentes-de-validação)
