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
    public class CidadesController : Controller
    {
        private readonly ICidadeService _cidadeService;
        private readonly IEstadoService _estadoService;
        private readonly IPaisService _paisService;

        public CidadesController(
            ICidadeService cidadeService, 
            IEstadoService estadoService, 
            IPaisService paisService)
        {
            _cidadeService = cidadeService;
            _estadoService = estadoService;
            _paisService = paisService;
        }

        private async Task CarregarEstadosViewBag(int? estadoSelecionado = null)
        {
            var estados = await _estadoService.ObterTodosAsync();
            var lista = estados.Select(e => new
            {
                Id = e.Id,
                Descricao = $"{e.Id} - {e.Nome} ({e.Uf})" + (e.Pais != null ? $" - {e.Pais.Nome}" : "")
            }).OrderBy(e => e.Descricao);

            ViewBag.Estados = new SelectList(lista, "Id", "Descricao", estadoSelecionado);
        }

        private async Task CarregarPaisesViewBag()
        {
            var paises = await _paisService.ObterTodosAsync();
            var lista = paises.Select(p => new
            {
                Id = p.Id,
                Descricao = !string.IsNullOrEmpty(p.Uf) ? $"{p.Id} - {p.Nome} ({p.Uf})" : $"{p.Id} - {p.Nome}"
            }).OrderBy(p => p.Descricao);

            ViewBag.Paises = new SelectList(lista, "Id", "Descricao");
        }

        // GET: Cidades
        public async Task<IActionResult> Index()
        {
            var cidades = await _cidadeService.ObterTodosAsync();
            var viewModel = cidades.Select(c => new CidadeViewModel
            {
                Id = c.id,
                Nome = c.nome,
                EstadoId = c.EstadoId,
                NomeEstado = c.Estado?.Nome ?? "Não informado",
                UfEstado = c.Estado?.Uf ?? "-",
                NomePais = c.Estado?.Pais?.Nome ?? "-"
            }).OrderBy(c => c.Nome).ToList();

            return View(viewModel);
        }

        // GET: Cidades/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var cidade = await _cidadeService.ObterPorIdAsync(id.Value);
            if (cidade == null) return NotFound();

            var viewModel = new CidadeViewModel
            {
                Id = cidade.id,
                Nome = cidade.nome,
                EstadoId = cidade.EstadoId,
                NomeEstado = cidade.Estado?.Nome ?? "Não informado",
                UfEstado = cidade.Estado?.Uf ?? "-",
                NomePais = cidade.Estado?.Pais?.Nome ?? "-"
            };

            return View(viewModel);
        }

        // GET: Cidades/Create
        public async Task<IActionResult> Create()
        {
            await CarregarEstadosViewBag();
            await CarregarPaisesViewBag();
            return View(new CidadeViewModel());
        }

        // POST: Cidades/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CidadeViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var cidade = new Cidade
                    {
                        nome = viewModel.Nome.Trim(),
                        EstadoId = viewModel.EstadoId
                    };

                    await _cidadeService.AdicionarAsync(cidade);
                    TempData["Sucesso"] = "Cidade cadastrada com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            await CarregarEstadosViewBag(viewModel.EstadoId);
            await CarregarPaisesViewBag();
            return View(viewModel);
        }

        // GET: Cidades/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var cidade = await _cidadeService.ObterPorIdAsync(id.Value);
            if (cidade == null) return NotFound();

            var viewModel = new CidadeViewModel
            {
                Id = cidade.id,
                Nome = cidade.nome,
                EstadoId = cidade.EstadoId
            };

            await CarregarEstadosViewBag(viewModel.EstadoId);
            await CarregarPaisesViewBag();
            return View(viewModel);
        }

        // POST: Cidades/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CidadeViewModel viewModel)
        {
            if (id != viewModel.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var cidade = new Cidade
                    {
                        id = viewModel.Id,
                        nome = viewModel.Nome.Trim(),
                        EstadoId = viewModel.EstadoId
                    };

                    await _cidadeService.AtualizarAsync(cidade);
                    TempData["Sucesso"] = "Cidade atualizada com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            await CarregarEstadosViewBag(viewModel.EstadoId);
            await CarregarPaisesViewBag();
            return View(viewModel);
        }

        // GET: Cidades/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var cidade = await _cidadeService.ObterPorIdAsync(id.Value);
            if (cidade == null) return NotFound();

            var viewModel = new CidadeViewModel
            {
                Id = cidade.id,
                Nome = cidade.nome,
                EstadoId = cidade.EstadoId,
                NomeEstado = cidade.Estado?.Nome ?? "Não informado",
                UfEstado = cidade.Estado?.Uf ?? "-",
                NomePais = cidade.Estado?.Pais?.Nome ?? "-"
            };

            return View(viewModel);
        }

        // POST: Cidades/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _cidadeService.RemoverAsync(id);
                TempData["Sucesso"] = "Cidade excluída com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Não foi possível excluir a cidade: {ex.Message}";
                return RedirectToAction(nameof(Delete), new { id });
            }
        }

        #region AJAX Modais (Criar Estado / Criar País)
        public class CriarEstadoModalModel
        {
            public string Nome { get; set; } = string.Empty;
            public string Uf { get; set; } = string.Empty;
            public int PaisId { get; set; }
        }

        public class CriarPaisModalModel
        {
            public string Nome { get; set; } = string.Empty;
            public string Uf { get; set; } = string.Empty;
        }

        [HttpPost]
        public async Task<IActionResult> CriarEstadoAjax([FromBody] CriarEstadoModalModel model)
        {
            if (string.IsNullOrWhiteSpace(model?.Nome))
                return BadRequest(new { success = false, message = "O nome do estado é obrigatório." });

            if (string.IsNullOrWhiteSpace(model.Uf))
                return BadRequest(new { success = false, message = "A sigla/UF é obrigatória." });

            if (model.PaisId <= 0)
                return BadRequest(new { success = false, message = "Selecione um país válido." });

            try
            {
                var estado = new Estado
                {
                    Nome = model.Nome.Trim(),
                    Uf = model.Uf.Trim().ToUpper(),
                    PaisId = model.PaisId
                };

                await _estadoService.AdicionarAsync(estado);
                var pais = await _paisService.ObterPorIdAsync(model.PaisId);

                return Json(new
                {
                    success = true,
                    id = estado.Id,
                    nome = estado.Nome,
                    uf = estado.Uf,
                    descricao = $"{estado.Id} - {estado.Nome} ({estado.Uf})" + (pais != null ? $" - {pais.Nome}" : "")
                });
            }
            catch (Exception ex)
            {
                var errorMsg = ex.InnerException?.Message ?? ex.Message;
                return BadRequest(new { success = false, message = errorMsg });
            }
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
