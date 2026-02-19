using Microsoft.AspNetCore.Mvc;
using MiniApi.Models;
using MiniApi.Services.Interfaces;

namespace MiniApi.Controllers;

// Controlador para gestionar las solicitudes HTTP relacionadas con Empresas
[ApiController]
[Route("api/[controller]")]
public class EmpresaController : ControllerBase
{
    private readonly IEmpresaServices _empresaServices;

    public EmpresaController(IEmpresaServices empresaServices)
    {
        _empresaServices = empresaServices;
    }

    // GET: api/Empresa - Retorna todas las empresas
    [HttpGet]
    public async Task<ActionResult<List<Empresa>>> GetAll()
    {
        return Ok(await _empresaServices.GetAll());
    }

    // GET: api/Empresa/5 - Retorna una empresa por su ID
    [HttpGet("{id}")]
    public async Task<ActionResult<Empresa>> GetById(int id)
    {
        var empresa = await _empresaServices.GetById(id);
        if (empresa == null) return NotFound();
        return Ok(empresa);
    }

    // POST: api/Empresa - Crea una nueva empresa
    [HttpPost]
    public async Task<ActionResult<Empresa>> Create(Empresa empresa)
    {
        var created = await _empresaServices.Create(empresa);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT: api/Empresa/5 - Actualiza una empresa existente
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Empresa empresa)
    {
        if (id != empresa.Id) return BadRequest();
        var result = await _empresaServices.Update(empresa);
        if (!result) return NotFound();
        return NoContent();
    }

    // DELETE: api/Empresa/5 - Elimina una empresa
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _empresaServices.Delete(id);
        if (!result) return NotFound();
        return NoContent();
    }
}
