using Biblioteca.Dominio.Enumeracoes;

namespace Biblioteca.Dominio.Entidades;

public sealed class Membro
{
    public Membro(string nome, string matricula, TipoMembro tipo, bool cadastroValido)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(matricula);

        Matricula = matricula.Trim();
        AtualizarCadastro(nome, tipo, cadastroValido);
    }

    internal void AtualizarCadastro(string nome, TipoMembro tipo, bool cadastroValido)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);
        if (!Enum.IsDefined(tipo))
            throw new ArgumentOutOfRangeException(nameof(tipo), "Tipo de membro inválido.");

        Nome = nome;
        Tipo = tipo;
        CadastroValido = cadastroValido;
    }

    public string Nome { get; private set; } = string.Empty;
    public string Matricula { get; }
    public TipoMembro Tipo { get; private set; }
    public bool CadastroValido { get; private set; }
}
