namespace ListaDeCompras.Models
{
    public class Produtos
    {
        public int IdProduto { get; set; }
        public string NomeProduto { get; set; }
        public string PromoProduto { get; set; }
        public double ValorUnitarioProduto { get; set; }
        public int UnidadesProduto { get; set; }
        public double ValorFinal { get; set; }
    }
}
