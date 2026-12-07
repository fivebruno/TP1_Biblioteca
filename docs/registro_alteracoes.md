# Registro de alterações

## 06/12/2026

- Documentado o modelo com `Livro`, `Exemplar`, `Membro`, `Emprestimo`, `Reserva` e `Multa`, com suas associações e multiplicidades. [Modelagem](modelagem.md) · [Diagrama de classes](diagramas/classes.puml)
- Documentados os fluxos de empréstimo, devolução e reserva com diagramas de sequência e de comunicação. [Casos de uso e diagramas](modelagem.md#diagramas-por-caso-de-uso)
- Organizada no README a navegação entre requisitos, modelagem, diagramas e os projetos C#. [Estrutura do repositório](../README.md#estrutura-e-documentação)

### Decisões de modelagem aprovadas pelo estudante

- O estudante escolheu a classe `Biblioteca` para coordenar as operações e manter coleções privadas das seis entidades. A escolha reduz a quantidade de componentes e dá às regras de circulação uma fonte única para consultar o histórico. As entidades conservam seus comportamentos específicos. A própria operação administrativa deverá verificar a autorização antes de alterar registros.
- O estudante escolheu demonstrar herança e polimorfismo nos papéis de acesso. Membro e bibliotecário/administrador terão comportamentos de autorização próprios sob uma abstração comum. A entidade `Membro` representa o integrante da comunidade acadêmica. A classificação em `TipoMembro` preserva regras de circulação iguais para aluno, professor e funcionário.
- As duas decisões foram incorporadas à descrição textual da modelagem. A atualização dos sete diagramas e sua correspondência posterior com o código são etapas pendentes. [Decisões aprovadas para o TP2](modelagem.md#decisões-aprovadas-pelo-estudante-para-o-tp2)

### Revisão dos diagramas para validação

- O diagrama de classes passou a representar a coordenação por `Biblioteca`, suas seis coleções privadas e a hierarquia de papéis escolhida pelo estudante. Construtores, visibilidades, operações e retornos foram apresentados como propostas. A liberação administrativa do exemplar e a associação do papel de membro ao cadastro aguardam validação. [Histórico dos contratos agora aprovados](modelagem.md#contratos-aprovados)
- Os três pares de interação passaram a usar os mesmos participantes, mensagens e condições em cada cenário. A revisão incluiu a recusa de operações administrativas, a distinção entre encerrar o empréstimo e liberar o exemplar para uso e a exigência de pelo menos um exemplar emprestado para reservar a obra. [Diagramas por caso de uso](modelagem.md#diagramas-por-caso-de-uso)
- A matriz de cobertura inclui os 11 casos de uso do TP1. O relatório de rastreabilidade registra as diferenças entre o modelo proposto e os arquivos C# existentes. [Cobertura](modelagem.md#cobertura-dos-casos-de-uso-do-tp1) · [Rastreabilidade](rastreabilidade.md)
- Na verificação desta revisão, o PlantUML exportou os sete diagramas em PNG em diretório temporário. A comparação das duas notações conferiu participantes, emissores, destinatários, numeração, mensagens e condições de 19 mensagens de empréstimo, 16 de devolução e 10 de reserva.

### Aprovação dos contratos e extensão de UC-10

O estudante aprovou DateOnly, a disponibilidade calculada, as coleções privadas, os construtores internos e o retorno opcional da multa apenas em devoluções bem-sucedidas. Escolheu recusar remoções vinculadas e preservar reservas ativas, canceladas e atendidas. A UML passou a representar as transições administrativas, a identificação do membro no console e a preparação da multa antes do encerramento, para preservar o estado em caso de erro. [Contratos aprovados](modelagem.md#contratos-aprovados)

## 07/12/2026 — Implementação e verificação do TP2

- A implementação passou a usar as seis coleções privadas, as operações de circulação e a verificação polimórfica do papel. O estudante definiu as decisões de modelagem e os contratos. A implementação e a verificação receberam auxílio do Codex. [Modelo aprovado](modelagem.md)
- O executável passou a referenciar o domínio. O menu identifica membros por matrícula, solicita a diária e trata erros de entrada, autorização e circulação. O argumento `--tp1` abre o verificador anterior.
- As reservas permanecem disponíveis no histórico após cancelamento ou atendimento. As operações verificam o papel e os vínculos antes de alterar os registros. [Rastreabilidade](rastreabilidade.md)
- A compilação com o SDK 10.0.404 concluiu os projetos de domínio, console e testes com zero avisos e zero erros. Na primeira execução da bateria, falharam três verificações da saída redirecionada. Após explicitar UTF-8 no console e no executor de testes, passaram T01–T18, R01–R04, I01–I05 e C01–C02. A execução final confirmou 29/29.
- Foram exportados os sete PNGs dos diagramas TP2 e preparado o PDF de dez páginas com as figuras e a rastreabilidade. [PDF da modelagem e rastreabilidade](TP2_Modelagem_e_Rastreabilidade.pdf)

| Tarefa oficial | Situação técnica | Evidência |
|---|---|---|
| Modelo de classes | Atendida | Seis entidades, três enumerações, coordenadora e hierarquia de papéis. Os onze casos de uso estão mapeados. |
| Diagramas de sequência e comunicação | Atendida | Três pares relativos a UC-04, UC-06 e UC-07, com fontes PlantUML e imagens PNG. |
| Implementação com herança e polimorfismo | Atendida | O console usa o domínio. T13 e R03 exercitam as verificações polimórficas nas operações. |
| Tratamento de exceções | Atendida | T14 verifica a recuperação do console. I04 verifica o estado após datas e valores inválidos. |
| Arrays ou coleções | Atendida | Seis listas privadas em memória e consultas por cópias para leitura. |
| Validação modelo–código | Atendida | O relatório relaciona os tipos, atributos, construtores, operações, vínculos e ajustes. A conferência das declarações cobriu 13 tipos e 45 operações representadas no UML. |
