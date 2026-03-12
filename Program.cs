using poo_aula03.Models;


namespace poo_aula03
{
    internal class Program
    {
        static void Main(string[] args)
        {

                // Criando um objeto da classe Cliente e atribuindo valores às suas propriedades
                Cliente cliente1 = new Cliente();
    
                cliente1.Id = 1;
                cliente1.Nome = "João Silva";
                cliente1.Cpf = "123.456.789-00";
                cliente1.Rg = "MG-12.345.678";
                cliente1.Email = "joaosilva@gmail.com";
                cliente1.Telefone = "(31) 99999-9999";
                cliente1.Logradouro = "Rua das Flores";
                cliente1.Numero = "123";
                cliente1.Complemento = "Apto 101";
                cliente1.Bairro = "Centro";
                cliente1.Cidade = "Belo Horizonte";
                cliente1.Estado = "SP";
                cliente1.Cep = "30130-000";

                Console.WriteLine("Nome do Cliente: " + cliente1.Nome);
                Console.WriteLine("===================================================");

                Cliente cliente2 = new Cliente(2, "Joana Souza", "987.654.321-00");

                Console.WriteLine("Nome do Cliente: " + cliente2.Nome);

                Categoria categoria1 = new Categoria();

                Produto produto1 = new Produto(1, "Notebook", "Notebook Gamer", 5000.00m);

                List<Produto> Lista_Produtos = new List<Produto>();

                Lista_Produtos.Add(produto1);
                Lista_Produtos.Add(produto1);
                Lista_Produtos.Add(produto1);
                Lista_Produtos.Add(produto1);
                Lista_Produtos.Add(produto1);

                foreach(Produto p in Lista_Produtos)
                {
                    Console.WriteLine("Nome do Produto: " + p.Nome + " - Preço: " + p.Preco);
                }

        }

        

            public class Cliente
            {
                public int Id { get; set; }
                public string Nome { get; set; } = "";
                public string? Cpf { get; set; }
                public string? Rg {get; set; }
                public string? Email { get; set; }
                public string? Telefone { get; set; }
                public string? Logradouro { get; set; }
                public string? Numero { get; set; }
                public string? Complemento { get; set; }
                public string? Bairro { get; set; }
                public string? Cidade { get; set; }
                public string? Estado { get; set; }
                public string? Cep { get; set; }

                public Cliente()
                {
                    Estado = "MG";
                }

                public Cliente(int _id, string _nome, string? _cpf)
                {
                    Id = _id;
                    Nome = _nome;
                    Cpf = _cpf;
                }

            }
        }

    }


