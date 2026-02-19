using Microsoft.AspNetCore.Mvc;
using MiniApi.Models;
using MiniApi.Services.Interfaces;

namespace MiniApi.Controllers;

// API para la gestión de Contactos
[ApiController]
[Route("api/[controller]")]
public class ContactoController : ControllerBase
{
    private readonly IContactoServices _contactoServices;

    public ContactoController(IContactoServices contactoServices)
    {
        _contactoServices = contactoServices;
    }

    // GET: api/Contacto - Listar contactos
    [HttpGet]
    public async Task<ActionResult<List<Contacto>>> GetAll()
    {
        return Ok(await _contactoServices.GetAll());
    }

    // GET: api/Contacto/1 - Detalle de un contacto
    [HttpGet("{id}")]
    public async Task<ActionResult<Contacto>> GetById(int id)
    {
        var contacto = await _contactoServices.GetById(id);
        if (contacto == null) return NotFound();
        return Ok(contacto);
    }

    // GET: api/Contacto/empresa/1 - Contactos de una empresa específica
    [HttpGet("empresa/{empresaId}")]
    public async Task<ActionResult<List<Contacto>>> GetByEmpresaId(int empresaId)
    {
        return Ok(await _contactoServices.GetByEmpresaId(empresaId));
    }

    // POST: api/Contacto - Registrar nuevo contacto
    [HttpPost]
    public async Task<ActionResult<Contacto>> Create(Contacto contacto)
    {
        var created = await _contactoServices.Create(contacto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT: api/Contacto/1 - Editar contacto
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Contacto contacto)
    {
        if (id != contacto.Id) return BadRequest();
        var result = await _contactoServices.Update(contacto);
        if (!result) return NotFound();
        return NoContent();
    }

    // DELETE: api/Contacto/1 - Eliminar contacto
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _contactoServices.Delete(id);
        if (!result) return NotFound();
        return NoContent();
    }
}
