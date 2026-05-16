namespace GestionaEdu_backend.Models
{
    public class Curso
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Docente { get; set; } = string.Empty;

        public bool Estado { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public int DuracionHoras { get; set; } = 0;
    }
}