using Almoxarifado.Interfaces;
using Almoxarifado.Entities;
using Almoxarifado.DTOs;

namespace Almoxarifado.Services;

public class EstoqueService : IEstoqueService
{
    private readonly IEstoqueRepository _repository;

    public EstoqueService(IEstoqueRepository repository)
    {
        _repository = repository;
    }

    public void AdicionarEstoque(AdicionarDTO adicionarDTO)
    {
        if (adicionarDTO.Quantidade < 0)
        {
            throw new Exception("Adicionado ao Estoque");
        }

        Estoque estoqueNovo = new Estoque();

        estoqueNovo.NomeProduto = adicionarDTO.NomeProduto;
        estoqueNovo.Descricao = adicionarDTO.Descricao;
        estoqueNovo.Quantidade = adicionarDTO.Quantidade;
        _repository.AdicionarEstoque(estoqueNovo);
    }
    public void RemoverEstoque(RemoverDTO removerDTO)
    {
        var resultado = _repository.ListarEstoqueId(removerDTO.Id);

        if (removerDTO.Quantidade > resultado.Quantidade)
        {
            throw new Exception("A quantidade não está disponivel em estoque! ");
        }

        _repository.RemoverEstoque(removerDTO);
    }
    public List<Estoque> ListarTodos()
    {
        List<Estoque> estoques = _repository.ListarTodos();

        return estoques;
    }
    public List<Estoque> Filtrar(string descricao)
    {
        List<Estoque> estoques = _repository.Filtrar(descricao);

        return estoques;
    }
}