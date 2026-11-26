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
    public class TransportadoresController : Controller
    {
        private readonly ITransportadoraService _transportadoraService;
        private readonly ICidadeService _cidadeService;

        public TransportadoresController(ITransportadoraService transportadoraService, ICidadeService cidadeService)
        {
            _transportadoraService = transportadoraService;
            _cidadeService = cidadeService;
        }

        // GET: Transportadores
        public async Task<IActionResult> Index()
        {
            var transportadores = await _transportadoraService.ObterTodosAsync();
            var viewModel = transportadores.Select(t => new TransportadorViewModel
            {
                Id = t.Id,
                RazaoSocial = t.RazaoSocial ?? string.Empty,
                NomeFantasia = t.NomeFantasia ?? string.Empty,
                TipoPessoa = t.TipoPessoa ?? "Jurídica",
                CnpjCpf = t.CnpjCpf ?? string.Empty,
                InscricaoEstadual = t.InscricaoEstadual ?? string.Empty,
                Ativo = t.Ativo == 1,
                Email = t.Email,
                Telefone = t.Telefone,
                Site = t.Site,
                Endereco = t.Endereco,
                Numero = t.Numero,
                Complemento = t.Complemento,
                Bairro = t.Bairro,
                Cep = t.Cep,
                IdCidade = t.IdCidade,
                NomeCidade = t.Cidade?.Nome ?? "-",
                Uf = t.Cidade?.Estado?.Uf ?? "-"
            }).ToList();

            return View(viewModel);
        }

        // GET: Transportadores/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var t = await _transportadoraService.ObterPorIdAsync(id.Value);
            if (t == null) return NotFound();

            var viewModel = MapearParaViewModel(t);
            return View(viewModel);
        }

        // GET: Transportadores/Create
        public async Task<IActionResult> Create()
        {
            await CarregarCidadesSelectAsync();
            return View(new TransportadorViewModel());
        }

        // POST: Transportadores/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TransportadorViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var transp = new Transportadora
                    {
                        RazaoSocial = viewModel.RazaoSocial.Trim(),
                        NomeFantasia = viewModel.NomeFantasia?.Trim(),
                        TipoPessoa = viewModel.TipoPessoa,
                        CnpjCpf = viewModel.CnpjCpf?.Trim(),
                        InscricaoEstadual = viewModel.InscricaoEstadual?.Trim(),
                        Ativo = viewModel.Ativo ? 1 : 0,
                        Email = viewModel.Email?.Trim(),
                        Telefone = viewModel.Telefone?.Trim(),
                        Site = viewModel.Site?.Trim(),
                        Endereco = viewModel.Endereco?.Trim(),
                        Numero = viewModel.Numero?.Trim(),
                        Complemento = viewModel.Complemento?.Trim(),
                        Bairro = viewModel.Bairro?.Trim(),
                        Cep = viewModel.Cep?.Trim(),
                        IdCidade = viewModel.IdCidade > 0 ? viewModel.IdCidade : null
                    };

                    await _transportadoraService.AdicionarAsync(transp);
                    TempData["Sucesso"] = "Transportador cadastrado com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            await CarregarCidadesSelectAsync(viewModel.IdCidade);
            return View(viewModel);
        }

        // GET: Transportadores/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var t = await _transportadoraService.ObterPorIdAsync(id.Value);
            if (t == null) return NotFound();

            var viewModel = MapearParaViewModel(t);
            await CarregarCidadesSelectAsync(viewModel.IdCidade);
            return View(viewModel);
        }

        // POST: Transportadores/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TransportadorViewModel viewModel)
        {
            if (id != viewModel.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var transp = new Transportadora
                    {
                        Id = viewModel.Id,
                        RazaoSocial = viewModel.RazaoSocial.Trim(),
                        NomeFantasia = viewModel.NomeFantasia?.Trim(),
                        TipoPessoa = viewModel.TipoPessoa,
                        CnpjCpf = viewModel.CnpjCpf?.Trim(),
                        InscricaoEstadual = viewModel.InscricaoEstadual?.Trim(),
                        Ativo = viewModel.Ativo ? 1 : 0,
                        Email = viewModel.Email?.Trim(),
                        Telefone = viewModel.Telefone?.Trim(),
                        Site = viewModel.Site?.Trim(),
                        Endereco = viewModel.Endereco?.Trim(),
                        Numero = viewModel.Numero?.Trim(),
                        Complemento = viewModel.Complemento?.Trim(),
                        Bairro = viewModel.Bairro?.Trim(),
                        Cep = viewModel.Cep?.Trim(),
                        IdCidade = viewModel.IdCidade > 0 ? viewModel.IdCidade : null
                    };

                    await _transportadoraService.AtualizarAsync(transp);
                    TempData["Sucesso"] = "Transportador atualizado com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            await CarregarCidadesSelectAsync(viewModel.IdCidade);
            return View(viewModel);
        }

        // GET: Transportadores/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var t = await _transportadoraService.ObterPorIdAsync(id.Value);
            if (t == null) return NotFound();

            var viewModel = MapearParaViewModel(t);
            return View(viewModel);
        }

        // POST: Transportadores/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _transportadoraService.RemoverAsync(id);
                TempData["Sucesso"] = "Transportador excluído com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Não foi possível excluir o transportador: {ex.Message}";
                return await Delete(id);
            }
        }

        private async Task CarregarCidadesSelectAsync(int? selecionado = null)
        {
            var cidades = await _cidadeService.ObterTodosAsync();
            ViewBag.Cidades = new SelectList(cidades.Select(c => new
            {
                Id = c.Id,
                NomeFormatado = $"{c.Nome} - {c.Estado?.Uf ?? ""}"
            }), "Id", "NomeFormatado", selecionado);
        }

        private static TransportadorViewModel MapearParaViewModel(Transportadora t)
        {
            return new TransportadorViewModel
            {
                Id = t.Id,
                RazaoSocial = t.RazaoSocial ?? string.Empty,
                NomeFantasia = t.NomeFantasia ?? string.Empty,
                TipoPessoa = t.TipoPessoa ?? "Jurídica",
                CnpjCpf = t.CnpjCpf,
                InscricaoEstadual = t.InscricaoEstadual,
                Ativo = t.Ativo == 1,
                Email = t.Email,
                Telefone = t.Telefone,
                Site = t.Site,
                Endereco = t.Endereco,
                Numero = t.Numero,
                Complemento = t.Complemento,
                Bairro = t.Bairro,
                Cep = t.Cep,
                IdCidade = t.IdCidade,
                NomeCidade = t.Cidade?.Nome ?? "-",
                Uf = t.Cidade?.Estado?.Uf ?? "-"
            };
        }
    }
}
