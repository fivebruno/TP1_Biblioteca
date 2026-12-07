using Biblioteca.Dominio.Entidades;

namespace Biblioteca.Dominio.Papeis;

public sealed class PapelMembro : PapelAcesso
{
    public PapelMembro(Membro membro)
    {
        ArgumentNullException.ThrowIfNull(membro);
        Membro = membro;
    }

    public Membro Membro { get; }

    public override bool PodeAdministrar() => false;
}
