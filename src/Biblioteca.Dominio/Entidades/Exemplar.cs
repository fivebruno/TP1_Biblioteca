using Biblioteca.Dominio.Enumeracoes;

namespace Biblioteca.Dominio.Entidades;

public sealed class Exemplar
{
    public Exemplar(string codigoPatrimonio, Livro livro, EstadoConservacao estado, bool liberado)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(codigoPatrimonio);
        ArgumentNullException.ThrowIfNull(livro);

        CodigoPatrimonio = codigoPatrimonio.Trim();
        Livro = livro;
        AtualizarCondicao(estado, liberado);
    }

    internal void AtualizarCondicao(EstadoConservacao estado, bool liberado)
    {
        if (!Enum.IsDefined(estado))
            throw new ArgumentOutOfRangeException(nameof(estado), "Estado de conservação inválido.");

        EstadoConservacao = estado;
        LiberadoParaUso = liberado;
    }

    public string CodigoPatrimonio { get; }
    public Livro Livro { get; }
    public EstadoConservacao EstadoConservacao { get; private set; }
    public bool LiberadoParaUso { get; private set; }
}
