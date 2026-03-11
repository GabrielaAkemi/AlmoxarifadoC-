using Almoxarifado.DTOs;
using Almoxarifado.Entities;
using Almoxarifado.Interfaces;
using Almoxarifado.Services;

namespace Almoxarifado.Repositories;

public class EstoqueMemoriaRepository : IEstoqueRepository
{
    private static List<Estoque> _lista = new List<Estoque>();

    public void AdicionarEstoque(Estoque estoque)
    {
        _lista.Add(estoque);
    }
    public void RemoverEstoque(RemoverDTO removerDTO)
    {
        Estoque estoque = _lista.Where(est => est.Id == removerDTO.Id).FirstOrDefault();
        estoque.Quantidade -= removerDTO.Quantidade;
    }

    public List<Estoque> Filtrar(string descricao)
    {
        List<Estoque> estoques = _lista.Where(est => est.Descricao == descricao).ToList();
        return estoques;
    }

    public List<Estoque> ListarTodos()
    {
        List<Estoque> estoques = _lista.ToList();
        return estoques;
    }

    public Estoque ListarEstoqueId(Guid Id)
    {
        Estoque estoque = _lista.Where(est => est.Id == Id).FirstOrDefault();
        return estoque;
    }
}