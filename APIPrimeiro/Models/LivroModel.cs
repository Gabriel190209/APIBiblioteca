using System.Text.Json.Serialization;

namespace APIPrimeiro.Model
{
    public class LivroModel
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public int AutorId { get; set; }
        public AutorModel Autor { get; set; }
    }
}
