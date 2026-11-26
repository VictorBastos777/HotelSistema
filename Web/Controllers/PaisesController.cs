using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using HotelSistema.BLL.Interfaces;
using HotelSistema.Model.Entities;
using HotelSistema.Web.Models;

namespace HotelSistema.Web.Controllers
{
    public class PaisesController : Controller
    {
        private readonly IPaisService _paisService;

        public PaisesController(IPaisService paisService)
        {
            _paisService = paisService;
        }

        // GET: Paises
        public async Task<IActionResult> Index()
        {
            var paises = await _paisService.ObterTodosAsync();
            var viewModel = paises.Select(p => new PaisViewModel
            {
                Id = p.Id,
                Nome = p.Nome,
                Uf = p.Uf,
                QtdEstados = p.Estados?.Count ?? 0
            }).OrderBy(p => p.Nome).ToList();

            return View(viewModel);
        }

        // GET: Paises/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var pais = await _paisService.ObterPorIdAsync(id.Value);
            if (pais == null) return NotFound();

            var viewModel = new PaisViewModel
            {
                Id = pais.Id,
                Nome = pais.Nome,
                Uf = pais.Uf,
                QtdEstados = pais.Estados?.Count ?? 0
            };

            ViewBag.Estados = pais.Estados?.OrderBy(e => e.Nome).ToList();
            return View(viewModel);
        }

        // GET: Paises/Create
        public IActionResult Create()
        {
            return View(new PaisViewModel());
        }

        // POST: Paises/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PaisViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var pais = new Pais
                    {
                        Nome = viewModel.Nome.Trim(),
                        Uf = (viewModel.Uf ?? "").Trim().ToUpper()
                    };

                    await _paisService.AdicionarAsync(pais);
                    TempData["Sucesso"] = "País cadastrado com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            return View(viewModel);
        }

        // GET: Paises/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var pais = await _paisService.ObterPorIdAsync(id.Value);
            if (pais == null) return NotFound();

            var viewModel = new PaisViewModel
            {
                Id = pais.Id,
                Nome = pais.Nome,
                Uf = pais.Uf
            };

            return View(viewModel);
        }

        // POST: Paises/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PaisViewModel viewModel)
        {
            if (id != viewModel.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var pais = new Pais
                    {
                        Id = viewModel.Id,
                        Nome = viewModel.Nome.Trim(),
                        Uf = (viewModel.Uf ?? "").Trim().ToUpper()
                    };

                    await _paisService.AtualizarAsync(pais);
                    TempData["Sucesso"] = "País atualizado com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            return View(viewModel);
        }

        // GET: Paises/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var pais = await _paisService.ObterPorIdAsync(id.Value);
            if (pais == null) return NotFound();

            var viewModel = new PaisViewModel
            {
                Id = pais.Id,
                Nome = pais.Nome,
                Uf = pais.Uf,
                QtdEstados = pais.Estados?.Count ?? 0
            };

            return View(viewModel);
        }

        // POST: Paises/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _paisService.RemoverAsync(id);
                TempData["Sucesso"] = "País excluído com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Não foi possível excluir o país: {ex.Message}";
                return RedirectToAction(nameof(Delete), new { id });
            }
        }
    }
}
