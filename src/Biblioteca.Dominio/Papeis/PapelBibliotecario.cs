namespace Biblioteca.Dominio.Papeis;

public sealed class PapelBibliotecario : PapelAcesso
{
    public override bool PodeAdministrar() => true;
}
