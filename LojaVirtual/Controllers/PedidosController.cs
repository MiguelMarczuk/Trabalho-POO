using LojaVirtual.Data;
using LojaVirtual.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace LojaVirtual.Controllers
{
    public class PedidosController : Controller
    {
        private readonly AppDbContext _context;

        public PedidosController(AppDbContext context)
        {
            _context = context;
        }

        // ===================== LISTAR PEDIDOS =====================
        public IActionResult Index()
        {
            var pedidos = _context.Pedidos
                .Include(p => p.Cliente)
                .Include(p => p.ItensPedido)
                .ThenInclude(i => i.Produto)
                .ToList();

            return View("Index", pedidos); // Index.cshtml
        }

        // ===================== CRIAR PEDIDO =====================
        [HttpGet]
        public IActionResult Criar()
        {
            ViewBag.Clientes = new SelectList(_context.Clientes, "Id", "Nome");
            ViewBag.Produtos = new SelectList(_context.Produtos, "Id", "Nome");
            return View("Create"); // Create.cshtml
        }

        [HttpPost]
        public IActionResult Criar(int clienteId, List<int> produtosIds, List<int> quantidades)
        {
            if (produtosIds == null || quantidades == null || produtosIds.Count != quantidades.Count)
            {
                ModelState.AddModelError("", "Selecione produtos e quantidades válidos.");
                ViewBag.Clientes = new SelectList(_context.Clientes, "Id", "Nome");
                ViewBag.Produtos = new SelectList(_context.Produtos, "Id", "Nome");
                return View("Create"); // Create.cshtml
            }

            var pedido = new Pedido
            {
                ClienteId = clienteId,
                ItensPedido = new List<ItemPedido>()
            };

            for (int i = 0; i < produtosIds.Count; i++)
            {
                var produto = _context.Produtos.Find(produtosIds[i]);
                if (produto != null)
                {
                    var item = new ItemPedido
                    {
                        ProdutoId = produto.Id,
                        Quantidade = quantidades[i],
                        PrecoUnitario = produto.Preco
                    };
                    pedido.ItensPedido.Add(item);
                }
            }

            _context.Pedidos.Add(pedido);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // ===================== DETALHES DO PEDIDO =====================
        public IActionResult Detalhes(int id)
        {
            var pedido = _context.Pedidos
                .Include(p => p.Cliente)
                .Include(p => p.ItensPedido)
                .ThenInclude(i => i.Produto)
                .FirstOrDefault(p => p.Id == id);

            if (pedido == null)
                return NotFound();

            return View("Details", pedido); // Details.cshtml
        }

        // ===================== EDITAR PEDIDO =====================
        [HttpGet]
        public IActionResult Editar(int id)
        {
            var pedido = _context.Pedidos
                .Include(p => p.ItensPedido)
                .FirstOrDefault(p => p.Id == id);

            if (pedido == null)
                return NotFound();

            ViewBag.Clientes = new SelectList(_context.Clientes, "Id", "Nome", pedido.ClienteId);
            return View("Edit", pedido); // Edit.cshtml
        }

        [HttpPost]
        public IActionResult Editar(Pedido pedido)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Clientes = new SelectList(_context.Clientes, "Id", "Nome", pedido.ClienteId);
                return View("Edit", pedido);
            }

            _context.Update(pedido);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // ===================== EXCLUIR PEDIDO =====================
        [HttpGet]
        public IActionResult Excluir(int id)
        {
            var pedido = _context.Pedidos
                .Include(p => p.Cliente)
                .Include(p => p.ItensPedido)
                .ThenInclude(i => i.Produto)
                .FirstOrDefault(p => p.Id == id);

            if (pedido == null)
                return NotFound();

            return View("Delete", pedido); // Delete.cshtml
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult ConfirmarExclusao(int id)
        {
            var pedido = _context.Pedidos
                .Include(p => p.ItensPedido)
                .FirstOrDefault(p => p.Id == id);

            if (pedido != null)
            {
                _context.ItensPedido.RemoveRange(pedido.ItensPedido);
                _context.Pedidos.Remove(pedido);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
