# TP2 — Rastreabilidade entre modelo e código

O modelo aprovado pelo estudante define seis entidades, a coordenadora `Biblioteca`, dois papéis derivados de uma abstração comum e três enumerações. O diagrama de classes, os três pares de interações e a matriz dos onze casos de uso estão na documentação da modelagem. [Modelo de classes](diagramas/classes.puml) · [Casos de uso e contratos](modelagem.md)

## Correspondência por tipo

| Tipo e implementação | Atributos, construtor e relações | Operações e decisão aplicada |
|---|---|---|
| [Biblioteca](../src/Biblioteca.Dominio/Biblioteca.cs) | O construtor recebe a diária positiva. Seis listas privadas guardam livros, exemplares, membros, empréstimos, reservas e multas. | Consulta acervo e disponibilidade, identifica membros, mantém cadastros, processa empréstimo e devolução, registra reserva, consulta/cancela/atende reservas e controla o pagamento de multas. As operações administrativas consultam o papel. |
| [PapelAcesso](../src/Biblioteca.Dominio/Papeis/PapelAcesso.cs) | Classe abstrata com construção restrita às especializações do domínio. | Declara `PodeAdministrar()`. A coordenadora usa esse contrato nas operações administrativas. |
| [PapelMembro](../src/Biblioteca.Dominio/Papeis/PapelMembro.cs) | O construtor requer um membro identificado. A propriedade `Membro` distingue o cadastro da autorização de acesso. | Especializa o papel e responde falso à consulta administrativa. Em UC-07 fornece o membro que recebe a reserva. |
| [PapelBibliotecario](../src/Biblioteca.Dominio/Papeis/PapelBibliotecario.cs) | Papel concreto com construtor público sem parâmetros. | Sobrescreve a mesma consulta e responde verdadeiro. |
| [Livro](../src/Biblioteca.Dominio/Entidades/Livro.cs) | Título, autor e ISBN validados pelo construtor. Uma obra pode ter vários exemplares e reservas. | `AtualizarDados` é interno. A coordenadora verifica autorização e unicidade do ISBN antes da atualização. |
| [Exemplar](../src/Biblioteca.Dominio/Entidades/Exemplar.cs) | O construtor vincula patrimônio, livro, conservação e liberação administrativa. | `AtualizarCondicao` é interno. `Biblioteca.EstaDisponivel` usa conservação, liberação e empréstimo ativo. |
| [Membro](../src/Biblioteca.Dominio/Entidades/Membro.cs) | O construtor recebe nome, matrícula, tipo e validade. Empréstimos e reservas mantêm o vínculo ao membro. | `AtualizarCadastro` é interno. A coordenadora conta apenas os empréstimos ativos para aplicar o limite de três. |
| [Emprestimo](../src/Biblioteca.Dominio/Entidades/Emprestimo.cs) | Construtor interno com membro, exemplar e data de retirada. Define o prazo de 14 dias. A data de devolução opcional determina o estado ativo. | `CalcularDiasDeAtraso` valida a data efetiva. `RegistrarDevolucao` encerra o empréstimo. O histórico preserva exemplares e membros mesmo após o encerramento. |
| [Reserva](../src/Biblioteca.Dominio/Entidades/Reserva.cs) | Construtor interno com livro, membro e data. A situação inicial é Ativa. | As operações internas `Cancelar` e `Atender` encerram uma reserva ativa. O registro fica disponível na consulta administrativa. |
| [Multa](../src/Biblioteca.Dominio/Entidades/Multa.cs) | Construtor interno com empréstimo, dias de atraso e diária. O valor é decimal e o responsável é obtido pelo empréstimo. | A multa é preparada antes do encerramento. A coordenadora controla a geração única e chama a baixa interna `RegistrarPagamento`. |
| [TipoMembro](../src/Biblioteca.Dominio/Enumeracoes/TipoMembro.cs) | Aluno, Professor e Funcionario. | Classificação usada em `Membro`. As três categorias seguem as mesmas regras de circulação. |
| [EstadoConservacao](../src/Biblioteca.Dominio/Enumeracoes/EstadoConservacao.cs) | Adequado e Inadequado. | Tipo do estado do exemplar. Participa da consulta de disponibilidade. |
| [SituacaoReserva](../src/Biblioteca.Dominio/Enumeracoes/SituacaoReserva.cs) | Ativa, Cancelada e Atendida. | Registra as transições aprovadas para UC-10. |

## Divergências da revisão e situação atual

- Os antigos controles e registros dos diagramas de interação foram concentrados em `Biblioteca`. A implementação mantém uma fonte de histórico e devolve cópias das coleções nas consultas.
- A primeira versão usava uma propriedade de disponibilidade com escrita pública. O modelo e o código atuais guardam a liberação administrativa e calculam a disponibilidade para cada exemplar.
- A devolução inicialmente preparava a multa após alterar o empréstimo. O modelo final antecipa a validação da data e o cálculo do valor. O código também reserva espaço na lista de multas antes de registrar a devolução. O cenário I04 verifica o estado após erro de data e estouro de valor.
- O executável agora referencia o domínio. A seleção do papel simula a autorização acadêmica no console e o verificador histórico continua acessível pelo argumento `--tp1`. [Projeto executável](../src/BibliotecaStandaloneTP1/BibliotecaStandaloneTP1.csproj)
- A conferência dos contratos públicos e internos do domínio encontrou correspondência com o UML. O bloqueio de sincronização, as rotinas privadas de validação e a apresentação no console são detalhes da implementação.

## Evidência da execução em 11/12/2026

| Cenários | Verificação | Resultado observado |
|---|---|---|
| T01–T06 | Empréstimo válido, cadastro inválido, limite de três, exemplar emprestado, dano e prazo de 14 dias. | 6 aprovados |
| T07–T12 | Devolução no prazo, atraso de três dias, devolução duplicada, reserva com disponibilidade mista, sem empréstimo ou com cadastro inválido. | 6 aprovados |
| T13–T18 | Recusa por papel, recuperação do console após entrada inválida, nova vaga após devolução, dano na devolução, livro sem exemplares e multa duplicada. | 6 aprovados |
| R01–R04 | Cancelamento, atendimento sem abrir empréstimo, recusa de novas transições, autorização e reserva de outra biblioteca. | 4 aprovados |
| I01–I05 | Unicidade, cadastros externos, histórico protegido, pagamento, falhas na devolução, regularização e remoção de cadastros livres. | 5 aprovados |
| C01–C03 | Fluxo completo com troca de papel, execução do verificador TP1 e orientações do console sobre matrícula, acervo, exemplares e permissões de empréstimo. | 3 aprovados |

A bateria confirmou **30/30 cenários aprovados**.

Os testes usam R$ 2,50 como dado de exemplo. No caso T08, três dias de atraso produziram uma multa de R$ 7,50. A aplicação pede a diária a cada inicialização. O comando para repetir a bateria na raiz é `dotnet run --project testes/VerificacaoTP2`. [Cenários executáveis](../testes/VerificacaoTP2/Program.cs)

[Vídeo Demonstrativo - TP2_PB_Back_End](https://www.loom.com/share/f978ed1993c64bcab4a7842af3afe994)
