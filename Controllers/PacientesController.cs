using Microsoft.AspNetCore.Mvc;
using AngelCastillo20251900173.Entities;
using AngelCastillo20251900173.Features.Pacientes;
using AngelCastillo20251900173.Features.Pacientes.Dtos;

namespace FernandoRivera20251900154.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PacientesController : ControllerBase
{
    private readonly IPacientesAppService _app;

    public PacientesController(IPacientesAppService app)
    {
        _app = app;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Paciente>> GetAll()
    {
        return Ok(_app.GetAll());
    }

    [HttpGet("{id:int}")]
    public ActionResult<Paciente> GetById(int id)
    {
        var paciente = _app.GetById(id);
        if (paciente is null) return NotFound();
        return Ok(paciente);
    }

    [HttpPost]
    public ActionResult<Paciente> Create([FromBody] PacienteCreateDto dto)
    {
        try
        {
            var paciente = new Paciente
            {
                NombreCompleto = dto.NombreCompleto,
                NumeroIdentidad = dto.NumeroIdentidad,
                FechaNacimiento = dto.FechaNacimiento,
                Telefono = dto.Telefono,
                Activo = dto.Activo
            };

            var created = _app.Create(paciente);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] PacienteUpdateDto dto)
    {
        try
        {
            var paciente = new Paciente
            {
                NombreCompleto = dto.NombreCompleto,
                NumeroIdentidad = dto.NumeroIdentidad,
                FechaNacimiento = dto.FechaNacimiento,
                Telefono = dto.Telefono,
                Activo = dto.Activo
            };

            var updated = _app.Update(id, paciente);
            if (!updated) return NotFound();

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var deleted = _app.Delete(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
