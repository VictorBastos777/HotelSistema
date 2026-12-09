using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using HotelSistema.BLL.Interfaces;
using HotelSistema.Model.Entities;
using HotelSistema.Web.Models;

namespace HotelSistema.Web.Controllers
{
    public class FormasPagamentoController : Controller
    {
        private readonly IFormaPagamentoService _formaPagamentoService;

        public FormasPagamentoController(IFormaPagamentoService formaPagamentoService)
        {
            _formaPagamentoService = formaPagamentoService;
        }

        // GET: FormasPagamento
        public async Task<IActionResult> Index()
        {
            var formas = await _formaPagamentoService.ObterTodosAsync();
            var viewModel = formas.Select(f => new FormaPagamentoViewModel
            {
                Id = f.Id,
                Descricao = f.Descricao,
                Ativo = f.Ativo == 1,
                QtdCompras = f.Nfes?.Count ?? 0
            }).ToList();

            return View(viewModel);
        }

        // GET: FormasPagamento/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var f = await _formaPagamentoService.ObterPorIdAsync(id.Value);
            if (f == null) return NotFound();

            var viewModel = new FormaPagamentoViewModel
            {
                Id = f.Id,
                Descricao = f.Descricao,
                Ativo = f.Ativo == 1,
                QtdCompras = f.Nfes?.Count ?? 0
            };

            return View(viewModel);
        }

        // GET: FormasPagamento/Create
        public IActionResult Create()
        {
            return View(new FormaPagamentoViewModel { Ativo = true });
        }

        // POST: FormasPagamento/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FormaPagamentoViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var entidade = new FormaPagamento
                    {
                        Descricao = viewModel.Descricao.Trim(),
                        Ativo = viewModel.Ativo ? 1 : 0
                    };

                    await _formaPagamentoService.AdicionarAsync(entidade);
                    TempData["Sucesso"] = "Forma de pagamento cadastrada com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.InnerException?.Message ?? ex.Message);
                }
            }

            return View(viewModel);
        }

        // GET: FormasPagamento/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var f = await _formaPagamentoService.ObterPorIdAsync(id.Value);
            if (f == null) return NotFound();

            var viewModel = new FormaPagamentoViewModel
            {
                Id = f.Id,
                Descricao = f.Descricao,
                Ativo = f.Ativo == 1,
                QtdCompras = f.Nfes?.Count ?? 0
            };

            return View(viewModel);
        }

        // POST: FormasPagamento/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, FormaPagamentoViewModel viewModel)
        {
            if (id != viewModel.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var entidade = new FormaPagamento
                    {
                        Id = viewModel.Id,
                        Descricao = viewModel.Descricao.Trim(),
                        Ativo = viewModel.Ativo ? 1 : 0
                    };

                    await _formaPagamentoService.AtualizarAsync(entidade);
                    TempData["Sucesso"] = "Forma de pagamento atualizada com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.InnerException?.Message ?? ex.Message);
                }
            }

            return View(viewModel);
        }

        // GET: FormasPagamento/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var f = await _formaPagamentoService.ObterPorIdAsync(id.Value);
            if (f == null) return NotFound();

            var viewModel = new FormaPagamentoViewModel
            {
                Id = f.Id,
                Descricao = f.Descricao,
                Ativo = f.Ativo == 1,
                QtdCompras = f.Nfes?.Count ?? 0
            };

            return View(viewModel);
        }

        // POST: FormasPagamento/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _formaPagamentoService.RemoverAsync(id);
                TempData["Sucesso"] = "Forma de pagamento excluída com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = ex.InnerException?.Message ?? ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        public class CriarFormaPagamentoAjaxModel
        {
            public string Descricao { get; set; } = string.Empty;
            public bool Ativo { get; set; } = true;
        }

        // POST: FormasPagamento/CriarFormaPagamentoAjax
        [HttpPost]
        public async Task<IActionResult> CriarFormaPagamentoAjax([FromBody] CriarFormaPagamentoAjaxModel? model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Descricao))
            {
                return Json(new { sucesso = false, mensagem = "A descrição da forma de pagamento é obrigatória." });
            }

            try
            {
                var nova = new FormaPagamento
                {
                    Descricao = model.Descricao.Trim(),
                    Ativo = model.Ativo ? 1 : 0
                };

                await _formaPagamentoService.AdicionarAsync(nova);

                return Json(new
                {
                    sucesso = true,
                    id = nova.Id,
                    descricao = nova.Descricao,
                    ativo = nova.Ativo == 1
                });
            }
            catch (Exception ex)
            {
                return Json(new { sucesso = false, mensagem = ex.InnerException?.Message ?? ex.Message });
            }
        }
    }
}
