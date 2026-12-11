using System.Globalization;
using Biblioteca.Dominio.Entidades;
using Biblioteca.Dominio.Enumeracoes;
using Biblioteca.Dominio.Papeis;
using SistemaBiblioteca = Biblioteca.Dominio.Biblioteca;

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pt-BR");
Console.InputEncoding = new System.Text.UTF8Encoding(false);
Console.OutputEncoding = new System.Text.UTF8Encoding(false);

try
{
    if (args.Contains("--tp1"))
        VerificadorTp1.Executar();
    else
        Executar();
}
catch (EndOfStreamException)
{
    Console.WriteLine("Entrada encerrada.");
}

static void Executar()
{
    Console.WriteLine("Biblioteca universitária — TP2");
    decimal diaria;
    while (!decimal.TryParse(Linha("Valor diário da multa (R$)"), NumberStyles.AllowDecimalPoint,
               CultureInfo.CurrentCulture, out diaria) || diaria <= 0)
        Console.WriteLine("Informe um valor diário positivo, usando vírgula para os centavos.");

    var biblioteca = new SistemaBiblioteca(diaria);
    PapelAcesso? papel = null;
    while (true)
    {
        try
        {
            if (papel is null)
            {
                Console.WriteLine("Simulação de papel: 1 Bibliotecário | 2 Membro | 0 Sair");
                switch (Linha("Papel"))
                {
                    case "0": return;
                    case "1": papel = new PapelBibliotecario(); break;
                    case "2": papel = new PapelMembro(biblioteca.IdentificarMembro(Linha("Matrícula"))); break;
                    default: Console.WriteLine("Papel inválido."); break;
                }
                continue;
            }

            bool podeAdministrar = papel.PodeAdministrar();
            Console.WriteLine("1 Consultar acervo e disponibilidade | 2 Reservar livro");
            if (podeAdministrar)
            {
                Console.WriteLine("3 Processar empréstimo | 4 Processar devolução | 5 Acervo | 6 Membros | 7 Reservas | 8 Multas");
            }
            Console.WriteLine("9 Trocar papel | 0 Sair");
            if (!podeAdministrar)
            {
                Console.WriteLine("Para solicitar empréstimo ou devolução, apresente o exemplar ao bibliotecário.");
            }

            switch (Linha("Opção"))
            {
                case "0": return;
                case "1":
                    var livros = biblioteca.ConsultarAcervo();
                    if (livros.Count == 0)
                        Console.WriteLine("Nenhum livro cadastrado no acervo.");

                    foreach (var livro in livros)
                    {
                        Console.WriteLine($"{livro.Titulo} — {livro.Autor} ({livro.Isbn})");
                        var exemplares = biblioteca.ConsultarExemplares(livro);
                        if (exemplares.Count == 0)
                            Console.WriteLine("  Nenhum exemplar cadastrado para este livro.");

                        foreach (var exemplar in exemplares)
                        {
                            string disponibilidade = biblioteca.EstaDisponivel(exemplar) ? "disponível" : "indisponível";
                            Console.WriteLine($"  {exemplar.CodigoPatrimonio} — {exemplar.EstadoConservacao} — {disponibilidade}");
                        }
                    }
                    break;
                case "2":
                    if (papel is not PapelMembro leitor)
                        throw new InvalidOperationException("Selecione o papel de membro para reservar um livro.");
                    var reserva = biblioteca.RealizarReserva(leitor, LivroDoAcervo(biblioteca), Data("Data da reserva"));
                    Console.WriteLine($"Reserva registrada para {reserva.Membro.Nome}: {reserva.Livro.Titulo}.");
                    break;
                case "3" when !podeAdministrar:
                    Console.WriteLine("Somente o bibliotecário pode processar empréstimos. Use 9 Trocar papel.");
                    break;
                case "3":
                    Membro membro;
                    try
                    {
                        membro = biblioteca.IdentificarMembro(Linha("Matrícula"));
                    }
                    catch (InvalidOperationException erro)
                    {
                        Console.WriteLine($"{erro.Message} Confira a matrícula ou use 6 Membros > 2 Cadastrar.");
                        break;
                    }

                    var emprestimo = biblioteca.ProcessarEmprestimo(papel, membro, ExemplarDoAcervo(biblioteca), Data("Data de retirada"));
                    Console.WriteLine($"Empréstimo registrado. Prazo: {emprestimo.PrazoDevolucao:dd/MM/yyyy}.");
                    break;
                case "4":
                    var multa = biblioteca.ProcessarDevolucao(papel, ExemplarDoAcervo(biblioteca), Data("Data de devolução"));
                    Console.WriteLine(multa is null ? "Devolução registrada sem multa." : $"Devolução registrada. Multa: {multa.Valor:C}.");
                    break;
                case "5": GerenciarAcervo(biblioteca, papel); break;
                case "6": GerenciarMembros(biblioteca, papel); break;
                case "7": GerenciarReservas(biblioteca, papel); break;
                case "8": GerenciarMultas(biblioteca, papel); break;
                case "9": papel = null; break;
                default: Console.WriteLine("Opção inválida."); break;
            }
        }
        catch (ArgumentException erro) { Console.WriteLine($"Dados inválidos. {erro.Message}"); }
        catch (InvalidOperationException erro) { Console.WriteLine(erro.Message); }
        catch (UnauthorizedAccessException erro) { Console.WriteLine(erro.Message); }
        catch (OverflowException) { Console.WriteLine("O valor excede o limite numérico da operação."); }
    }
}

static void GerenciarAcervo(SistemaBiblioteca biblioteca, PapelAcesso papel)
{
    Console.WriteLine("1 Cadastrar livro | 2 Atualizar livro | 3 Remover livro | 4 Cadastrar exemplar | 5 Atualizar exemplar | 6 Remover exemplar");
    switch (Linha("Operação"))
    {
        case "1":
            biblioteca.CadastrarLivro(papel, new Livro(Linha("Título"), Linha("Autor"), Linha("ISBN")));
            Console.WriteLine("Livro cadastrado. Para adicionar um exemplar, use 5 Acervo > 4 Cadastrar exemplar.");
            return;
        case "2":
            biblioteca.AtualizarLivro(papel, LivroDoAcervo(biblioteca), Linha("Título"), Linha("Autor"), Linha("ISBN"));
            break;
        case "3": biblioteca.RemoverLivro(papel, LivroDoAcervo(biblioteca)); break;
        case "4":
            var exemplar = new Exemplar(Linha("Patrimônio"), LivroDoAcervo(biblioteca), EscolherEnum<EstadoConservacao>(), Sim("Liberado para uso"));
            biblioteca.CadastrarExemplar(papel, exemplar);
            break;
        case "5":
            biblioteca.AtualizarExemplar(papel, ExemplarDoAcervo(biblioteca), EscolherEnum<EstadoConservacao>(), Sim("Liberado para uso"));
            break;
        case "6": biblioteca.RemoverExemplar(papel, ExemplarDoAcervo(biblioteca)); break;
        default: Console.WriteLine("Operação inválida."); return;
    }
    Console.WriteLine("Acervo atualizado.");
}

static void GerenciarMembros(SistemaBiblioteca biblioteca, PapelAcesso papel)
{
    Console.WriteLine("1 Consultar | 2 Cadastrar | 3 Atualizar | 4 Remover");
    switch (Linha("Operação"))
    {
        case "1":
            Listar(biblioteca.ConsultarMembros(papel), m => $"{m.Matricula} — {m.Nome} — {m.Tipo} — cadastro {(m.CadastroValido ? "válido" : "inválido")}");
            return;
        case "2":
            biblioteca.CadastrarMembro(papel, new Membro(Linha("Nome"), Linha("Matrícula"), EscolherEnum<TipoMembro>(), Sim("Cadastro válido")));
            break;
        case "3":
            biblioteca.AtualizarMembro(papel, biblioteca.IdentificarMembro(Linha("Matrícula")), Linha("Nome"), EscolherEnum<TipoMembro>(), Sim("Cadastro válido"));
            break;
        case "4": biblioteca.RemoverMembro(papel, biblioteca.IdentificarMembro(Linha("Matrícula"))); break;
        default: Console.WriteLine("Operação inválida."); return;
    }
    Console.WriteLine("Cadastro atualizado.");
}

static void GerenciarReservas(SistemaBiblioteca biblioteca, PapelAcesso papel)
{
    var reservas = biblioteca.ConsultarReservas(papel);
    if (Listar(reservas, r => $"{r.Livro.Titulo} — {r.Membro.Matricula} — {r.DataReserva:dd/MM/yyyy} — {r.Situacao}").Count == 0)
        return;

    switch (Linha("1 Cancelar | 2 Atender | 0 Voltar"))
    {
        case "0": return;
        case "1": biblioteca.CancelarReserva(papel, Selecionar(reservas)); break;
        case "2": biblioteca.AtenderReserva(papel, Selecionar(reservas)); break;
        default: Console.WriteLine("Operação inválida."); return;
    }
    Console.WriteLine("Reserva atualizada.");
}

static void GerenciarMultas(SistemaBiblioteca biblioteca, PapelAcesso papel)
{
    var multas = biblioteca.ConsultarMultas(papel);
    if (Listar(multas, m => $"{m.Membro.Matricula} — {m.Emprestimo.Exemplar.CodigoPatrimonio} — {m.Valor:C} — {(m.Paga ? "paga" : "pendente")}").Count > 0
        && Sim("Registrar pagamento"))
    {
        biblioteca.RegistrarPagamento(papel, Selecionar(multas));
        Console.WriteLine("Pagamento registrado.");
    }
}

static Livro LivroDoAcervo(SistemaBiblioteca biblioteca)
{
    var livros = biblioteca.ConsultarAcervo();
    if (livros.Count == 0)
        throw new InvalidOperationException("Nenhum livro cadastrado no acervo.");

    return Selecionar(Listar(livros, l => $"{l.Titulo} ({l.Isbn})"), "Número do livro");
}

static Exemplar ExemplarDoAcervo(SistemaBiblioteca biblioteca)
{
    var exemplares = biblioteca.ConsultarExemplares(LivroDoAcervo(biblioteca));
    if (exemplares.Count == 0)
        throw new InvalidOperationException("Nenhum exemplar cadastrado para este livro. Use 5 Acervo > 4 Cadastrar exemplar.");

    return Selecionar(Listar(exemplares, e => e.CodigoPatrimonio), "Número do exemplar");
}

static IReadOnlyList<T> Listar<T>(IReadOnlyList<T> itens, Func<T, string> descrever)
{
    if (itens.Count == 0)
        Console.WriteLine("Nenhum registro.");
    for (int i = 0; i < itens.Count; i++)
        Console.WriteLine($"{i + 1}. {descrever(itens[i])}");
    return itens;
}

static T Selecionar<T>(IReadOnlyList<T> itens, string campo = "Número do item")
{
    if (itens.Count == 0)
        throw new InvalidOperationException("Não há itens para selecionar.");
    if (!int.TryParse(Linha(campo), out int indice) || indice < 1 || indice > itens.Count)
        throw new ArgumentException("Seleção inválida.");
    return itens[indice - 1];
}

static T EscolherEnum<T>() where T : struct, Enum =>
    Selecionar(Listar(Enum.GetValues<T>(), valor => valor.ToString()));

static DateOnly Data(string campo) =>
    DateOnly.TryParseExact(Linha(campo + " (dd/mm/aaaa)"), "dd/MM/yyyy", CultureInfo.CurrentCulture,
        DateTimeStyles.None, out var data) ? data : throw new ArgumentException("Data inválida.");

static bool Sim(string campo) => Linha(campo + " (S/N)").ToUpperInvariant() switch
{
    "S" => true,
    "N" => false,
    _ => throw new ArgumentException("Responda S ou N.")
};

static string Linha(string campo)
{
    Console.Write(campo + ": ");
    return Console.ReadLine()?.Trim() ?? throw new EndOfStreamException();
}
