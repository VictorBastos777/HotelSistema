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
    public class ProdutosController : Controller
    {
        private readonly IProdutoService _produtoService;
        private readonly IMarcaService _marcaService;
        private readonly IGrupoProdutoService _grupoService;
        private readonly IUnidadeMedidaService _unidadeService;

        public ProdutosController(
            IProdutoService produtoService,
            IMarcaService marcaService,
            IGrupoProdutoService grupoService,
            IUnidadeMedidaService unidadeService)
        {
            _produtoService = produtoService;
            _marcaService = marcaService;
            _grupoService = grupoService;
            _unidadeService = unidadeService;
        }

        private async Task CarregarViewBags(int? marcaId = null, int? grupoId = null, int? unidadeId = null)
        {
            var marcas = await _marcaService.ObterTodosAsync();
            var grupos = await _grupoService.ObterTodosAsync();
            var unidades = await _unidadeService.ObterTodosAsync();

            ViewBag.Marcas = new SelectList(marcas.Select(m => new { Id = m.Id, Nome = $"{m.Id} - {m.Nome}" }), "Id", "Nome", marcaId);
            ViewBag.Grupos = new SelectList(grupos.Select(g => new { Id = g.Id, Nome = $"{g.Id} - {g.Nome}" }), "Id", "Nome", grupoId);
            ViewBag.Unidades = new SelectList(unidades.Select(u => new { 
                Id = u.Id, 
                Nome = string.IsNullOrEmpty(u.Descricao) ? u.Sigla : $"{u.Sigla} - {u.Descricao}" 
            }), "Id", "Nome", unidadeId);
        }

        // GET: Produtos
        public async Task<IActionResult> Index()
        {
            var produtos = await _produtoService.ObterTodosAsync();
            var viewModel = produtos.Select(p => new ProdutoViewModel
            {
                Id = p.Id,
                Descricao = p.Descricao,
                CodigoBarras = p.CodigoBarras,
                IdMarca = p.IdMarca,
                NomeMarca = p.Marca?.Nome ?? "-",
                IdGrupo = p.IdGrupo,
                NomeGrupo = p.Grupo?.Nome ?? "-",
                IdUnidade = p.IdUnidade,
                SiglaUnidade = p.UnidadeMedida?.Sigla ?? "-",
                PesoBruto = p.PesoBruto,
                PesoLiquido = p.PesoLiquido,
                PrecoCompra = p.PrecoCompra ?? 0,
                PrecoVenda = p.PrecoVenda ?? 0,
                CustoMedio = p.CustoMedio,
                Saldo = p.Saldo
            }).ToList();

            return View(viewModel);
        }

        // GET: Produtos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var p = await _produtoService.ObterPorIdAsync(id.Value);
            if (p == null) return NotFound();

            var viewModel = new ProdutoViewModel
            {
                Id = p.Id,
                Descricao = p.Descricao,
                CodigoBarras = p.CodigoBarras,
                IdMarca = p.IdMarca,
                NomeMarca = p.Marca?.Nome ?? "-",
                IdGrupo = p.IdGrupo,
                NomeGrupo = p.Grupo?.Nome ?? "-",
                IdUnidade = p.IdUnidade,
                SiglaUnidade = p.UnidadeMedida?.Sigla ?? "-",
                PesoBruto = p.PesoBruto,
                PesoLiquido = p.PesoLiquido,
                PrecoCompra = p.PrecoCompra ?? 0,
                PrecoVenda = p.PrecoVenda ?? 0,
                CustoMedio = p.CustoMedio,
                Saldo = p.Saldo
            };

            return View(viewModel);
        }

        // GET: Produtos/Create
        public async Task<IActionResult> Create()
        {
            await CarregarViewBags();
            return View(new ProdutoViewModel
            {
                PesoBruto = 0,
                PesoLiquido = 0,
                PrecoCompra = 0,
                PrecoVenda = 0,
                CustoMedio = 0,
                Saldo = 0
            });
        }

        // POST: Produtos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProdutoViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var produto = new Produto
                    {
                        Descricao = viewModel.Descricao.Trim(),
                        CodigoBarras = string.IsNullOrWhiteSpace(viewModel.CodigoBarras) ? null : viewModel.CodigoBarras.Trim(),
                        IdMarca = viewModel.IdMarca,
                        IdGrupo = viewModel.IdGrupo,
                        IdUnidade = viewModel.IdUnidade,
                        PesoBruto = viewModel.PesoBruto ?? 0,
                        PesoLiquido = viewModel.PesoLiquido ?? 0,
                        PrecoCompra = viewModel.PrecoCompra,
                        PrecoVenda = viewModel.PrecoVenda,
                        CustoMedio = viewModel.CustoMedio ?? viewModel.PrecoCompra,
                        Saldo = viewModel.Saldo ?? 0
                    };

                    await _produtoService.AdicionarAsync(produto);
                    TempData["Sucesso"] = "Produto cadastrado com sucesso no estoque!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            await CarregarViewBags(viewModel.IdMarca, viewModel.IdGrupo, viewModel.IdUnidade);
            return View(viewModel);
        }

        // GET: Produtos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var p = await _produtoService.ObterPorIdAsync(id.Value);
            if (p == null) return NotFound();

            var viewModel = new ProdutoViewModel
            {
                Id = p.Id,
                Descricao = p.Descricao,
                CodigoBarras = p.CodigoBarras,
                IdMarca = p.IdMarca,
                NomeMarca = p.Marca?.Nome,
                IdGrupo = p.IdGrupo,
                NomeGrupo = p.Grupo?.Nome,
                IdUnidade = p.IdUnidade,
                SiglaUnidade = p.UnidadeMedida?.Sigla,
                PesoBruto = p.PesoBruto,
                PesoLiquido = p.PesoLiquido,
                PrecoCompra = p.PrecoCompra ?? 0,
                PrecoVenda = p.PrecoVenda ?? 0,
                CustoMedio = p.CustoMedio,
                Saldo = p.Saldo
            };

            await CarregarViewBags(viewModel.IdMarca, viewModel.IdGrupo, viewModel.IdUnidade);
            return View(viewModel);
        }

        // POST: Produtos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProdutoViewModel viewModel)
        {
            if (id != viewModel.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var produto = new Produto
                    {
                        Id = viewModel.Id,
                        Descricao = viewModel.Descricao.Trim(),
                        CodigoBarras = string.IsNullOrWhiteSpace(viewModel.CodigoBarras) ? null : viewModel.CodigoBarras.Trim(),
                        IdMarca = viewModel.IdMarca,
                        IdGrupo = viewModel.IdGrupo,
                        IdUnidade = viewModel.IdUnidade,
                        PesoBruto = viewModel.PesoBruto ?? 0,
                        PesoLiquido = viewModel.PesoLiquido ?? 0,
                        PrecoCompra = viewModel.PrecoCompra,
                        PrecoVenda = viewModel.PrecoVenda,
                        CustoMedio = viewModel.CustoMedio ?? viewModel.PrecoCompra,
                        Saldo = viewModel.Saldo ?? 0
                    };

                    await _produtoService.AtualizarAsync(produto);
                    TempData["Sucesso"] = "Produto atualizado com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            await CarregarViewBags(viewModel.IdMarca, viewModel.IdGrupo, viewModel.IdUnidade);
            return View(viewModel);
        }

        // GET: Produtos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var p = await _produtoService.ObterPorIdAsync(id.Value);
            if (p == null) return NotFound();

            var viewModel = new ProdutoViewModel
            {
                Id = p.Id,
                Descricao = p.Descricao,
                CodigoBarras = p.CodigoBarras,
                IdMarca = p.IdMarca,
                NomeMarca = p.Marca?.Nome ?? "-",
                IdGrupo = p.IdGrupo,
                NomeGrupo = p.Grupo?.Nome ?? "-",
                IdUnidade = p.IdUnidade,
                SiglaUnidade = p.UnidadeMedida?.Sigla ?? "-",
                PrecoVenda = p.PrecoVenda ?? 0,
                Saldo = p.Saldo
            };

            return View(viewModel);
        }

        // POST: Produtos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _produtoService.RemoverAsync(id);
                TempData["Sucesso"] = "Produto removido com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Não foi possível excluir o produto: {ex.Message}";
                return await Delete(id);
            }
        }

        #region AJAX Modais (Marca, Grupo, Unidade)

        public class CriarMarcaAjaxModel
        {
            public string Nome { get; set; } = string.Empty;
        }

        public class CriarGrupoAjaxModel
        {
            public string Nome { get; set; } = string.Empty;
        }

        public class CriarUnidadeAjaxModel
        {
            public string Sigla { get; set; } = string.Empty;
            public string? Descricao { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> CriarMarcaAjax([FromBody] CriarMarcaAjaxModel model)
        {
            if (string.IsNullOrWhiteSpace(model?.Nome))
                return Json(new { sucesso = false, mensagem = "O nome da marca é obrigatório." });

            try
            {
                var marca = new Marca { Nome = model.Nome.Trim() };
                await _marcaService.AdicionarAsync(marca);

                return Json(new { 
                    sucesso = true, 
                    id = marca.Id, 
                    descricao = $"{marca.Id} - {marca.Nome}" 
                });
            }
            catch (Exception ex)
            {
                return Json(new { sucesso = false, mensagem = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CriarGrupoAjax([FromBody] CriarGrupoAjaxModel model)
        {
            if (string.IsNullOrWhiteSpace(model?.Nome))
                return Json(new { sucesso = false, mensagem = "O nome do grupo é obrigatório." });

            try
            {
                var grupo = new GrupoProduto { Nome = model.Nome.Trim() };
                await _grupoService.AdicionarAsync(grupo);

                return Json(new { 
                    sucesso = true, 
                    id = grupo.Id, 
                    descricao = $"{grupo.Id} - {grupo.Nome}" 
                });
            }
            catch (Exception ex)
            {
                return Json(new { sucesso = false, mensagem = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CriarUnidadeAjax([FromBody] CriarUnidadeAjaxModel model)
        {
            if (string.IsNullOrWhiteSpace(model?.Sigla))
                return Json(new { sucesso = false, mensagem = "A sigla da unidade é obrigatória." });

            try
            {
                var unidade = new UnidadeMedida
                {
                    Sigla = model.Sigla.Trim().ToUpper(),
                    Descricao = model.Descricao?.Trim()
                };

                await _unidadeService.AdicionarAsync(unidade);

                string desc = string.IsNullOrEmpty(unidade.Descricao) 
                    ? unidade.Sigla 
                    : $"{unidade.Sigla} - {unidade.Descricao}";

                return Json(new { 
                    sucesso = true, 
                    id = unidade.Id, 
                    descricao = desc 
                });
            }
            catch (Exception ex)
            {
                return Json(new { sucesso = false, mensagem = ex.Message });
            }
        }

        #endregion
    }
}
