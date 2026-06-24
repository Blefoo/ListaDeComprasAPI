using ListaDeCompras.Models;
using ListaDeCompras.Models.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ListaDeCompras.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutosController : ControllerBase
    {
        [HttpPost("SalvarProduto")]
        public object SalvarProduto([FromBody] Produtos produtos)
        {
            try
            {
                ProdutosRepository produtosRepo = new ProdutosRepository();
                produtosRepo.SalvarProduto(produtos);
            }
            catch (Exception ex)
            {

            }

            return null;
        }
        [HttpGet("EditarProduto")]
        public Produtos EditarProduto(int id)
        {
            try
            {
                ProdutosRepository produtosRepository = new ProdutosRepository();
                Produtos produto = produtosRepository.BuscarProduto(id);
                return produto;
            } 
            catch (Exception ex)
            {

            }

            return null;
        }
        [HttpGet("ListarProduto")]
        public List<Produtos> ListarProduto()
        {
            try
            {
                ProdutosRepository produtosRepository = new ProdutosRepository();
                List<Produtos> listaProdutos = produtosRepository.ListaProduto();
                return listaProdutos;
            }
            catch (Exception ex)
            {

            }

            return null;
        }
        [HttpDelete("DeletarProduto")]
        public object DeleteProduto(int id)
        {
            try
            {
                ProdutosRepository produtosRepository = new ProdutosRepository();
                bool retorno = produtosRepository.DeleteProduto(id);

                return retorno;
            }
            catch (Exception ex)
            {

            }

            return null;
        }
    }
}
