using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using HotelSistema.BLL.Interfaces;
using HotelSistema.Model.Entities;
using HotelSistema.Web.Models;

namespace HotelSistema.Web.Controllers
{
    public class GruposController : Controller
    {
        private readonly IGrupoProdutoService _grupoService;

        public GruposController(IGrupoProdutoService grupoService)
        {
            _grupoService = grupoService;
        }

        // GET: Grupos
        public async Task<IActionResult> Index()
        {
            var grupos = await _grupoService.ObterTodosAsync();
            var viewModel = grupos.Select(g => new GrupoProdutoViewModel
            {
                Id = g.Id,
                Nome = g.Nome,
                QtdProdutos = g.Produtos?.Count ?? 0
            }).OrderBy(g => g.Nome).ToList();

            return View(viewModel);
        }

        // GET: Grupos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var grupo = await _grupoService.ObterPorIdAsync(id.Value);
            if (grupo == null) return NotFound();

            var viewModel = new GrupoProdutoViewModel
            {
                Id = grupo.Id,
                Nome = grupo.Nome,
                QtdProdutos = grupo.Produtos?.Count ?? 0
            };

            ViewBag.Produtos = grupo.Produtos?.OrderBy(p => p.Descricao).ToList();
            return View(viewModel);
        }

        // GET: Grupos/Create
        public IActionResult Create()
        {
            return View(new GrupoProdutoViewModel());
        }

        // POST: Grupos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GrupoProdutoViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var grupo = new GrupoProduto
                    {
                        Nome = viewModel.Nome.Trim()
                    };

                    await _grupoService.AdicionarAsync(grupo);
                    TempData["Sucesso"] = "Grupo cadastrado com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            return View(viewModel);
        }

        // GET: Grupos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var grupo = await _grupoService.ObterPorIdAsync(id.Value);
            if (grupo == null) return NotFound();

            var viewModel = new GrupoProdutoViewModel
            {
                Id = grupo.Id,
                Nome = grupo.Nome,
                QtdProdutos = grupo.Produtos?.Count ?? 0
            };

            return View(viewModel);
        }

        // POST: Grupos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, GrupoProdutoViewModel viewModel)
        {
            if (id != viewModel.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var grupo = new GrupoProduto
                    {
                        Id = viewModel.Id,
                        Nome = viewModel.Nome.Trim()
                    };

                    await _grupoService.AtualizarAsync(grupo);
                    TempData["Sucesso"] = "Grupo atualizado com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            return View(viewModel);
        }

        // GET: Grupos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var grupo = await _grupoService.ObterPorIdAsync(id.Value);
            if (grupo == null) return NotFound();

            var viewModel = new GrupoProdutoViewModel
            {
                Id = grupo.Id,
                Nome = grupo.Nome,
                QtdProdutos = grupo.Produtos?.Count ?? 0
            };

            return View(viewModel);
        }

        // POST: Grupos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _grupoService.RemoverAsync(id);
                TempData["Sucesso"] = "Grupo excluído com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Não foi possível excluir o grupo: {ex.Message}";
                return await Delete(id);
            }
        }

        // POST: Grupos/CriarGrupoAjax
        [HttpPost]
        public async Task<IActionResult> CriarGrupoAjax([FromBody] CriarGrupoDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto?.Nome))
            {
                return Json(new { sucesso = false, mensagem = "O nome do grupo é obrigatório." });
            }

            try
            {
                var grupo = new GrupoProduto { Nome = dto.Nome.Trim() };
                await _grupoService.AdicionarAsync(grupo);
                return Json(new { sucesso = true, id = grupo.Id, descricao = grupo.Nome });
            }
            catch (Exception ex)
            {
                return Json(new { sucesso = false, mensagem = ex.Message });
            }
        }

        public class CriarGrupoDto
        {
            public string Nome { get; set; } = string.Empty;
        }
    }
}
