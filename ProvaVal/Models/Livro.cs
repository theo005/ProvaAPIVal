namespace ProvaVal.Models
{
    public class Livro
    {
        public Guid Id { get; set; }

        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int AnoLancamento { get; set; }
        public int QuantidadePaginas { get; set; }
        public string Genero { get; set; }
    }
}

