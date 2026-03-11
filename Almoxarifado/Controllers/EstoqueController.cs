using Microsoft.AspNetCore.Mvc;
using Almoxarifado.Entities;
using Almoxarifado.Services;
using Almoxarifado.Interfaces;
using Almoxarifado.DTOs;

namespace Almoxarifado.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EstoqueController : ControllerBase
{
    private readonly IEstoqueService _service;

    public EstoqueController(IEstoqueService service)
    {
        _service = service;
    }

    [HttpPost("Adicionar")]
    public IActionResult Post([FromBody] AdicionarDTO adicionarDTO)
    {
        try
        {
            _service.AdicionarEstoque(adicionarDTO);
            return Created();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("Remover")]
    public IActionResult DeleteItem(RemoverDTO removerDTO)
    {
        _service.RemoverEstoque(removerDTO);
        return Ok("Item removido com sucesso!");
    }

    [HttpGet("ListarTodos")]
    public IActionResult ListarTodos()
    {
        List<Estoque> estoques = _service.ListarTodos();
        return Ok(estoques);
    }

    [HttpGet("Filtrar")]
    public IActionResult Filtrar(string descricao)
    {
        List<Estoque> estoques = _service.Filtrar(descricao);
        return Ok(estoques);
    }
}