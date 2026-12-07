namespace Biblioteca.Dominio.Papeis;

public abstract class PapelAcesso
{
    private protected PapelAcesso() { }

    public abstract bool PodeAdministrar();
}
