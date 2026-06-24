using Newtonsoft.Json;

namespace ListaDeCompras.Models.Repository

{
    public class ProdutosRepository
    {

        private readonly string caminhoArquivo = Path.Combine(Directory.GetCurrentDirectory(), "BancoDados", "bancodados.json");

        public void SalvarProduto(Produtos produtos)
        {
            if (!Directory.Exists(Path.GetDirectoryName(caminhoArquivo)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(caminhoArquivo));
            }
            if(!File.Exists(caminhoArquivo))
            {
                File.WriteAllText(caminhoArquivo, string.Empty);
            }


            if(BuscarProduto(produtos.IdProduto) != null)
            {
                DeleteProduto(produtos.IdProduto);
            }

            string produtosJson = JsonConvert.SerializeObject(produtos, Formatting.Indented) + "," + Environment.NewLine;
            File.AppendAllText(caminhoArquivo, produtosJson);
        }
        public List<Produtos> ListaProduto()
        {
            string texto = File.ReadAllText(caminhoArquivo);
            List<Produtos> lista = JsonConvert.DeserializeObject<List<Produtos>>("[" + texto + "]");
            return lista.OrderBy(x => x.IdProduto).ToList();
        }
        public Produtos BuscarProduto(int id)
        {
            List<Produtos> lista = ListaProduto();
            Produtos produto = lista.FirstOrDefault(x => x.IdProduto == id);
            return produto;
        }
        public bool DeleteProduto(int id)
        {
            List<Produtos> lista = ListaProduto();
            Produtos produto = lista.FirstOrDefault(x => x.IdProduto == id);
            if(produto != null)
            {
                lista.Remove(produto);
                File.WriteAllText(caminhoArquivo, string.Empty);
                foreach(var produtos in lista)
                {
                    SalvarProduto(produtos);
                }
                

                return true;
            }

            return false;
        }
    }
}
