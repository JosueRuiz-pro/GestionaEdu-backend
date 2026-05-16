using GestionaEdu_backend.Models;

namespace GestionaEdu_backend.Services
{
    public class CursoServices
    {
        private readonly List<Curso> cursos = new()
        {
            new Curso { Id = 1, Nombre = "Matemáticas", Docente = "Juan Pérez", Estado = true, Descripcion = "Curso de matemáticas básicas", DuracionHoras = 40 },
            new Curso { Id = 2, Nombre = "Historia", Docente = "María Gómez", Estado = false, Descripcion = "Curso de historia mundial", DuracionHoras = 30 },
            new Curso { Id = 3, Nombre = "Programación", Docente = "Carlos López", Estado = true, Descripcion = "Curso de introducción a la programación", DuracionHoras = 50 }
        };



        public List<Curso> ObtenerCursos()
        {
            return cursos;
        }
        public Curso ObtenerCursoPorId(int id)
        {
            return cursos.FirstOrDefault(c => c.Id == id);
        }

        public Curso AgregarCurso(Curso nuevoCurso)
        {
            nuevoCurso.Id = cursos.Count + 1;
            cursos.Add(nuevoCurso);
            return nuevoCurso;
        }
        public Curso EditarCurso(int id, Curso cursoEditado)
        {
            var curso = cursos.FirstOrDefault(c => c.Id == id);
            if (curso != null)
            {
                curso.Nombre = cursoEditado.Nombre != string.Empty ? cursoEditado.Nombre : curso.Nombre;
                curso.Docente = cursoEditado.Docente != string.Empty ? cursoEditado.Docente : curso.Docente;
                curso.Estado = cursoEditado.Estado;
                curso.Descripcion = cursoEditado.Descripcion != string.Empty ? cursoEditado.Descripcion : curso.Descripcion;
                curso.DuracionHoras = cursoEditado.DuracionHoras != 0 ? cursoEditado.DuracionHoras : curso.DuracionHoras;
            }
            return curso;
        }
        public Curso EliminarCurso(int id)
        {
            var curso = cursos.FirstOrDefault(c => c.Id == id);
            if (curso != null)
            {
                cursos.Remove(curso);
            }
            return curso;
        }
    }
}