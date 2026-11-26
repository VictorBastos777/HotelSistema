using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using HotelSistema.BLL.Interfaces;
using HotelSistema.Model.Entities;
using HotelSistema.Web.Models;

namespace HotelSistema.Web.Controllers
{
    public class MarcasController : Controller
    {
        private readonly IMarcaService _marcaService;

        public MarcasController(IMarcaService marcaService)
        {
            _marcaService = marcaService;
        }

        // GET: Marcas
        public async Task<IActionResult> Index()
        {
            var marcas = await _marcaService.ObterTodosAsync();
            var viewModel = marcas.Select(m => new MarcaViewModel
            {
                Id = m.Id,
                Nome = m.Nome,
                QtdProdutos = m.Produtos?.Count ?? 0
            }).OrderBy(m => m.Nome).ToList();

            return View(viewModel);
        }

        // GET: Marcas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var marca = await _marcaService.ObterPorIdAsync(id.Value);
            if (marca == null) return NotFound();

            var viewModel = new MarcaViewModel
            {
                Id = marca.Id,
                Nome = marca.Nome,
                QtdProdutos = marca.Produtos?.Count ?? 0
            };

            ViewBag.Produtos = marca.Produtos?.OrderBy(p => p.Descricao).ToList();
            return View(viewModel);
        }

        // GET: Marcas/Create
        public IActionResult Create()
        {
            return View(new MarcaViewModel());
        }

        // POST: Marcas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MarcaViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var marca = new Marca
                    {
                        Nome = viewModel.Nome.Trim()
                    };

                    await _marcaService.AdicionarAsync(marca);
                    TempData["Sucesso"] = "Marca cadastrada com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            return View(viewModel);
        }

        // GET: Marcas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var marca = await _marcaService.ObterPorIdAsync(id.Value);
            if (marca == null) return NotFound();

            var viewModel = new MarcaViewModel
            {
                Id = marca.Id,
                Nome = marca.Nome,
                QtdProdutos = marca.Produtos?.Count ?? 0
            };

            return View(viewModel);
        }

        // POST: Marcas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MarcaViewModel viewModel)
        {
            if (id != viewModel.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var marca = new Marca
                    {
                        Id = viewModel.Id,
                        Nome = viewModel.Nome.Trim()
                    };

                    await _marcaService.AtualizarAsync(marca);
                    TempData["Sucesso"] = "Marca atualizada com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            return View(viewModel);
        }

        // GET: Marcas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var marca = await _marcaService.ObterPorIdAsync(id.Value);
            if (marca == null) return NotFound();

            var viewModel = new MarcaViewModel
            {
                Id = marca.Id,
                Nome = marca.Nome,
                QtdProdutos = marca.Produtos?.Count ?? 0
            };

            return View(viewModel);
        }

        // POST: Marcas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _marcaService.RemoverAsync(id);
                TempData["Sucesso"] = "Marca excluída com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Não foi possível excluir a marca: {ex.Message}";
                return await Delete(id);
            }
        }
    }
}
