using Biblioteca.Dominio.Enumeracoes;

namespace Biblioteca.Dominio.Entidades;

public sealed class Reserva
{
    internal Reserva(Livro livro, Membro membro, DateOnly dataReserva)
    {
        ArgumentNullException.ThrowIfNull(livro);
        ArgumentNullException.ThrowIfNull(membro);

        Livro = livro;
        Membro = membro;
        DataReserva = dataReserva;
    }

    public Livro Livro { get; }
    public Membro Membro { get; }
    public DateOnly DataReserva { get; }
    public SituacaoReserva Situacao { get; private set; } = SituacaoReserva.Ativa;

    internal void Cancelar() => Encerrar(SituacaoReserva.Cancelada);

    internal void Atender() => Encerrar(SituacaoReserva.Atendida);

    private void Encerrar(SituacaoReserva destino)
    {
        if (Situacao != SituacaoReserva.Ativa)
            throw new InvalidOperationException("A reserva já foi encerrada.");

        Situacao = destino;
    }
}
