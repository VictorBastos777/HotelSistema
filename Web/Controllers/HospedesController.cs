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
    public class HospedesController : Controller
    {
        private readonly IHospedeService _hospedeService;
        private readonly ICidadeService _cidadeService;
        private readonly IEstadoService _estadoService;
        private readonly IPaisService _paisService;
        private readonly ICondicaoPagamentoService _condicaoPagamentoService;

        public HospedesController(
            IHospedeService hospedeService, 
            ICidadeService cidadeService,
            IEstadoService estadoService,
            IPaisService paisService,
            ICondicaoPagamentoService condicaoPagamentoService)
        {
            _hospedeService = hospedeService;
            _cidadeService = cidadeService;
            _estadoService = estadoService;
            _paisService = paisService;
            _condicaoPagamentoService = condicaoPagamentoService;
        }

        private async Task CarregarCidadesViewBag(int? cidadeSelecionada = null)
        {
            var cidades = await _cidadeService.ObterTodosAsync();
            var lista = cidades.Select(c => new { 
                Id = c.id, 
                Descricao = c.Estado != null 
                    ? $"{c.id} - {c.nome} / {c.Estado.Uf}" 
                    : $"{c.id} - {c.nome}" 
            });
            ViewBag.Cidades = new SelectList(lista, "Id", "Descricao", cidadeSelecionada);
        }

        private async Task CarregarCondicoesPagamentoViewBag(int? condicaoSelecionada = null)
        {
            var condicoes = await _condicaoPagamentoService.ObterTodosAsync();
            var lista = condicoes.Where(c => c.Ativo == 1).Select(c => new {
                Id = c.Id,
                Descricao = $"{c.Id} - {c.Descricao} ({c.QtdParcelas}x)"
            });
            ViewBag.CondicoesPagamento = new SelectList(lista, "Id", "Descricao", condicaoSelecionada);
        }

        private async Task CarregarDadosAuxiliaresModal()
        {
            var estados = await _estadoService.ObterTodosAsync();
            var listaEstados = estados.Select(e => new {
                Id = e.Id,
                Descricao = $"{e.Nome} ({e.Uf})"
            });
            ViewBag.Estados = new SelectList(listaEstados, "Id", "Descricao");

            var paises = await _paisService.ObterTodosAsync();
            var listaPaises = paises.Select(p => new {
                Id = p.Id,
                Descricao = !string.IsNullOrEmpty(p.Uf) ? $"{p.Nome} ({p.Uf})" : p.Nome
            });
            ViewBag.Paises = new SelectList(listaPaises, "Id", "Descricao");
        }

        // GET: Hospedes
        public async Task<IActionResult> Index()
        {
            var hospedes = await _hospedeService.ObterTodosAsync();
            var hospedesViewModel = hospedes.Select(h => new HospedeViewModel
            {
                Id = h.Id,
                TipoPessoa = h.TipoPessoa,
                NomeCompleto = h.NomeCompleto,
                CpfPassaporte = h.CpfPassaporte,
                RgInscricaoEstadual = h.RgInscricaoEstadual,
                Telefone = h.Telefone,
                Email = h.Email,
                Site = h.Site,
                Cep = h.Cep,
                Logradouro = h.Logradouro,
                EnderecoNumero = h.EnderecoNumero,
                Complemento = h.Complemento,
                Bairro = h.Bairro,
                IdCidade = h.IdCidade,
                NomeCidade = h.Cidade?.nome ?? "Não informada",
                UfCidade = h.Cidade?.Estado?.Uf ?? "-",
                IdCondicaoPagamento = h.IdCondicaoPagamento,
                NomeCondicaoPagamento = h.CondicaoPagamento?.Descricao ?? "Padrão",
                LimiteCredito = h.LimiteCredito ?? 0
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
                TipoPessoa = hospede.TipoPessoa,
                NomeCompleto = hospede.NomeCompleto,
                CpfPassaporte = hospede.CpfPassaporte,
                RgInscricaoEstadual = hospede.RgInscricaoEstadual,
                Telefone = hospede.Telefone,
                Email = hospede.Email,
                Site = hospede.Site,
                Cep = hospede.Cep,
                Logradouro = hospede.Logradouro,
                EnderecoNumero = hospede.EnderecoNumero,
                Complemento = hospede.Complemento,
                Bairro = hospede.Bairro,
                IdCidade = hospede.IdCidade,
                NomeCidade = hospede.Cidade?.nome ?? "Não informada",
                UfCidade = hospede.Cidade?.Estado?.Uf ?? "-",
                IdCondicaoPagamento = hospede.IdCondicaoPagamento,
                NomeCondicaoPagamento = hospede.CondicaoPagamento?.Descricao ?? "Não informada",
                LimiteCredito = hospede.LimiteCredito ?? 0
            };

            return View(viewModel);
        }

        // GET: Hospedes/Create
        public async Task<IActionResult> Create()
        {
            await CarregarCidadesViewBag();
            await CarregarCondicoesPagamentoViewBag();
            await CarregarDadosAuxiliaresModal();
            return View(new HospedeViewModel());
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
                        TipoPessoa = viewModel.TipoPessoa,
                        NomeCompleto = viewModel.NomeCompleto,
                        CpfPassaporte = viewModel.CpfPassaporte,
                        RgInscricaoEstadual = viewModel.RgInscricaoEstadual,
                        Telefone = viewModel.Telefone,
                        Email = viewModel.Email,
                        Site = viewModel.Site,
                        Cep = viewModel.Cep,
                        Logradouro = viewModel.Logradouro,
                        EnderecoNumero = viewModel.EnderecoNumero,
                        Complemento = viewModel.Complemento,
                        Bairro = viewModel.Bairro,
                        IdCidade = viewModel.IdCidade,
                        IdCondicaoPagamento = viewModel.IdCondicaoPagamento > 0 ? viewModel.IdCondicaoPagamento : null,
                        LimiteCredito = viewModel.LimiteCredito ?? 0
                    };

                    await _hospedeService.AdicionarAsync(hospede);
                    TempData["Sucesso"] = "Hóspede cadastrado com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            await CarregarCidadesViewBag(viewModel.IdCidade);
            await CarregarCondicoesPagamentoViewBag(viewModel.IdCondicaoPagamento);
            await CarregarDadosAuxiliaresModal();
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
                TipoPessoa = hospede.TipoPessoa,
                NomeCompleto = hospede.NomeCompleto,
                CpfPassaporte = hospede.CpfPassaporte,
                RgInscricaoEstadual = hospede.RgInscricaoEstadual,
                Telefone = hospede.Telefone,
                Email = hospede.Email,
                Site = hospede.Site,
                Cep = hospede.Cep,
                Logradouro = hospede.Logradouro,
                EnderecoNumero = hospede.EnderecoNumero,
                Complemento = hospede.Complemento,
                Bairro = hospede.Bairro,
                IdCidade = hospede.IdCidade,
                IdCondicaoPagamento = hospede.IdCondicaoPagamento,
                LimiteCredito = hospede.LimiteCredito ?? 0
            };

            await CarregarCidadesViewBag(viewModel.IdCidade);
            await CarregarCondicoesPagamentoViewBag(viewModel.IdCondicaoPagamento);
            await CarregarDadosAuxiliaresModal();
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
                        TipoPessoa = viewModel.TipoPessoa,
                        NomeCompleto = viewModel.NomeCompleto,
                        CpfPassaporte = viewModel.CpfPassaporte,
                        RgInscricaoEstadual = viewModel.RgInscricaoEstadual,
                        Telefone = viewModel.Telefone,
                        Email = viewModel.Email,
                        Site = viewModel.Site,
                        Cep = viewModel.Cep,
                        Logradouro = viewModel.Logradouro,
                        EnderecoNumero = viewModel.EnderecoNumero,
                        Complemento = viewModel.Complemento,
                        Bairro = viewModel.Bairro,
                        IdCidade = viewModel.IdCidade,
                        IdCondicaoPagamento = viewModel.IdCondicaoPagamento > 0 ? viewModel.IdCondicaoPagamento : null,
                        LimiteCredito = viewModel.LimiteCredito ?? 0
                    };

                    await _hospedeService.AtualizarAsync(hospede);
                    TempData["Sucesso"] = "Hóspede atualizado com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            await CarregarCidadesViewBag(viewModel.IdCidade);
            await CarregarCondicoesPagamentoViewBag(viewModel.IdCondicaoPagamento);
            await CarregarDadosAuxiliaresModal();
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
                TipoPessoa = hospede.TipoPessoa,
                NomeCompleto = hospede.NomeCompleto,
                CpfPassaporte = hospede.CpfPassaporte,
                RgInscricaoEstadual = hospede.RgInscricaoEstadual,
                Telefone = hospede.Telefone,
                Email = hospede.Email,
                Site = hospede.Site,
                Cep = hospede.Cep,
                Logradouro = hospede.Logradouro,
                EnderecoNumero = hospede.EnderecoNumero,
                Complemento = hospede.Complemento,
                Bairro = hospede.Bairro,
                IdCidade = hospede.IdCidade,
                NomeCidade = hospede.Cidade?.nome ?? "Não informada",
                UfCidade = hospede.Cidade?.Estado?.Uf ?? "-",
                NomeCondicaoPagamento = hospede.CondicaoPagamento?.Descricao ?? "Não informada",
                LimiteCredito = hospede.LimiteCredito ?? 0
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
                TempData["Sucesso"] = "Hóspede excluído com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Não foi possível excluir o hóspede: {ex.Message}";
                return await Delete(id);
            }
        }

        #region AJAX Modal Endpoints

        public class CriarCidadeModalModel
        {
            public string Nome { get; set; } = string.Empty;
            public int EstadoId { get; set; }
        }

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

        public class CriarCondicaoPagamentoModalModel
        {
            public string Descricao { get; set; } = string.Empty;
            public int QtdParcelas { get; set; } = 1;
        }

        [HttpPost]
        public async Task<IActionResult> CriarCidadeAjax([FromBody] CriarCidadeModalModel model)
        {
            if (string.IsNullOrWhiteSpace(model?.Nome))
                return BadRequest(new { success = false, message = "O nome da cidade é obrigatório." });

            if (model.EstadoId <= 0)
                return BadRequest(new { success = false, message = "Selecione um estado válido." });

            try
            {
                var cidade = new Cidade
                {
                    nome = model.Nome.Trim(),
                    EstadoId = model.EstadoId
                };

                await _cidadeService.AdicionarAsync(cidade);
                var estado = await _estadoService.ObterPorIdAsync(model.EstadoId);

                return Json(new
                {
                    success = true,
                    id = cidade.id,
                    nome = cidade.nome,
                    uf = estado?.Uf ?? "",
                    descricao = estado != null ? $"{cidade.id} - {cidade.nome} / {estado.Uf}" : $"{cidade.id} - {cidade.nome}"
                });
            }
            catch (Exception ex)
            {
                var errorMsg = ex.InnerException?.Message ?? ex.Message;
                return BadRequest(new { success = false, message = errorMsg });
            }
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

                return Json(new
                {
                    success = true,
                    id = estado.Id,
                    nome = estado.Nome,
                    uf = estado.Uf,
                    descricao = $"{estado.Id} - {estado.Nome} ({estado.Uf})"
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

        [HttpPost]
        public async Task<IActionResult> CriarCondicaoPagamentoAjax([FromBody] CriarCondicaoPagamentoModalModel model)
        {
            if (string.IsNullOrWhiteSpace(model?.Descricao))
                return BadRequest(new { success = false, message = "A descrição da condição de pagamento é obrigatória." });

            try
            {
                var condicao = new CondicaoPagamento
                {
                    Descricao = model.Descricao.Trim(),
                    QtdParcelas = model.QtdParcelas > 0 ? model.QtdParcelas : 1,
                    Ativo = 1
                };

                await _condicaoPagamentoService.AdicionarAsync(condicao);

                return Json(new
                {
                    success = true,
                    id = condicao.Id,
                    descricao = $"{condicao.Id} - {condicao.Descricao} ({condicao.QtdParcelas}x)"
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
