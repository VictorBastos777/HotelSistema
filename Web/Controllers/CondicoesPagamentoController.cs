using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using HotelSistema.BLL.Interfaces;
using HotelSistema.Model.Entities;
using HotelSistema.Web.Models;

namespace HotelSistema.Web.Controllers
{
    public class CondicoesPagamentoController : Controller
    {
        private readonly ICondicaoPagamentoService _condicaoService;
        private readonly IFormaPagamentoService _formaPagamentoService;

        public CondicoesPagamentoController(
            ICondicaoPagamentoService condicaoService,
            IFormaPagamentoService formaPagamentoService)
        {
            _condicaoService = condicaoService;
            _formaPagamentoService = formaPagamentoService;
        }

        private async Task CarregarFormasPagamentoAsync()
        {
            var formas = await _formaPagamentoService.ObterAtivosAsync();
            ViewBag.FormasPagamentoLista = formas.ToList();
        }

        // GET: CondicoesPagamento
        public async Task<IActionResult> Index()
        {
            var condicoes = await _condicaoPagamentoServiceListAsync();
            return View(condicoes);
        }

        private async Task<List<CondicaoPagamentoViewModel>> _condicaoPagamentoServiceListAsync()
        {
            var condicoes = await _condicaoService.ObterTodosAsync();
            return condicoes.Select(MapearParaViewModel).ToList();
        }

        // GET: CondicoesPagamento/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var c = await _condicaoService.ObterPorIdAsync(id.Value);
            if (c == null) return NotFound();

            return View(MapearParaViewModel(c));
        }

        // GET: CondicoesPagamento/Create
        public async Task<IActionResult> Create()
        {
            await CarregarFormasPagamentoAsync();
            var model = new CondicaoPagamentoViewModel
            {
                QtdParcelas = 1,
                Ativo = true,
                Desconto = 0m,
                Multa = 0m,
                Juros = 0m,
                Parcelas = new List<CondicaoParcelaViewModel>
                {
                    new CondicaoParcelaViewModel
                    {
                        NumeroParcela = 1,
                        Percentual = 100m,
                        DiasVencimento = 30
                    }
                }
            };
            return View(model);
        }

        // POST: CondicoesPagamento/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CondicaoPagamentoViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var entidade = MapearParaEntidade(viewModel);
                    await _condicaoService.AdicionarAsync(entidade);
                    TempData["Sucesso"] = "Condição de pagamento cadastrada com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.InnerException?.Message ?? ex.Message);
                }
            }

            await CarregarFormasPagamentoAsync();
            return View(viewModel);
        }

        // GET: CondicoesPagamento/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var c = await _condicaoService.ObterPorIdAsync(id.Value);
            if (c == null) return NotFound();

            await CarregarFormasPagamentoAsync();
            return View(MapearParaViewModel(c));
        }

        // POST: CondicoesPagamento/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CondicaoPagamentoViewModel viewModel)
        {
            if (id != viewModel.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var entidade = MapearParaEntidade(viewModel);
                    entidade.Id = viewModel.Id;
                    await _condicaoService.AtualizarAsync(entidade);
                    TempData["Sucesso"] = "Condição de pagamento atualizada com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.InnerException?.Message ?? ex.Message);
                }
            }

            await CarregarFormasPagamentoAsync();
            return View(viewModel);
        }

        // GET: CondicoesPagamento/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var c = await _condicaoService.ObterPorIdAsync(id.Value);
            if (c == null) return NotFound();

            return View(MapearParaViewModel(c));
        }

        // POST: CondicoesPagamento/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _condicaoService.RemoverAsync(id);
                TempData["Sucesso"] = "Condição de pagamento excluída com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = ex.InnerException?.Message ?? ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: CondicoesPagamento/CriarCondicaoPagamentoAjax
        [HttpPost]
        public async Task<IActionResult> CriarCondicaoPagamentoAjax([FromBody] CondicaoPagamentoViewModel? model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Descricao))
            {
                return Json(new { sucesso = false, mensagem = "A descrição da condição de pagamento é obrigatória." });
            }

            try
            {
                var entidade = MapearParaEntidade(model);
                var nova = await _condicaoService.AdicionarAsync(entidade);

                return Json(new
                {
                    sucesso = true,
                    id = nova.Id,
                    descricao = nova.Descricao,
                    descricaoCompleta = $"{nova.Id} - {nova.Descricao} ({nova.QtdParcelas}x)",
                    ativo = nova.Ativo == 1
                });
            }
            catch (Exception ex)
            {
                return Json(new { sucesso = false, mensagem = ex.InnerException?.Message ?? ex.Message });
            }
        }

        private static CondicaoPagamentoViewModel MapearParaViewModel(CondicaoPagamento c)
        {
            var parcelas = c.Parcelas?
                .OrderBy(p => p.NumeroParcela)
                .Select(p => new CondicaoParcelaViewModel
                {
                    NumeroParcela = p.NumeroParcela,
                    Percentual = p.Percentual,
                    DiasVencimento = p.DiasVencimento,
                    IdFormaPagamento = p.IdFormaPagamento,
                    NomeFormaPagamento = p.FormaPagamento?.Descricao ?? "-"
                })
                .ToList() ?? new List<CondicaoParcelaViewModel>();

            if (!parcelas.Any())
            {
                int qtd = c.QtdParcelas > 0 ? c.QtdParcelas : 1;
                decimal percBase = Math.Round(100m / qtd, 2);
                decimal acum = 0m;
                for (int i = 1; i <= qtd; i++)
                {
                    decimal perc = (i == qtd) ? (100m - acum) : percBase;
                    acum += perc;
                    parcelas.Add(new CondicaoParcelaViewModel
                    {
                        NumeroParcela = i,
                        Percentual = perc,
                        DiasVencimento = i * 30,
                        NomeFormaPagamento = "-"
                    });
                }
            }

            return new CondicaoPagamentoViewModel
            {
                Id = c.Id,
                Descricao = c.Descricao,
                QtdParcelas = c.QtdParcelas > 0 ? c.QtdParcelas : parcelas.Count,
                Ativo = c.Ativo == 1,
                Desconto = c.Desconto,
                Multa = c.Multa,
                Juros = c.Juros,
                Parcelas = parcelas
            };
        }

        private static CondicaoPagamento MapearParaEntidade(CondicaoPagamentoViewModel vm)
        {
            var listaParcelasVm = vm.Parcelas ?? new List<CondicaoParcelaViewModel>();

            if (!string.IsNullOrWhiteSpace(vm.ParcelasJson))
            {
                var deserializadas = System.Text.Json.JsonSerializer.Deserialize<List<CondicaoParcelaViewModel>>(
                    vm.ParcelasJson,
                    new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (deserializadas != null && deserializadas.Any())
                {
                    listaParcelasVm = deserializadas;
                }
            }

            var parcelas = listaParcelasVm
                .Select((p, idx) => new CondicaoPagamentoParcela
                {
                    NumeroParcela = p.NumeroParcela > 0 ? p.NumeroParcela : (idx + 1),
                    Percentual = p.Percentual,
                    DiasVencimento = p.DiasVencimento,
                    IdFormaPagamento = p.IdFormaPagamento > 0 ? p.IdFormaPagamento : null
                })
                .ToList();

            return new CondicaoPagamento
            {
                Id = vm.Id,
                Descricao = vm.Descricao.Trim(),
                QtdParcelas = parcelas.Any() ? parcelas.Count : (vm.QtdParcelas > 0 ? vm.QtdParcelas : 1),
                Ativo = vm.Ativo ? 1 : 0,
                Desconto = vm.Desconto,
                Multa = vm.Multa,
                Juros = vm.Juros,
                Parcelas = parcelas
            };
        }
    }
}
