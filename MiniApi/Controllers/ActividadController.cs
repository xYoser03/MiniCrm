using Microsoft.AspNetCore.Mvc;
using MiniApi.Models;
using MiniApi.Services.Interfaces;

namespace MiniApi.Controllers;

// API para el seguimiento de Actividades
[ApiController]
[Route("api/[controller]")]
public class ActividadController : ControllerBase
{
    private readonly IActividadServices _actividadServices;

    public ActividadController(IActividadServices actividadServices)
    {
        _actividadServices = actividadServices;
    }

    // GET: api/Actividad - Lista general de actividades
    [HttpGet]
    public async Task<ActionResult<List<Actividad>>> GetAll()
    {
        return Ok(await _actividadServices.GetAll());
    }

    // GET: api/Actividad/1 - Ver una actividad específica
    [HttpGet("{id}")]
    public async Task<ActionResult<Actividad>> GetById(int id)
    {
        var actividad = await _actividadServices.GetById(id);
        if (actividad == null) return NotFound();
        return Ok(actividad);
    }

    // GET: api/Actividad/contacto/1 - Ver actividades de un contacto
    [HttpGet("contacto/{contactoId}")]
    public async Task<ActionResult<List<Actividad>>> GetByContactoId(int contactoId)
    {
        return Ok(await _actividadServices.GetByContactoId(contactoId));
    }

    // POST: api/Actividad - Registrar nueva interacción
    [HttpPost]
    public async Task<ActionResult<Actividad>> Create(Actividad actividad)
    {
        var created = await _actividadServices.Create(actividad);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT: api/Actividad/1 - Editar actividad
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Actividad actividad)
    {
        if (id != actividad.Id) return BadRequest();
        var result = await _actividadServices.Update(actividad);
        if (!result) return NotFound();
        return NoContent();
    }

    // DELETE: api/Actividad/1 - Borrar actividad
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _actividadServices.Delete(id);
        if (!result) return NotFound();
        return NoContent();
    }
}
