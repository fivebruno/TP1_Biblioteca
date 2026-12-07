namespace Biblioteca.Dominio.Entidades;

public sealed class Emprestimo
{
    private const int PrazoEmDias = 14;

    internal Emprestimo(Membro membro, Exemplar exemplar, DateOnly dataRetirada)
    {
        ArgumentNullException.ThrowIfNull(membro);
        ArgumentNullException.ThrowIfNull(exemplar);

        Membro = membro;
        Exemplar = exemplar;
        DataRetirada = dataRetirada;
        PrazoDevolucao = dataRetirada.AddDays(PrazoEmDias);
    }

    public Membro Membro { get; }
    public Exemplar Exemplar { get; }
    public DateOnly DataRetirada { get; }
    public DateOnly PrazoDevolucao { get; }
    public DateOnly? DataDevolucao { get; private set; }
    public bool Ativo => DataDevolucao is null;
    public int DiasDeAtraso => DataDevolucao is DateOnly devolucao
        ? CalcularDiasDeAtraso(devolucao)
        : 0;

    internal int CalcularDiasDeAtraso(DateOnly dataDevolucao)
    {
        if (dataDevolucao < DataRetirada)
            throw new ArgumentOutOfRangeException(nameof(dataDevolucao), "A devolução antecede a retirada.");
        return Math.Max(0, dataDevolucao.DayNumber - PrazoDevolucao.DayNumber);
    }

    internal void RegistrarDevolucao(DateOnly dataDevolucao)
    {
        if (!Ativo)
        {
            throw new InvalidOperationException("A devolução já foi registrada.");
        }

        CalcularDiasDeAtraso(dataDevolucao);
        DataDevolucao = dataDevolucao;
    }
}
