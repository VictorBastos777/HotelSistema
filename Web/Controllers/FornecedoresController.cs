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
    public class FornecedoresController : Controller
    {
        private readonly IFornecedorService _fornecedorService;
        private readonly ICidadeService _cidadeService;
        private readonly ICondicaoPagamentoService _condicaoPagamentoService;

        public FornecedoresController(IFornecedorService fornecedorService, ICidadeService cidadeService, ICondicaoPagamentoService condicaoPagamentoService)
        {
            _fornecedorService = fornecedorService;
            _cidadeService = cidadeService;
            _condicaoPagamentoService = condicaoPagamentoService;
        }

        // GET: Fornecedores
        public async Task<IActionResult> Index()
        {
            var fornecedores = await _fornecedorService.ObterTodosAsync();
            var viewModel = fornecedores.Select(f => new FornecedorViewModel
            {
                Id = f.Id,
                RazaoSocial = f.RazaoSocial ?? string.Empty,
                NomeFantasia = f.NomeFantasia ?? string.Empty,
                TipoPessoa = f.TipoPessoa ?? "Jurídica",
                Cnpj = f.Cnpj ?? string.Empty,
                InscricaoEstadual = f.InscricaoEstadual ?? string.Empty,
                Email = f.Email ?? string.Empty,
                Telefone = f.Telefone ?? string.Empty,
                Site = f.Site,
                Endereco = f.Endereco ?? string.Empty,
                Numero = f.Numero,
                Complemento = f.Complemento,
                Bairro = f.Bairro ?? string.Empty,
                Cep = f.Cep ?? string.Empty,
                IdCidade = f.IdCidade,
                NomeCidade = f.Cidade?.Nome ?? "-",
                Uf = f.Cidade?.Estado?.Uf ?? "-"
            }).ToList();

            return View(viewModel);
        }

        // GET: Fornecedores/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var f = await _fornecedorService.ObterPorIdAsync(id.Value);
            if (f == null) return NotFound();

            var viewModel = MapearParaViewModel(f);
            return View(viewModel);
        }

        // GET: Fornecedores/Create
        public async Task<IActionResult> Create()
        {
            await CarregarCombosSelectAsync();
            return View(new FornecedorViewModel());
        }

        // POST: Fornecedores/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FornecedorViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var fornecedor = new Fornecedor
                    {
                        RazaoSocial = viewModel.RazaoSocial.Trim(),
                        NomeFantasia = viewModel.NomeFantasia?.Trim(),
                        TipoPessoa = viewModel.TipoPessoa,
                        Cnpj = viewModel.Cnpj?.Trim(),
                        InscricaoEstadual = viewModel.InscricaoEstadual?.Trim(),
                        Email = viewModel.Email?.Trim(),
                        Telefone = viewModel.Telefone?.Trim(),
                        Site = viewModel.Site?.Trim(),
                        Endereco = viewModel.Endereco?.Trim(),
                        Numero = viewModel.Numero?.Trim(),
                        Complemento = viewModel.Complemento?.Trim(),
                        Bairro = viewModel.Bairro?.Trim(),
                        Cep = viewModel.Cep?.Trim(),
                        IdCidade = viewModel.IdCidade,
                        IdCondPagamento = viewModel.IdCondPagamento > 0 ? viewModel.IdCondPagamento : null,
                        LimiteCredito = viewModel.LimiteCredito ?? 0
                    };

                    await _fornecedorService.AdicionarAsync(fornecedor);
                    TempData["Sucesso"] = "Fornecedor cadastrado com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            await CarregarCombosSelectAsync(viewModel.IdCidade, viewModel.IdCondPagamento);
            return View(viewModel);
        }

        // POST: Fornecedores/CriarFornecedorAjax
        [HttpPost]
        public async Task<IActionResult> CriarFornecedorAjax([FromBody] FornecedorViewModel viewModel)
        {
            if (viewModel == null || string.IsNullOrWhiteSpace(viewModel.RazaoSocial))
            {
                return Json(new { sucesso = false, mensagem = "A Razão Social / Nome do fornecedor é obrigatória." });
            }

            try
            {
                var fornecedor = new Fornecedor
                {
                    RazaoSocial = viewModel.RazaoSocial.Trim(),
                    NomeFantasia = string.IsNullOrWhiteSpace(viewModel.NomeFantasia) ? viewModel.RazaoSocial.Trim() : viewModel.NomeFantasia.Trim(),
                    TipoPessoa = string.IsNullOrWhiteSpace(viewModel.TipoPessoa) ? "Jurídica" : viewModel.TipoPessoa,
                    Cnpj = viewModel.Cnpj?.Trim(),
                    InscricaoEstadual = viewModel.InscricaoEstadual?.Trim(),
                    Email = viewModel.Email?.Trim(),
                    Telefone = viewModel.Telefone?.Trim(),
                    Site = viewModel.Site?.Trim(),
                    Endereco = viewModel.Endereco?.Trim(),
                    Numero = viewModel.Numero?.Trim(),
                    Complemento = viewModel.Complemento?.Trim(),
                    Bairro = viewModel.Bairro?.Trim(),
                    Cep = viewModel.Cep?.Trim(),
                    IdCidade = viewModel.IdCidade > 0 ? viewModel.IdCidade : null,
                    IdCondPagamento = viewModel.IdCondPagamento > 0 ? viewModel.IdCondPagamento : null,
                    LimiteCredito = viewModel.LimiteCredito ?? 0
                };

                var novoFornecedor = await _fornecedorService.AdicionarAsync(fornecedor);

                return Json(new
                {
                    sucesso = true,
                    id = novoFornecedor.Id,
                    razaoSocial = novoFornecedor.RazaoSocial
                });
            }
            catch (Exception ex)
            {
                return Json(new { sucesso = false, mensagem = ex.InnerException?.Message ?? ex.Message });
            }
        }

        // GET: Fornecedores/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var f = await _fornecedorService.ObterPorIdAsync(id.Value);
            if (f == null) return NotFound();

            var viewModel = MapearParaViewModel(f);
            await CarregarCombosSelectAsync(viewModel.IdCidade, viewModel.IdCondPagamento);
            return View(viewModel);
        }

        // POST: Fornecedores/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, FornecedorViewModel viewModel)
        {
            if (id != viewModel.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var fornecedor = new Fornecedor
                    {
                        Id = viewModel.Id,
                        RazaoSocial = viewModel.RazaoSocial.Trim(),
                        NomeFantasia = viewModel.NomeFantasia?.Trim(),
                        TipoPessoa = viewModel.TipoPessoa,
                        Cnpj = viewModel.Cnpj?.Trim(),
                        InscricaoEstadual = viewModel.InscricaoEstadual?.Trim(),
                        Email = viewModel.Email?.Trim(),
                        Telefone = viewModel.Telefone?.Trim(),
                        Site = viewModel.Site?.Trim(),
                        Endereco = viewModel.Endereco?.Trim(),
                        Numero = viewModel.Numero?.Trim(),
                        Complemento = viewModel.Complemento?.Trim(),
                        Bairro = viewModel.Bairro?.Trim(),
                        Cep = viewModel.Cep?.Trim(),
                        IdCidade = viewModel.IdCidade,
                        IdCondPagamento = viewModel.IdCondPagamento > 0 ? viewModel.IdCondPagamento : null,
                        LimiteCredito = viewModel.LimiteCredito ?? 0
                    };

                    await _fornecedorService.AtualizarAsync(fornecedor);
                    TempData["Sucesso"] = "Fornecedor atualizado com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            await CarregarCombosSelectAsync(viewModel.IdCidade, viewModel.IdCondPagamento);
            return View(viewModel);
        }

        // GET: Fornecedores/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var f = await _fornecedorService.ObterPorIdAsync(id.Value);
            if (f == null) return NotFound();

            var viewModel = MapearParaViewModel(f);
            return View(viewModel);
        }

        // POST: Fornecedores/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _fornecedorService.RemoverAsync(id);
                TempData["Sucesso"] = "Fornecedor excluído com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Não foi possível excluir o fornecedor: {ex.Message}";
                return await Delete(id);
            }
        }

        private async Task CarregarCombosSelectAsync(int? idCidade = null, int? idCondPagamento = null)
        {
            var cidades = await _cidadeService.ObterTodosAsync();
            ViewBag.Cidades = new SelectList(cidades.Select(c => new
            {
                Id = c.Id,
                NomeFormatado = $"{c.Nome} - {c.Estado?.Uf ?? ""}"
            }), "Id", "NomeFormatado", idCidade);

            var condicoes = await _condicaoPagamentoService.ObterTodosAsync();
            ViewBag.CondicoesPagamento = new SelectList(condicoes.Where(cp => cp.Ativo == 1), "Id", "Descricao", idCondPagamento);
        }

        private static FornecedorViewModel MapearParaViewModel(Fornecedor f)
        {
            return new FornecedorViewModel
            {
                Id = f.Id,
                RazaoSocial = f.RazaoSocial ?? string.Empty,
                NomeFantasia = f.NomeFantasia ?? string.Empty,
                TipoPessoa = f.TipoPessoa ?? "Jurídica",
                Cnpj = f.Cnpj ?? string.Empty,
                InscricaoEstadual = f.InscricaoEstadual ?? string.Empty,
                Email = f.Email ?? string.Empty,
                Telefone = f.Telefone ?? string.Empty,
                Site = f.Site,
                Endereco = f.Endereco ?? string.Empty,
                Numero = f.Numero,
                Complemento = f.Complemento,
                Bairro = f.Bairro ?? string.Empty,
                Cep = f.Cep ?? string.Empty,
                IdCidade = f.IdCidade,
                NomeCidade = f.Cidade?.Nome ?? "-",
                Uf = f.Cidade?.Estado?.Uf ?? "-",
                IdCondPagamento = f.IdCondPagamento,
                NomeCondPagamento = f.CondicaoPagamento?.Descricao ?? "-",
                LimiteCredito = f.LimiteCredito ?? 0
            };
        }
    }
}
