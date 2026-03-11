namespace Almoxarifado.Entities;

public class Estoque
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string NomeProduto { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public string Descricao { get; set; }
}