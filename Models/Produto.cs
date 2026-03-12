namespace poo_aula03.Models;
public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string? Descricao { get; set; }
    public decimal Preco { get; set; }

    public Produto(){}

    public Produto(int _id, string _nome, string? _descricao, decimal _preco)
    {
        Id = _id;
        Nome = _nome;
        Descricao = _descricao;
        Preco = _preco;
    }

}