using LojaVirtual.Data;
using LojaVirtual.Models;
using LojaVirtual.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace LojaVirtual.Controllers
{
    public class ClientesController : Controller
    {
        private readonly AppDbContext _context;

        public ClientesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Clientes
        public async Task<IActionResult> Index()
        {
            return View(await _context.Clientes.ToListAsync());
        }

        // GET: Clientes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(m => m.Id == id);

            if (cliente == null)
                return NotFound();

            return View(cliente);
        }

        // GET: Clientes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Clientes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nome")] Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cliente);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cliente);
        }

        // GET: Clientes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null)
                return NotFound();

            return View(cliente);
        }

        // POST: Clientes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nome")] Cliente cliente)
        {
            if (id != cliente.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cliente);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClienteExists(cliente.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(cliente);
        }

        // GET: Clientes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cliente == null)
                return NotFound();

            return View(cliente);
        }

        // POST: Clientes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente != null)
                _context.Clientes.Remove(cliente);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ClienteExists(int id)
        {
            return _context.Clientes.Any(e => e.Id == id);
        }

        // -------------------------
        // CONSULTAS PERSONALIZADAS
        // -------------------------

        // 1️⃣ Produtos por Cliente
        public IActionResult ProdutosPorCliente()
        {
            var consulta = _context.Clientes
                .AsEnumerable() // ⚠️ executa daqui pra frente em memória (resolve o APPLY)
                .Select(c => new ProdutosPorClienteVM
                {
                    Cliente = c.Nome,
                    Produtos = _context.ItensPedido
                        .Where(ip => ip.Pedido.ClienteId == c.Id)
                        .Include(ip => ip.Produto)
                        .Select(ip => ip.Produto.Nome)
                        .Distinct()
                        .ToList()
                })
                .ToList();

            return View(consulta);
        }

        public IActionResult QuantidadeProdutosPorCliente()
        {
            var lista = _context.Clientes
                .Select(c => new QuantidadeProdutosPorClienteVM
                {
                    ClienteId = c.Id,
                    ClienteNome = c.Nome,
                    QuantidadeProdutos = c.Pedidos
                                        .SelectMany(p => p.ItensPedido)
                                        .Sum(i => i.Quantidade) // <- soma a quantidade de cada item
                })
                .ToList();

            return View("QuantidadeProdutosPorCliente", lista);
        }
        // 3️⃣ Clientes com produtos acima de R$50
        public IActionResult ClientesProdutosCaros()
        {
            var consulta = _context.ItensPedido
                .Include(ip => ip.Pedido)
                .Include(ip => ip.Produto)
                .Where(ip => ip.Produto.Preco > 50)
                .GroupBy(ip => ip.Pedido.ClienteId)
                .Select(g => new ClientesProdutosCarosVM
                {
                    ClienteId = g.Key,
                    ClienteNome = _context.Clientes
                        .Where(c => c.Id == g.Key)
                        .Select(c => c.Nome)
                        .FirstOrDefault(),
                    QuantidadeProdutosCaros = g.Sum(ip => ip.Quantidade) // <- soma a quantidade de cada item
                })
                .Where(x => x.QuantidadeProdutosCaros > 1) // <- opcional, se quiser filtrar clientes com mais de 1 produto caro
                .OrderByDescending(x => x.QuantidadeProdutosCaros)
                .ToList();

            return View(consulta);
        }
    }
}
