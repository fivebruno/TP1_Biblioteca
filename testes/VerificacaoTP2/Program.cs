using System.Diagnostics;
using Biblioteca.Dominio.Entidades;
using Biblioteca.Dominio.Enumeracoes;
using Biblioteca.Dominio.Papeis;
using SistemaBiblioteca = Biblioteca.Dominio.Biblioteca;

int falhas = 0;
int total = 0;

Caso("T01", c => Verificar(c.Emprestar().Ativo && !c.Bib.EstaDisponivel(c.Exemplar)));
Caso("T02", c =>
{
    c.InvalidarCadastro();
    Rejeita<InvalidOperationException>(() => c.Emprestar());
    Verificar(c.Bib.EstaDisponivel(c.Exemplar));
});
Caso("T03", c =>
{
    c.EmprestarTres();
    Rejeita<InvalidOperationException>(() => c.Emprestar(c.NovoExemplar("P4")));
});
Caso("T04", c =>
{
    c.Emprestar();
    var outro = new Membro("Outro", "M2", TipoMembro.Professor, true);
    c.Bib.CadastrarMembro(c.Admin, outro);
    Rejeita<InvalidOperationException>(() => c.Bib.ProcessarEmprestimo(c.Admin, outro, c.Exemplar, c.Data));
});
Caso("T05", c =>
{
    c.Danificar();
    Rejeita<InvalidOperationException>(() => c.Emprestar());
});
Caso("T06", c => Verificar(c.Emprestar().PrazoDevolucao == c.Data.AddDays(14)));
Caso("T07", c =>
{
    var e = c.Emprestar();
    Verificar(c.Devolver(14) is null && !e.Ativo && e.DataDevolucao == e.PrazoDevolucao);
    Verificar(c.Bib.ConsultarMultas(c.Admin).Count == 0 && c.Bib.EstaDisponivel(c.Exemplar));
});
Caso("T08", c =>
{
    var e = c.Emprestar();
    var multa = c.Devolver(17);
    Verificar(e.DiasDeAtraso == 3 && multa is { Valor: 7.50m, Paga: false });
    Verificar(multa!.Membro == c.Membro && multa.Emprestimo == e);
});
Caso("T09", c =>
{
    var e = c.Emprestar();
    c.Devolver(5);
    Rejeita<InvalidOperationException>(() => c.Devolver(8));
    Verificar(e.DataDevolucao == c.Data.AddDays(5));
});
Caso("T10", c =>
{
    c.Emprestar();
    var livre = c.NovoExemplar("P2");
    var reserva = c.Reservar();
    Verificar(c.Bib.EstaDisponivel(livre) && reserva.Livro == c.Livro && reserva.Membro == c.Membro);
});
Caso("T11", c => Rejeita<InvalidOperationException>(() => c.Reservar()));
Caso("T12", c =>
{
    c.Emprestar();
    c.InvalidarCadastro();
    Rejeita<InvalidOperationException>(() => c.Reservar());
    Verificar(c.Bib.ConsultarReservas(c.Admin).Count == 0);
});
Caso("T13", c =>
{
    PapelAcesso papel = c.Leitor;
    Verificar(!papel.PodeAdministrar() && c.Admin.PodeAdministrar());
    Rejeita<UnauthorizedAccessException>(() => c.Bib.ProcessarEmprestimo(papel, c.Membro, c.Exemplar, c.Data));
    Verificar(c.Bib.EstaDisponivel(c.Exemplar));
});
Caso("T14", _ =>
{
    string saida = RodarConsole(["abc", "2,50", "x", "1", "opção-inválida", "1", "0"]);
    Verificar(saida.Contains("valor diário positivo") && saida.Contains("Papel inválido")
        && saida.Contains("Opção inválida") && saida.Contains("Nenhum livro cadastrado no acervo."));
});
Caso("T15", c =>
{
    c.EmprestarTres();
    c.Devolver(2);
    Verificar(c.Emprestar(c.NovoExemplar("P4")).Ativo);
});
Caso("T16", c =>
{
    c.Emprestar();
    c.Danificar();
    c.Devolver(2);
    Verificar(!c.Bib.EstaDisponivel(c.Exemplar));
    Rejeita<InvalidOperationException>(() => c.Emprestar());
});
Caso("T17", c =>
{
    var vazio = new Livro("Outra obra", "Autor", "ISBN-2");
    c.Bib.CadastrarLivro(c.Admin, vazio);
    Rejeita<InvalidOperationException>(() => c.Bib.RealizarReserva(c.Leitor, vazio, c.Data));
});
Caso("T18", c =>
{
    c.Emprestar();
    var primeira = c.Devolver(17);
    Rejeita<InvalidOperationException>(() => c.Devolver(18));
    Verificar(c.Bib.ConsultarMultas(c.Admin).Single() == primeira && primeira is not null);
});

Caso("R01", c =>
{
    c.Emprestar();
    var r = c.Reservar();
    Verificar(r.Situacao == SituacaoReserva.Ativa);
    c.Bib.CancelarReserva(c.Admin, r);
    Verificar(c.Bib.ConsultarReservas(c.Admin).Single().Situacao == SituacaoReserva.Cancelada);
    Rejeita<InvalidOperationException>(() => c.Bib.AtenderReserva(c.Admin, r));
    Rejeita<InvalidOperationException>(() => c.Bib.CancelarReserva(c.Admin, r));
});
Caso("R02", c =>
{
    c.Emprestar();
    var r = c.Reservar();
    c.Devolver(1);
    c.Bib.AtenderReserva(c.Admin, r);
    Verificar(c.Bib.EstaDisponivel(c.Exemplar) && c.Bib.ConsultarReservas(c.Admin).Single().Situacao == SituacaoReserva.Atendida);
    Rejeita<InvalidOperationException>(() => c.Bib.CancelarReserva(c.Admin, r));
    Rejeita<InvalidOperationException>(() => c.Bib.AtenderReserva(c.Admin, r));
});
Caso("R03", c =>
{
    c.Emprestar();
    var r = c.Reservar();
    Rejeita<UnauthorizedAccessException>(() => c.Bib.ConsultarReservas(c.Leitor));
    Rejeita<UnauthorizedAccessException>(() => c.Bib.CancelarReserva(c.Leitor, r));
    Rejeita<UnauthorizedAccessException>(() => c.Bib.AtenderReserva(c.Leitor, r));
    Verificar(r.Situacao == SituacaoReserva.Ativa);
});
Caso("R04", c =>
{
    c.Emprestar();
    var outra = new Cenario();
    outra.Emprestar();
    var r = outra.Reservar();
    Rejeita<InvalidOperationException>(() => c.Bib.CancelarReserva(c.Admin, r));
    Rejeita<InvalidOperationException>(() => c.Bib.AtenderReserva(c.Admin, r));
    Verificar(r.Situacao == SituacaoReserva.Ativa);
});

Caso("I01", c =>
{
    Rejeita<InvalidOperationException>(() => c.Bib.CadastrarLivro(c.Admin, new Livro("Outro", "Autor", " isbn-1 ")));
    Rejeita<InvalidOperationException>(() => c.Bib.CadastrarLivro(c.Admin, new Livro("Outro", "Autor", "ISBN1")));
    Rejeita<InvalidOperationException>(() => c.NovoExemplar("p1"));
    Rejeita<InvalidOperationException>(() => c.Bib.CadastrarMembro(c.Admin, new Membro("Outro", "m1", TipoMembro.Funcionario, true)));
    var outro = new Livro("Outro", "Autor", "ISBN-2");
    c.Bib.CadastrarLivro(c.Admin, outro);
    Rejeita<InvalidOperationException>(() => c.Bib.AtualizarLivro(c.Admin, outro, "Novo", "Autor", "ISBN-1"));
    Verificar(outro.Isbn == "ISBN-2" && outro.Titulo == "Outro");
});
Caso("I02", c =>
{
    var outra = new Cenario();
    Rejeita<InvalidOperationException>(() => c.Bib.ProcessarEmprestimo(c.Admin, outra.Membro, c.Exemplar, c.Data));
    Rejeita<InvalidOperationException>(() => c.Emprestar(outra.Exemplar));
    Rejeita<InvalidOperationException>(() => c.Bib.RealizarReserva(outra.Leitor, c.Livro, c.Data));
    Rejeita<InvalidOperationException>(() => c.Bib.CadastrarExemplar(c.Admin, outra.Exemplar));
});
Caso("I03", c =>
{
    c.Emprestar();
    c.Reservar();
    var multa = c.Devolver(17)!;
    Rejeita<InvalidOperationException>(() => c.Bib.RemoverMembro(c.Admin, c.Membro));
    Rejeita<InvalidOperationException>(() => c.Bib.RemoverExemplar(c.Admin, c.Exemplar));
    Rejeita<InvalidOperationException>(() => c.Bib.RemoverLivro(c.Admin, c.Livro));
    Rejeita<UnauthorizedAccessException>(() => c.Bib.RegistrarPagamento(c.Leitor, multa));
    Verificar(!multa.Paga);
    c.Bib.RegistrarPagamento(c.Admin, multa);
    Verificar(multa.Paga);
});
Caso("I04", _ =>
{
    var c = new Cenario(decimal.MaxValue);
    var e = c.Emprestar();
    Rejeita<OverflowException>(() => c.Devolver(17));
    Rejeita<ArgumentOutOfRangeException>(() => c.Devolver(-1));
    Verificar(e.Ativo && e.DataDevolucao is null && c.Bib.ConsultarMultas(c.Admin).Count == 0);
    Verificar(c.Devolver(14) is null && !e.Ativo);
});
Caso("I05", c =>
{
    c.Bib.AtualizarExemplar(c.Admin, c.Exemplar, EstadoConservacao.Adequado, false);
    Rejeita<InvalidOperationException>(() => c.Emprestar());
    c.Bib.AtualizarExemplar(c.Admin, c.Exemplar, EstadoConservacao.Adequado, true);
    Verificar(c.Bib.EstaDisponivel(c.Exemplar));
    c.Bib.RemoverExemplar(c.Admin, c.Exemplar);
    c.Bib.RemoverLivro(c.Admin, c.Livro);
    c.Bib.RemoverMembro(c.Admin, c.Membro);
    Verificar(c.Bib.ConsultarAcervo().Count == 0 && c.Bib.ConsultarMembros(c.Admin).Count == 0);
});

Caso("C01", _ =>
{
    string saida = RodarConsole([
        "2,50", "1",
        "5", "1", "Algoritmos", "Autor", "ISBN-1",
        "5", "4", "P1", "1", "1", "S",
        "6", "2", "Ana", "M1", "1", "S",
        "3", "M1", "1", "1", "01/12/2026",
        "9", "2", "M1", "2", "1", "02/12/2026",
        "9", "1", "7", "2", "1",
        "4", "1", "1", "18/12/2026", "8", "S", "1", "0"
    ]);
    foreach (var esperado in new[] { "15/12/2026", "Reserva registrada para Ana", "Reserva atualizada",
                 "Devolução registrada. Multa:", "7,50", "Pagamento registrado." })
        Verificar(saida.Contains(esperado));
});
Caso("C02", _ => Verificar(RodarConsole(["0", "S", "S", "S", "N"], "--tp1").Contains("Empréstimo permitido")));
Caso("C03", _ =>
{
    string saida = RodarConsole([
        "2,00", "1",
        "3", "136",
        "6", "2", "Ana", "1", "1", "S",
        "3", "1",
        "5", "1", "pp", "sl", "9788535932560",
        "9", "2", "1", "1", "3", "2", "1", "11/12/2026",
        "9", "1", "3", "1", "1",
        "5", "4", "P1", "1", "1", "S",
        "1", "3", "1", "1", "1", "11/12/2026", "1", "0"
    ]);

    foreach (var esperado in new[]
    {
        "Matrícula não cadastrada. Confira a matrícula ou use 6 Membros > 2 Cadastrar.",
        "Nenhum livro cadastrado no acervo.",
        "Livro cadastrado. Para adicionar um exemplar, use 5 Acervo > 4 Cadastrar exemplar.",
        "  Nenhum exemplar cadastrado para este livro.",
        "Somente o bibliotecário pode processar empréstimos. Use 9 Trocar papel.",
        "A reserva exige ao menos um exemplar do livro emprestado.",
        "Nenhum exemplar cadastrado para este livro. Use 5 Acervo > 4 Cadastrar exemplar.",
        "P1 — Adequado — disponível",
        "Empréstimo registrado. Prazo: 25/12/2026.",
        "P1 — Adequado — indisponível"
    })
        Verificar(saida.Contains(esperado));
});

Console.WriteLine($"{total - falhas}/{total} cenários aprovados.");
return falhas == 0 ? 0 : 1;

void Caso(string id, Action<Cenario> testar)
{
    total++;
    try
    {
        testar(new Cenario());
        Console.WriteLine($"{id} OK");
    }
    catch (Exception erro)
    {
        falhas++;
        Console.Error.WriteLine($"{id} FALHOU — {erro}");
    }
}

static void Verificar(bool condicao)
{
    if (!condicao) throw new InvalidOperationException("Resultado diferente do esperado.");
}

static void Rejeita<T>(Action acao) where T : Exception
{
    try { acao(); }
    catch (T) { return; }
    throw new InvalidOperationException($"Esperada a exceção {typeof(T).Name}.");
}

static string RodarConsole(string[] entradas, string? argumento = null)
{
    var inicio = new ProcessStartInfo("dotnet")
    {
        RedirectStandardInput = true,
        RedirectStandardOutput = true,
        StandardInputEncoding = new System.Text.UTF8Encoding(false),
        StandardOutputEncoding = System.Text.Encoding.UTF8,
        UseShellExecute = false,
        CreateNoWindow = true
    };
    inicio.ArgumentList.Add(Path.Combine(AppContext.BaseDirectory, "BibliotecaStandaloneTP1.dll"));
    if (argumento is not null) inicio.ArgumentList.Add(argumento);
    using var processo = Process.Start(inicio) ?? throw new InvalidOperationException("Falha ao iniciar o console.");
    var saida = processo.StandardOutput.ReadToEndAsync();
    foreach (var entrada in entradas) processo.StandardInput.WriteLine(entrada);
    processo.StandardInput.Close();
    if (!processo.WaitForExit(15000))
    {
        processo.Kill(entireProcessTree: true);
        throw new TimeoutException("O console não encerrou.");
    }
    Verificar(processo.ExitCode == 0);
    return saida.GetAwaiter().GetResult();
}

internal sealed class Cenario
{
    public SistemaBiblioteca Bib { get; }
    public PapelAcesso Admin { get; } = new PapelBibliotecario();
    public Membro Membro { get; } = new("Ana", "M1", TipoMembro.Aluno, true);
    public PapelMembro Leitor => new(Membro);
    public Livro Livro { get; } = new("Algoritmos", "Autor", "ISBN-1");
    public Exemplar Exemplar { get; }
    public DateOnly Data { get; } = new(2026, 12, 27);

    public Cenario(decimal diaria = 2.50m)
    {
        Bib = new SistemaBiblioteca(diaria);
        Bib.CadastrarLivro(Admin, Livro);
        Bib.CadastrarMembro(Admin, Membro);
        Exemplar = NovoExemplar("P1");
    }

    public Exemplar NovoExemplar(string patrimonio)
    {
        var exemplar = new Exemplar(patrimonio, Livro, EstadoConservacao.Adequado, true);
        Bib.CadastrarExemplar(Admin, exemplar);
        return exemplar;
    }

    public Emprestimo Emprestar(Exemplar? exemplar = null) => Bib.ProcessarEmprestimo(Admin, Membro, exemplar ?? Exemplar, Data);
    public Reserva Reservar() => Bib.RealizarReserva(Leitor, Livro, Data);
    public Multa? Devolver(int dias) => Bib.ProcessarDevolucao(Admin, Exemplar, Data.AddDays(dias));
    public void Danificar() => Bib.AtualizarExemplar(Admin, Exemplar, EstadoConservacao.Inadequado, true);
    public void InvalidarCadastro() => Bib.AtualizarMembro(Admin, Membro, Membro.Nome, Membro.Tipo, false);

    public void EmprestarTres()
    {
        Emprestar();
        Emprestar(NovoExemplar("P2"));
        Emprestar(NovoExemplar("P3"));
    }
}
