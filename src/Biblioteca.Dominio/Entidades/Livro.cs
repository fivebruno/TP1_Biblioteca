namespace Biblioteca.Dominio.Entidades;

public sealed class Livro
{
    public Livro(string titulo, string autor, string isbn)
    {
        AtualizarDados(titulo, autor, isbn);
    }

    internal void AtualizarDados(string titulo, string autor, string isbn)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(titulo);
        ArgumentException.ThrowIfNullOrWhiteSpace(autor);
        ArgumentException.ThrowIfNullOrWhiteSpace(isbn);

        Titulo = titulo;
        Autor = autor;
        Isbn = isbn.Trim();
    }

    public string Titulo { get; private set; } = string.Empty;
    public string Autor { get; private set; } = string.Empty;
    public string Isbn { get; private set; } = string.Empty;
}
