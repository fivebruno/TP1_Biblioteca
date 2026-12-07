namespace Biblioteca.Dominio.Entidades;

public sealed class Multa
{
    internal Multa(Emprestimo emprestimo, int diasAtraso, decimal valorDiario)
    {
        ArgumentNullException.ThrowIfNull(emprestimo);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(valorDiario);

        if (diasAtraso <= 0)
        {
            throw new ArgumentException("A multa exige uma devolução em atraso.", nameof(diasAtraso));
        }

        Emprestimo = emprestimo;
        Valor = diasAtraso * valorDiario;
    }

    public Emprestimo Emprestimo { get; }
    public Membro Membro => Emprestimo.Membro;
    public decimal Valor { get; }
    public bool Paga { get; private set; }

    internal void RegistrarPagamento()
    {
        Paga = true;
    }
}
