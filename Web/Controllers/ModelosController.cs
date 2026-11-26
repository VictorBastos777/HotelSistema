using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using HotelSistema.BLL.Interfaces;
using HotelSistema.Model.Entities;
using HotelSistema.Web.Models;

namespace HotelSistema.Web.Controllers
{
    public class ModelosController : Controller
    {
        private readonly IModeloService _modeloService;
        private readonly IMarcaService _marcaService;

        public ModelosController(IModeloService modeloService, IMarcaService marcaService)
        {
            _modeloService = modeloService;
            _marcaService = marcaService;
        }

        // GET: Modelos
        public async Task<IActionResult> Index()
        {
            var modelos = await _modeloService.ObterTodosAsync();
            var viewModel = modelos.Select(m => new ModeloViewModel
            {
                Id = m.Id,
                Nome = m.Nome,
                IdMarca = m.IdMarca,
                NomeMarca = m.Marca?.Nome ?? "-"
            }).ToList();

            return View(viewModel);
        }

        // GET: Modelos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var modelo = await _modeloService.ObterPorIdAsync(id.Value);
            if (modelo == null) return NotFound();

            var viewModel = new ModeloViewModel
            {
                Id = modelo.Id,
                Nome = modelo.Nome,
                IdMarca = modelo.IdMarca,
                NomeMarca = modelo.Marca?.Nome ?? "-"
            };

            return View(viewModel);
        }

        // GET: Modelos/Create
        public async Task<IActionResult> Create()
        {
            await CarregarMarcasSelectAsync();
            return View(new ModeloViewModel());
        }

        // POST: Modelos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ModeloViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var modelo = new Modelo
                    {
                        Nome = viewModel.Nome.Trim(),
                        IdMarca = viewModel.IdMarca
                    };

                    await _modeloService.AdicionarAsync(modelo);
                    TempData["Sucesso"] = "Modelo cadastrado com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            await CarregarMarcasSelectAsync(viewModel.IdMarca);
            return View(viewModel);
        }

        // GET: Modelos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var modelo = await _modeloService.ObterPorIdAsync(id.Value);
            if (modelo == null) return NotFound();

            var viewModel = new ModeloViewModel
            {
                Id = modelo.Id,
                Nome = modelo.Nome,
                IdMarca = modelo.IdMarca,
                NomeMarca = modelo.Marca?.Nome ?? "-"
            };

            await CarregarMarcasSelectAsync(modelo.IdMarca);
            return View(viewModel);
        }

        // POST: Modelos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ModeloViewModel viewModel)
        {
            if (id != viewModel.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var modelo = new Modelo
                    {
                        Id = viewModel.Id,
                        Nome = viewModel.Nome.Trim(),
                        IdMarca = viewModel.IdMarca
                    };

                    await _modeloService.AtualizarAsync(modelo);
                    TempData["Sucesso"] = "Modelo atualizado com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            await CarregarMarcasSelectAsync(viewModel.IdMarca);
            return View(viewModel);
        }

        // GET: Modelos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var modelo = await _modeloService.ObterPorIdAsync(id.Value);
            if (modelo == null) return NotFound();

            var viewModel = new ModeloViewModel
            {
                Id = modelo.Id,
                Nome = modelo.Nome,
                IdMarca = modelo.IdMarca,
                NomeMarca = modelo.Marca?.Nome ?? "-"
            };

            return View(viewModel);
        }

        // POST: Modelos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _modeloService.RemoverAsync(id);
                TempData["Sucesso"] = "Modelo excluído com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Não foi possível excluir o modelo: {ex.Message}";
                return await Delete(id);
            }
        }

        // POST: Modelos/CriarMarcaAjax
        [HttpPost]
        public async Task<IActionResult> CriarMarcaAjax([FromBody] CriarMarcaDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nome))
            {
                return Json(new { sucesso = false, mensagem = "O nome da marca é obrigatório." });
            }

            try
            {
                var novaMarca = new Marca { Nome = dto.Nome.Trim() };
                await _marcaService.AdicionarAsync(novaMarca);
                return Json(new { sucesso = true, id = novaMarca.Id, descricao = novaMarca.Nome });
            }
            catch (Exception ex)
            {
                return Json(new { sucesso = false, mensagem = ex.Message });
            }
        }

        private async Task CarregarMarcasSelectAsync(int? selecionado = null)
        {
            var marcas = await _marcaService.ObterTodosAsync();
            ViewBag.Marcas = new SelectList(marcas, "Id", "Nome", selecionado);
        }

        public class CriarMarcaDto
        {
            public string Nome { get; set; } = string.Empty;
        }
    }
}
