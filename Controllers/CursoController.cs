using Microsoft.AspNetCore.Mvc;
using GestionaEdu_backend.Models;
using GestionaEdu_backend.Services;

namespace GestionaEdu_backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CursoController : ControllerBase
    {
        private readonly CursoServices _cursoServices;

        public CursoController(CursoServices cursoServices)
        {
            this._cursoServices = cursoServices;
        }

        [HttpGet]
        public ActionResult GetCursos()
        {
            return Ok(_cursoServices.ObtenerCursos());
        }

        [HttpGet("{id}")]
        public ActionResult GetCurso(int id)
        {
            var curso = _cursoServices.ObtenerCursoPorId(id);
            if (curso == null)
            {
                return NotFound();
            }
            return Ok(curso);
        }

        [HttpPost]
        public ActionResult CreateCurso([FromBody] Curso nuevoCurso)
        {
            var cursocreado = _cursoServices.AgregarCurso(nuevoCurso);
            return Created("", cursocreado);
        }
        [HttpPut("{id}")]
        public ActionResult EditCurso(int id, [FromBody] Curso cursoEditado)
        {
            var curso = _cursoServices.EditarCurso(id, cursoEditado);
            if (curso == null)
            {
                return NotFound();
            }
            return Ok(curso);
        }
        [HttpDelete("{id}")]
        public ActionResult DeleteCurso(int id)
        {
            var curso = _cursoServices.EliminarCurso(id);
            if (curso == null)
            {
                return NotFound();
            }
            return Ok(curso);
        }
    }
}