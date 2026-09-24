using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using HotelSistema.BLL.Interfaces;
using HotelSistema.Model.Entities;
using HotelSistema.Web.Models;

namespace HotelSistema.Web.Controllers
{
    public class HospedesController : Controller
    {
        private readonly IHospedeService _hospedeService;
        private readonly ICidadeService _cidadeService;

        public HospedesController(IHospedeService hospedeService, ICidadeService cidadeService)
        {
            _hospedeService = hospedeService;
            _cidadeService = cidadeService;
        }

        private async Task CarregarCidadesViewBag(int? cidadeSelecionada = null)
        {
            var cidades = await _cidadeService.ObterTodosAsync();
            var lista = cidades.Select(c => new { Id = c.id, Descricao = $"{c.id} - {c.nome}" });
            ViewBag.Cidades = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(lista, "Id", "Descricao", cidadeSelecionada);
        }

        // GET: Hospedes
        public async Task<IActionResult> Index()
        {
            var hospedes = await _hospedeService.ObterTodosAsync();
            var hospedesViewModel = hospedes.Select(h => new HospedeViewModel
            {
                Id = h.Id,
                NomeCompleto = h.NomeCompleto,
                CpfPassaporte = h.CpfPassaporte,
                Telefone = h.Telefone,
                Email = h.Email,
                Cep = h.Cep,
                Logradouro = h.Logradouro,
                EnderecoNumero = h.EnderecoNumero,
                Complemento = h.Complemento,
                Bairro = h.Bairro,
                IdCidade = h.IdCidade
            }).ToList();

            return View(hospedesViewModel);
        }

        // GET: Hospedes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var hospede = await _hospedeService.ObterPorIdAsync(id.Value);
            if (hospede == null) return NotFound();

            var viewModel = new HospedeViewModel
            {
                Id = hospede.Id,
                NomeCompleto = hospede.NomeCompleto,
                CpfPassaporte = hospede.CpfPassaporte,
                Telefone = hospede.Telefone,
                Email = hospede.Email,
                Cep = hospede.Cep,
                Logradouro = hospede.Logradouro,
                EnderecoNumero = hospede.EnderecoNumero,
                Complemento = hospede.Complemento,
                Bairro = hospede.Bairro,
                IdCidade = hospede.IdCidade
            };

            return View(viewModel);
        }

        // GET: Hospedes/Create
        public async Task<IActionResult> Create()
        {
            await CarregarCidadesViewBag();
            return View();
        }

        // POST: Hospedes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HospedeViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var hospede = new Hospede
                    {
                        NomeCompleto = viewModel.NomeCompleto,
                        CpfPassaporte = viewModel.CpfPassaporte,
                        Telefone = viewModel.Telefone,
                        Email = viewModel.Email,
                        Cep = viewModel.Cep,
                        Logradouro = viewModel.Logradouro,
                        EnderecoNumero = viewModel.EnderecoNumero,
                        Complemento = viewModel.Complemento,
                        Bairro = viewModel.Bairro,
                        IdCidade = viewModel.IdCidade
                    };

                    await _hospedeService.AdicionarAsync(hospede);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            await CarregarCidadesViewBag(viewModel.IdCidade);
            return View(viewModel);
        }

        // GET: Hospedes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var hospede = await _hospedeService.ObterPorIdAsync(id.Value);
            if (hospede == null) return NotFound();

            var viewModel = new HospedeViewModel
            {
                Id = hospede.Id,
                NomeCompleto = hospede.NomeCompleto,
                CpfPassaporte = hospede.CpfPassaporte,
                Telefone = hospede.Telefone,
                Email = hospede.Email,
                Cep = hospede.Cep,
                Logradouro = hospede.Logradouro,
                EnderecoNumero = hospede.EnderecoNumero,
                Complemento = hospede.Complemento,
                Bairro = hospede.Bairro,
                IdCidade = hospede.IdCidade
            };

            return View(viewModel);
        }

        // POST: Hospedes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, HospedeViewModel viewModel)
        {
            if (id != viewModel.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var hospede = new Hospede
                    {
                        Id = viewModel.Id,
                        NomeCompleto = viewModel.NomeCompleto,
                        CpfPassaporte = viewModel.CpfPassaporte,
                        Telefone = viewModel.Telefone,
                        Email = viewModel.Email,
                        Cep = viewModel.Cep,
                        Logradouro = viewModel.Logradouro,
                        EnderecoNumero = viewModel.EnderecoNumero,
                        Complemento = viewModel.Complemento,
                        Bairro = viewModel.Bairro,
                        IdCidade = viewModel.IdCidade
                    };

                    await _hospedeService.AtualizarAsync(hospede);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            return View(viewModel);
        }

        // GET: Hospedes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var hospede = await _hospedeService.ObterPorIdAsync(id.Value);
            if (hospede == null) return NotFound();

            var viewModel = new HospedeViewModel
            {
                Id = hospede.Id,
                NomeCompleto = hospede.NomeCompleto,
                CpfPassaporte = hospede.CpfPassaporte,
                Telefone = hospede.Telefone,
                Email = hospede.Email,
                Cep = hospede.Cep,
                Logradouro = hospede.Logradouro,
                EnderecoNumero = hospede.EnderecoNumero,
                Complemento = hospede.Complemento,
                Bairro = hospede.Bairro,
                IdCidade = hospede.IdCidade
            };

            return View(viewModel);
        }

        // POST: Hospedes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _hospedeService.RemoverAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return await Delete(id);
            }
        }
    }
}
