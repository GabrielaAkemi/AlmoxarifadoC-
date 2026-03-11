using Almoxarifado.DTOs;
using Almoxarifado.Entities;

namespace Almoxarifado.Interfaces;

public interface IEstoqueRepository
{
    public Estoque ListarEstoqueId(Guid Id);
    public void AdicionarEstoque(Estoque estoque);
    public void RemoverEstoque(RemoverDTO removerDTO);
    public List<Estoque> Filtrar(string descricao);
    public List<Estoque> ListarTodos();
}