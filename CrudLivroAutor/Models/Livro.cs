namespace CrudLivroAutor.Models;

public class Livro
{
    public int LivroId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Genero { get; set; } = string.Empty;
    public int AnoPublicacao { get; set; }
    public decimal Preco { get; set; }

    public int AutorId { get; set; }
    public Autor? Autor { get; set; }
}