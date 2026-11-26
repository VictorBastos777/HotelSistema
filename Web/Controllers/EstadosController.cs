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
    public class EstadosController : Controller
    {
        private readonly IEstadoService _estadoService;
        private readonly IPaisService _paisService;

        public EstadosController(IEstadoService estadoService, IPaisService paisService)
        {
            _estadoService = estadoService;
            _paisService = paisService;
        }

        private async Task CarregarPaisesViewBag(int? paisSelecionado = null)
        {
            var paises = await _paisService.ObterTodosAsync();
            var lista = paises.Select(p => new
            {
                Id = p.Id,
                Descricao = !string.IsNullOrEmpty(p.Uf) ? $"{p.Id} - {p.Nome} ({p.Uf})" : $"{p.Id} - {p.Nome}"
            }).OrderBy(p => p.Descricao);

            ViewBag.Paises = new SelectList(lista, "Id", "Descricao", paisSelecionado);
        }

        // GET: Estados
        public async Task<IActionResult> Index()
        {
            var estados = await _estadoService.ObterTodosAsync();
            var viewModel = estados.Select(e => new EstadoViewModel
            {
                Id = e.Id,
                Nome = e.Nome,
                Uf = e.Uf,
                PaisId = e.PaisId,
                NomePais = e.Pais?.Nome ?? "Não informado",
                QtdCidades = e.Cidades?.Count ?? 0
            }).OrderBy(e => e.Nome).ToList();

            return View(viewModel);
        }

        // GET: Estados/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var estado = await _estadoService.ObterPorIdAsync(id.Value);
            if (estado == null) return NotFound();

            var viewModel = new EstadoViewModel
            {
                Id = estado.Id,
                Nome = estado.Nome,
                Uf = estado.Uf,
                PaisId = estado.PaisId,
                NomePais = estado.Pais?.Nome ?? "Não informado",
                QtdCidades = estado.Cidades?.Count ?? 0
            };

            ViewBag.Cidades = estado.Cidades?.OrderBy(c => c.nome).ToList();
            return View(viewModel);
        }

        // GET: Estados/Create
        public async Task<IActionResult> Create()
        {
            await CarregarPaisesViewBag();
            return View(new EstadoViewModel());
        }

        // POST: Estados/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EstadoViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var estado = new Estado
                    {
                        Nome = viewModel.Nome.Trim(),
                        Uf = viewModel.Uf.Trim().ToUpper(),
                        PaisId = viewModel.PaisId
                    };

                    await _estadoService.AdicionarAsync(estado);
                    TempData["Sucesso"] = "Estado cadastrado com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            await CarregarPaisesViewBag(viewModel.PaisId);
            return View(viewModel);
        }

        // GET: Estados/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var estado = await _estadoService.ObterPorIdAsync(id.Value);
            if (estado == null) return NotFound();

            var viewModel = new EstadoViewModel
            {
                Id = estado.Id,
                Nome = estado.Nome,
                Uf = estado.Uf,
                PaisId = estado.PaisId
            };

            await CarregarPaisesViewBag(viewModel.PaisId);
            return View(viewModel);
        }

        // POST: Estados/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EstadoViewModel viewModel)
        {
            if (id != viewModel.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var estado = new Estado
                    {
                        Id = viewModel.Id,
                        Nome = viewModel.Nome.Trim(),
                        Uf = viewModel.Uf.Trim().ToUpper(),
                        PaisId = viewModel.PaisId
                    };

                    await _estadoService.AtualizarAsync(estado);
                    TempData["Sucesso"] = "Estado atualizado com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            await CarregarPaisesViewBag(viewModel.PaisId);
            return View(viewModel);
        }

        // GET: Estados/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var estado = await _estadoService.ObterPorIdAsync(id.Value);
            if (estado == null) return NotFound();

            var viewModel = new EstadoViewModel
            {
                Id = estado.Id,
                Nome = estado.Nome,
                Uf = estado.Uf,
                PaisId = estado.PaisId,
                NomePais = estado.Pais?.Nome ?? "Não informado",
                QtdCidades = estado.Cidades?.Count ?? 0
            };

            return View(viewModel);
        }

        // POST: Estados/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _estadoService.RemoverAsync(id);
                TempData["Sucesso"] = "Estado excluído com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Não foi possível excluir o estado: {ex.Message}";
                return RedirectToAction(nameof(Delete), new { id });
            }
        }

        #region AJAX Modal Criar País
        public class CriarPaisModalModel
        {
            public string Nome { get; set; } = string.Empty;
            public string Uf { get; set; } = string.Empty;
        }

        [HttpPost]
        public async Task<IActionResult> CriarPaisAjax([FromBody] CriarPaisModalModel model)
        {
            if (string.IsNullOrWhiteSpace(model?.Nome))
                return BadRequest(new { success = false, message = "O nome do país é obrigatório." });

            try
            {
                var pais = new Pais
                {
                    Nome = model.Nome.Trim(),
                    Uf = (model.Uf ?? "").Trim().ToUpper()
                };

                await _paisService.AdicionarAsync(pais);

                return Json(new
                {
                    success = true,
                    id = pais.Id,
                    nome = pais.Nome,
                    uf = pais.Uf,
                    descricao = !string.IsNullOrEmpty(pais.Uf) ? $"{pais.Id} - {pais.Nome} ({pais.Uf})" : $"{pais.Id} - {pais.Nome}"
                });
            }
            catch (Exception ex)
            {
                var errorMsg = ex.InnerException?.Message ?? ex.Message;
                return BadRequest(new { success = false, message = errorMsg });
            }
        }
        #endregion
    }
}
