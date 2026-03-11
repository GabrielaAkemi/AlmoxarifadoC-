using Almoxarifado.DTOs;
using Almoxarifado.Entities;

namespace Almoxarifado.Interfaces
{
    public interface IEstoqueService
    {
        public void AdicionarEstoque(AdicionarDTO adicionarDTO);
        public void RemoverEstoque(RemoverDTO removerDTO);
        public List<Estoque> Filtrar(string descricao);
        public List<Estoque> ListarTodos();
    }
}
