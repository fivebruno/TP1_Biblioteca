using Biblioteca.Dominio.Entidades;
using Biblioteca.Dominio.Enumeracoes;
using Biblioteca.Dominio.Papeis;

namespace Biblioteca.Dominio;

public sealed class Biblioteca
{
    private readonly List<Livro> livros = [];
    private readonly List<Exemplar> exemplares = [];
    private readonly List<Membro> membros = [];
    private readonly List<Emprestimo> emprestimos = [];
    private readonly List<Reserva> reservas = [];
    private readonly List<Multa> multas = [];
    private readonly Lock sincronizacao = new();
    private readonly decimal valorDiarioMulta;

    public Biblioteca(decimal valorDiarioMulta)
    {
        if (valorDiarioMulta <= 0)
            throw new ArgumentOutOfRangeException(nameof(valorDiarioMulta), "Informe uma diária positiva.");
        this.valorDiarioMulta = valorDiarioMulta;
    }

    private static void ExigirAdministracao(PapelAcesso papel)
    {
        ArgumentNullException.ThrowIfNull(papel);
        if (!papel.PodeAdministrar())
            throw new UnauthorizedAccessException("Operação exclusiva do bibliotecário/administrador.");
    }

    private static void ExigirCadastro<T>(List<T> registros, T registro) where T : class
    {
        ArgumentNullException.ThrowIfNull(registro);
        if (!registros.Contains(registro))
            throw new InvalidOperationException($"Registro de {typeof(T).Name} ausente nesta biblioteca.");
    }

    private static bool MesmoIdentificador(string a, string b) =>
        string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);

    private static string ChaveIsbn(string isbn) => isbn.Replace("-", "").Replace(" ", "").Trim();

    private int ContarEmprestimosAtivos(Membro membro) =>
        emprestimos.Count(e => e.Membro == membro && e.Ativo);

    private Emprestimo? BuscarEmprestimoAtivo(Exemplar exemplar) =>
        emprestimos.Find(e => e.Exemplar == exemplar && e.Ativo);

    private bool TemExemplarEmprestado(Livro livro) =>
        emprestimos.Any(e => e.Exemplar.Livro == livro && e.Ativo);

    public IReadOnlyList<Livro> ConsultarAcervo()
    {
        lock (sincronizacao)
        {
            return livros.ToArray();
        }
    }

    public IReadOnlyList<Exemplar> ConsultarExemplares(Livro livro)
    {
        lock (sincronizacao)
        {
            ExigirCadastro(livros, livro);
            return exemplares.Where(e => e.Livro == livro).ToArray();
        }
    }

    public bool EstaDisponivel(Exemplar exemplar)
    {
        lock (sincronizacao)
        {
            ExigirCadastro(exemplares, exemplar);
            return exemplar.LiberadoParaUso && exemplar.EstadoConservacao == EstadoConservacao.Adequado
                && BuscarEmprestimoAtivo(exemplar) is null;
        }
    }

    public Membro IdentificarMembro(string matricula)
    {
        lock (sincronizacao)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(matricula);
            return membros.Find(m => MesmoIdentificador(m.Matricula, matricula))
                ?? throw new InvalidOperationException("Matrícula não cadastrada.");
        }
    }

    public Emprestimo ProcessarEmprestimo(PapelAcesso papel, Membro membro, Exemplar exemplar, DateOnly dataRetirada)
    {
        ExigirAdministracao(papel);
        lock (sincronizacao)
        {
            ExigirCadastro(membros, membro);
            if (!membro.CadastroValido)
                throw new InvalidOperationException("O cadastro do membro é inválido.");
            if (ContarEmprestimosAtivos(membro) >= 3)
                throw new InvalidOperationException("O membro já possui três empréstimos ativos.");
            if (!EstaDisponivel(exemplar))
                throw new InvalidOperationException("Exemplar indisponível para empréstimo.");

            var emprestimo = new Emprestimo(membro, exemplar, dataRetirada);
            emprestimos.Add(emprestimo);
            return emprestimo;
        }
    }

    public Multa? ProcessarDevolucao(PapelAcesso papel, Exemplar exemplar, DateOnly dataDevolucao)
    {
        ExigirAdministracao(papel);
        lock (sincronizacao)
        {
            ExigirCadastro(exemplares, exemplar);
            var emprestimo = BuscarEmprestimoAtivo(exemplar)
                ?? throw new InvalidOperationException("O exemplar não possui empréstimo ativo.");
            int diasAtraso = emprestimo.CalcularDiasDeAtraso(dataDevolucao);
            Multa? multa = null;
            if (diasAtraso > 0)
            {
                multa = new Multa(emprestimo, diasAtraso, valorDiarioMulta);
                // Reserva espaço antes de encerrar para que a inclusão não exija nova alocação.
                multas.EnsureCapacity(checked(multas.Count + 1));
            }

            emprestimo.RegistrarDevolucao(dataDevolucao);
            if (multa is not null)
                multas.Add(multa);
            return multa;
        }
    }

    public Reserva RealizarReserva(PapelMembro papel, Livro livro, DateOnly dataReserva)
    {
        lock (sincronizacao)
        {
            ArgumentNullException.ThrowIfNull(papel);
            ExigirCadastro(membros, papel.Membro);
            ExigirCadastro(livros, livro);
            if (!papel.Membro.CadastroValido)
                throw new InvalidOperationException("O cadastro do membro é inválido.");
            if (!TemExemplarEmprestado(livro))
                throw new InvalidOperationException("A reserva exige ao menos um exemplar do livro emprestado.");

            var reserva = new Reserva(livro, papel.Membro, dataReserva);
            reservas.Add(reserva);
            return reserva;
        }
    }

    public void CadastrarLivro(PapelAcesso papel, Livro livro)
    {
        ExigirAdministracao(papel);
        lock (sincronizacao)
        {
            ArgumentNullException.ThrowIfNull(livro);
            if (livros.Any(l => MesmoIdentificador(ChaveIsbn(l.Isbn), ChaveIsbn(livro.Isbn))))
                throw new InvalidOperationException("ISBN já cadastrado.");
            livros.Add(livro);
        }
    }

    public void AtualizarLivro(PapelAcesso papel, Livro livro, string titulo, string autor, string isbn)
    {
        ExigirAdministracao(papel);
        lock (sincronizacao)
        {
            ExigirCadastro(livros, livro);
            ArgumentException.ThrowIfNullOrWhiteSpace(isbn);
            if (livros.Any(l => l != livro && MesmoIdentificador(ChaveIsbn(l.Isbn), ChaveIsbn(isbn))))
                throw new InvalidOperationException("ISBN já cadastrado.");
            livro.AtualizarDados(titulo, autor, isbn);
        }
    }

    public void RemoverLivro(PapelAcesso papel, Livro livro)
    {
        ExigirAdministracao(papel);
        lock (sincronizacao)
        {
            ExigirCadastro(livros, livro);
            if (exemplares.Any(e => e.Livro == livro) || reservas.Any(r => r.Livro == livro))
                throw new InvalidOperationException("O livro possui exemplares ou reservas vinculados.");
            livros.Remove(livro);
        }
    }

    public void CadastrarExemplar(PapelAcesso papel, Exemplar exemplar)
    {
        ExigirAdministracao(papel);
        lock (sincronizacao)
        {
            ArgumentNullException.ThrowIfNull(exemplar);
            ExigirCadastro(livros, exemplar.Livro);
            if (exemplares.Any(e => MesmoIdentificador(e.CodigoPatrimonio, exemplar.CodigoPatrimonio)))
                throw new InvalidOperationException("Patrimônio já cadastrado.");
            exemplares.Add(exemplar);
        }
    }

    public void AtualizarExemplar(PapelAcesso papel, Exemplar exemplar, EstadoConservacao estado, bool liberado)
    {
        ExigirAdministracao(papel);
        lock (sincronizacao)
        {
            ExigirCadastro(exemplares, exemplar);
            exemplar.AtualizarCondicao(estado, liberado);
        }
    }

    public void RemoverExemplar(PapelAcesso papel, Exemplar exemplar)
    {
        ExigirAdministracao(papel);
        lock (sincronizacao)
        {
            ExigirCadastro(exemplares, exemplar);
            if (emprestimos.Any(e => e.Exemplar == exemplar))
                throw new InvalidOperationException("O exemplar possui histórico de empréstimos.");
            exemplares.Remove(exemplar);
        }
    }

    public IReadOnlyList<Membro> ConsultarMembros(PapelAcesso papel)
    {
        ExigirAdministracao(papel);
        lock (sincronizacao)
        {
            return membros.ToArray();
        }
    }

    public void CadastrarMembro(PapelAcesso papel, Membro membro)
    {
        ExigirAdministracao(papel);
        lock (sincronizacao)
        {
            ArgumentNullException.ThrowIfNull(membro);
            if (membros.Any(m => MesmoIdentificador(m.Matricula, membro.Matricula)))
                throw new InvalidOperationException("Matrícula já cadastrada.");
            membros.Add(membro);
        }
    }

    public void AtualizarMembro(PapelAcesso papel, Membro membro, string nome, TipoMembro tipo, bool cadastroValido)
    {
        ExigirAdministracao(papel);
        lock (sincronizacao)
        {
            ExigirCadastro(membros, membro);
            membro.AtualizarCadastro(nome, tipo, cadastroValido);
        }
    }

    public void RemoverMembro(PapelAcesso papel, Membro membro)
    {
        ExigirAdministracao(papel);
        lock (sincronizacao)
        {
            ExigirCadastro(membros, membro);
            if (emprestimos.Any(e => e.Membro == membro) || reservas.Any(r => r.Membro == membro))
                throw new InvalidOperationException("O membro possui histórico de empréstimos ou reservas.");
            membros.Remove(membro);
        }
    }

    public IReadOnlyList<Reserva> ConsultarReservas(PapelAcesso papel)
    {
        ExigirAdministracao(papel);
        lock (sincronizacao)
        {
            return reservas.ToArray();
        }
    }

    public IReadOnlyList<Multa> ConsultarMultas(PapelAcesso papel)
    {
        ExigirAdministracao(papel);
        lock (sincronizacao)
        {
            return multas.ToArray();
        }
    }

    public void CancelarReserva(PapelAcesso papel, Reserva reserva)
    {
        ExigirAdministracao(papel);
        lock (sincronizacao)
        {
            ExigirCadastro(reservas, reserva);
            reserva.Cancelar();
        }
    }

    public void AtenderReserva(PapelAcesso papel, Reserva reserva)
    {
        ExigirAdministracao(papel);
        lock (sincronizacao)
        {
            ExigirCadastro(reservas, reserva);
            reserva.Atender();
        }
    }

    public void RegistrarPagamento(PapelAcesso papel, Multa multa)
    {
        ExigirAdministracao(papel);
        lock (sincronizacao)
        {
            ExigirCadastro(multas, multa);
            multa.RegistrarPagamento();
        }
    }
}
