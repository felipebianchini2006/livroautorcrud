namespace CrudLivroAutor.Models;

public class Autor
{
    public int AutorId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Nacionalidade { get; set; } = string.Empty;
    public ICollection<Livro>? Livros { get; set; }
}