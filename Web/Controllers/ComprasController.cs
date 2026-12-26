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
    public class ComprasController : Controller
    {
        private readonly ICompraService _compraService;
        private readonly IFornecedorService _fornecedorService;
        private readonly ICidadeService _cidadeService;
        private readonly IProdutoService _produtoService;
        private readonly IMarcaService _marcaService;
        private readonly IGrupoProdutoService _grupoService;
        private readonly IUnidadeMedidaService _unidadeService;

        public ComprasController(
            ICompraService compraService,
            IFornecedorService fornecedorService,
            ICidadeService cidadeService,
            IProdutoService produtoService,
            IMarcaService marcaService,
            IGrupoProdutoService grupoService,
            IUnidadeMedidaService unidadeService)
        {
            _compraService = compraService;
            _fornecedorService = fornecedorService;
            _cidadeService = cidadeService;
            _produtoService = produtoService;
            _marcaService = marcaService;
            _grupoService = grupoService;
            _unidadeService = unidadeService;
        }

        // GET: Compras
        public async Task<IActionResult> Index()
        {
            var compras = await _compraService.ObterTodasAsync();
            var viewModel = compras.Select(c => new CompraViewModel
            {
                Numero = c.Numero,
                Serie = c.Serie,
                Modelo = c.Modelo,
                Pagina = c.Pagina ?? 1,
                FornCodigo = c.FornCodigo,
                NomeFornecedor = c.Fornecedor?.RazaoSocial ?? $"Fornecedor #{c.FornCodigo}",
                DataEmissao = c.DataEmissao,
                DataEntrada = c.DataEntrada,
                NomeFormaPagamento = c.FormaPagamento?.Descricao ?? "-",
                NomeCondPagamento = c.CondicaoPagamento?.Descricao ?? "-",
                NomeTransportadora = c.Transportadora?.RazaoSocial ?? "-",
                ValorFrete = c.ValorFrete,
                ValorSeguro = c.ValorSeguro,
                ValorDesconto = c.ValorDesconto,
                OutrasDespAcessorias = c.OutrasDespAcessorias,
                Itens = c.ProdutosNfe?.Select(p => new CompraItemViewModel
                {
                    ProdCodigo = p.ProdCodigo,
                    Quantidade = p.Quantidade ?? 0,
                    ValorUnitario = p.ValorUnitario ?? 0,
                    ValorDesconto = p.ValorDesconto ?? 0
                }).ToList() ?? new List<CompraItemViewModel>()
            }).ToList();

            return View(viewModel);
        }

        // GET: Compras/Details
        public async Task<IActionResult> Details(int modelo, int serie, int numero, int fornCodigo)
        {
            var c = await _compraService.ObterPorChaveCompostaAsync(modelo, serie, numero, fornCodigo);
            if (c == null) return NotFound();

            var viewModel = MapearParaViewModel(c);
            return View(viewModel);
        }

        // GET: Compras/Create
        public async Task<IActionResult> Create()
        {
            await CarregarViewBagsAsync();
            var model = new CompraViewModel
            {
                Numero = 0,
                Serie = 1,
                Modelo = 55,
                Pagina = 1,
                DataEmissao = DateTime.Today,
                DataEntrada = DateTime.Today,
                HoraEntrada = DateTime.Now.TimeOfDay
            };
            return View(model);
        }

        // POST: Compras/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CompraViewModel viewModel)
        {
            if (viewModel.Numero > 0 && viewModel.FornCodigo > 0)
            {
                // A NF-e é identificada por modelo + série + número + fornecedor
                var notaExistente = await _compraService.ObterPorChaveCompostaAsync(viewModel.Modelo, viewModel.Serie, viewModel.Numero, viewModel.FornCodigo);
                if (notaExistente != null)
                {
                    var nomeForn = notaExistente.Fornecedor?.RazaoSocial ?? $"Fornecedor #{notaExistente.FornCodigo}";
                    ModelState.AddModelError("Numero", $"Esta NF-e (Nº {viewModel.Numero}, série {viewModel.Serie}, modelo {viewModel.Modelo}) já foi lançada no sistema ({nomeForn}).");
                }
            }

            ValidarDatasCompra(viewModel);

            if (viewModel.Itens == null || !viewModel.Itens.Any())
            {
                ModelState.AddModelError(string.Empty, "Adicione pelo menos um produto à compra.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var nfe = new Nfe
                    {
                        Numero = viewModel.Numero,
                        Serie = viewModel.Serie,
                        Modelo = viewModel.Modelo,
                        Pagina = viewModel.Pagina,
                        FornCodigo = viewModel.FornCodigo,
                        NatOper = viewModel.NatOper?.Trim(),
                        DataEmissao = viewModel.DataEmissao,
                        DataEntrada = viewModel.DataEntrada,
                        HoraEntrada = viewModel.HoraEntrada,
                        IdFormaPagamento = viewModel.IdFormaPagamento > 0 ? viewModel.IdFormaPagamento : null,
                        IdCondPagamento = viewModel.IdCondPagamento > 0 ? viewModel.IdCondPagamento : null,
                        Protocolo = viewModel.Protocolo?.Trim(),
                        DataProtocolo = viewModel.DataProtocolo,
                        HoraProtocolo = viewModel.HoraProtocolo,
                        ChaveAcesso = viewModel.ChaveAcesso?.Trim(),
                        ValorFrete = viewModel.ValorFrete ?? 0,
                        ValorSeguro = viewModel.ValorSeguro ?? 0,
                        ValorDesconto = viewModel.ValorDesconto ?? 0,
                        OutrasDespAcessorias = viewModel.OutrasDespAcessorias ?? 0,
                        TranspCodigo = viewModel.TranspCodigo > 0 ? viewModel.TranspCodigo : null,
                        FreteConta = viewModel.FreteConta,
                        IdVeiculo = viewModel.IdVeiculo > 0 ? viewModel.IdVeiculo : null,
                        QuantidadeVolumes = viewModel.QuantidadeVolumes,
                        Especie = viewModel.Especie?.Trim(),
                        Marca = viewModel.Marca?.Trim(),
                        Numeracao = viewModel.Numeracao?.Trim(),
                        PesoBruto = viewModel.PesoBruto,
                        PesoLiquido = viewModel.PesoLiquido
                    };

                    var itensNfe = (viewModel.Itens ?? new List<CompraItemViewModel>()).Select(item => new ProdutoNfe
                    {
                        ProdCodigo = item.ProdCodigo,
                        Quantidade = item.Quantidade,
                        ValorUnitario = item.ValorUnitario,
                        ValorDesconto = item.ValorDesconto
                    }).ToList();

                    await _compraService.AdicionarAsync(nfe, itensNfe);
                    TempData["Sucesso"] = "Compra registrada com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    var msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                    ModelState.AddModelError(string.Empty, msg);
                }
            }

            await CarregarViewBagsAsync(viewModel);
            return View(viewModel);
        }

        // GET: Compras/Edit
        public async Task<IActionResult> Edit(int modelo, int serie, int numero, int fornCodigo)
        {
            var c = await _compraService.ObterPorChaveCompostaAsync(modelo, serie, numero, fornCodigo);
            if (c == null) return NotFound();

            var viewModel = MapearParaViewModel(c);
            await CarregarViewBagsAsync(viewModel);
            return View(viewModel);
        }

        // POST: Compras/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CompraViewModel viewModel)
        {
            ValidarDatasCompra(viewModel);

            if (ModelState.IsValid)
            {
                try
                {
                    var nfe = new Nfe
                    {
                        Numero = viewModel.Numero,
                        Serie = viewModel.Serie,
                        Modelo = viewModel.Modelo,
                        Pagina = viewModel.Pagina,
                        FornCodigo = viewModel.FornCodigo,
                        NatOper = viewModel.NatOper?.Trim(),
                        DataEmissao = viewModel.DataEmissao,
                        DataEntrada = viewModel.DataEntrada,
                        HoraEntrada = viewModel.HoraEntrada,
                        IdFormaPagamento = viewModel.IdFormaPagamento > 0 ? viewModel.IdFormaPagamento : null,
                        IdCondPagamento = viewModel.IdCondPagamento > 0 ? viewModel.IdCondPagamento : null,
                        Protocolo = viewModel.Protocolo?.Trim(),
                        DataProtocolo = viewModel.DataProtocolo,
                        HoraProtocolo = viewModel.HoraProtocolo,
                        ChaveAcesso = viewModel.ChaveAcesso?.Trim(),
                        ValorFrete = viewModel.ValorFrete ?? 0,
                        ValorSeguro = viewModel.ValorSeguro ?? 0,
                        ValorDesconto = viewModel.ValorDesconto ?? 0,
                        OutrasDespAcessorias = viewModel.OutrasDespAcessorias ?? 0,
                        TranspCodigo = viewModel.TranspCodigo > 0 ? viewModel.TranspCodigo : null,
                        FreteConta = viewModel.FreteConta,
                        IdVeiculo = viewModel.IdVeiculo > 0 ? viewModel.IdVeiculo : null,
                        QuantidadeVolumes = viewModel.QuantidadeVolumes,
                        Especie = viewModel.Especie?.Trim(),
                        Marca = viewModel.Marca?.Trim(),
                        Numeracao = viewModel.Numeracao?.Trim(),
                        PesoBruto = viewModel.PesoBruto,
                        PesoLiquido = viewModel.PesoLiquido
                    };

                    await _compraService.AtualizarAsync(nfe);
                    TempData["Sucesso"] = "Compra atualizada com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    var msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                    ModelState.AddModelError(string.Empty, msg);
                }
            }

            await CarregarViewBagsAsync(viewModel);
            return View(viewModel);
        }

        // GET: Compras/Delete
        public async Task<IActionResult> Delete(int modelo, int serie, int numero, int fornCodigo)
        {
            var c = await _compraService.ObterPorChaveCompostaAsync(modelo, serie, numero, fornCodigo);
            if (c == null) return NotFound();

            var viewModel = MapearParaViewModel(c);
            return View(viewModel);
        }

        // POST: Compras/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int modelo, int serie, int numero, int fornCodigo)
        {
            try
            {
                await _compraService.RemoverAsync(modelo, serie, numero, fornCodigo);
                TempData["Sucesso"] = "Compra excluída com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Não foi possível excluir a compra: {ex.Message}";
                return await Delete(modelo, serie, numero, fornCodigo);
            }
        }

        private void ValidarDatasCompra(CompraViewModel viewModel)
        {
            var hoje = DateTime.Today;

            if (!viewModel.DataEmissao.HasValue)
            {
                ModelState.AddModelError("DataEmissao", "Informe a data de emissão.");
            }
            else if (viewModel.DataEmissao.Value.Date > hoje)
            {
                ModelState.AddModelError("DataEmissao", "A data de emissão não pode ser maior que a data atual.");
            }

            if (!viewModel.DataEntrada.HasValue)
            {
                ModelState.AddModelError("DataEntrada", "Informe a data de entrada (chegada).");
            }
            else
            {
                if (viewModel.DataEmissao.HasValue && viewModel.DataEntrada.Value.Date < viewModel.DataEmissao.Value.Date)
                {
                    ModelState.AddModelError("DataEntrada", "A data de entrada (chegada) deve ser maior ou igual à data de emissão.");
                }
                if (viewModel.DataEntrada.Value.Date > hoje)
                {
                    ModelState.AddModelError("DataEntrada", "A data de entrada (chegada) não pode ser maior que a data atual.");
                }
            }
        }

        private async Task CarregarViewBagsAsync(CompraViewModel? model = null)
        {
            var fornecedores = await _compraService.ObterFornecedoresAsync();
            ViewBag.Fornecedores = new SelectList(fornecedores, "Id", "RazaoSocial", model?.FornCodigo);

            var formasPgto = await _compraService.ObterFormasPagamentoAsync(model?.IdFormaPagamento);
            ViewBag.FormasPagamento = new SelectList(formasPgto.Select(f => new
            {
                f.Id,
                Descricao = f.Ativo == 1 ? f.Descricao : $"{f.Descricao} (inativa)"
            }), "Id", "Descricao", model?.IdFormaPagamento);

            var condicoesPgto = await _compraService.ObterCondicoesPagamentoAsync(model?.IdCondPagamento);
            ViewBag.CondicoesPagamento = new SelectList(condicoesPgto.Select(c => new
            {
                c.Id,
                Descricao = c.Ativo == 1 ? c.Descricao : $"{c.Descricao} (inativa)"
            }), "Id", "Descricao", model?.IdCondPagamento);

            var transportadoras = await _compraService.ObterTransportadorasAsync();
            ViewBag.Transportadoras = new SelectList(transportadoras, "Id", "RazaoSocial", model?.TranspCodigo);

            var veiculos = await _compraService.ObterVeiculosAsync();
            ViewBag.Veiculos = new SelectList(veiculos.Select(v => new { Id = v.IdVeiculo, Descricao = $"{v.Placa} (ANTT: {v.Antt ?? "-"})" }), "Id", "Descricao", model?.IdVeiculo);

            var produtos = await _compraService.ObterProdutosAsync();
            ViewBag.Produtos = produtos.ToList();

            var marcas = await _marcaService.ObterTodosAsync();
            var grupos = await _grupoService.ObterTodosAsync();
            var unidades = await _unidadeService.ObterTodosAsync();

            ViewBag.Marcas = new SelectList(marcas.Select(m => new { Id = m.Id, Nome = $"{m.Id} - {m.Nome}" }), "Id", "Nome");
            ViewBag.Grupos = new SelectList(grupos.Select(g => new { Id = g.Id, Nome = $"{g.Id} - {g.Nome}" }), "Id", "Nome");
            ViewBag.Unidades = new SelectList(unidades.Select(u => new
            {
                Id = u.Id,
                Nome = string.IsNullOrEmpty(u.Descricao) ? u.Sigla : $"{u.Sigla} - {u.Descricao}"
            }), "Id", "Nome");

            ViewBag.FreteContaTipos = new SelectList(new[]
            {
                new { Valor = "0", Texto = "0 - Contratação do Frete por conta do Remetente (CIF)" },
                new { Valor = "1", Texto = "1 - Contratação do Frete por conta do Destinatário (FOB)" },
                new { Valor = "2", Texto = "2 - Contratação do Frete por conta de Terceiros" },
                new { Valor = "3", Texto = "3 - Transporte Próprio por conta do Remetente" },
                new { Valor = "4", Texto = "4 - Transporte Próprio por conta do Destinatário" },
                new { Valor = "9", Texto = "9 - Sem Ocorrência de Transporte" }
            }, "Valor", "Texto", model?.FreteConta);

            var cidades = await _cidadeService.ObterTodosAsync();
            ViewBag.Cidades = new SelectList(cidades.Select(c => new
            {
                Id = c.Id,
                NomeFormatado = $"{c.Nome} - {c.Estado?.Uf ?? ""}"
            }), "Id", "NomeFormatado");

            var todasCompras = await _compraService.ObterTodasAsync();
            ViewBag.NotasLancadas = todasCompras.Select(n => new
            {
                numero = n.Numero,
                serie = n.Serie,
                modelo = n.Modelo,
                fornCodigo = n.FornCodigo,
                fornecedor = n.Fornecedor?.RazaoSocial ?? $"Fornecedor #{n.FornCodigo}"
            }).ToList();
        }

        // GET: Compras/VerificarNumeroNfe
        [HttpGet]
        public async Task<IActionResult> VerificarNumeroNfe(int numero, int serie, int modelo, int fornCodigo)
        {
            if (numero <= 0 || serie <= 0 || modelo <= 0 || fornCodigo <= 0)
            {
                return Json(new { existe = false });
            }

            var nota = await _compraService.ObterPorChaveCompostaAsync(modelo, serie, numero, fornCodigo);
            if (nota != null)
            {
                var nomeForn = nota.Fornecedor?.RazaoSocial ?? $"Fornecedor #{nota.FornCodigo}";
                return Json(new
                {
                    existe = true,
                    mensagem = $"Atenção: A NF-e Nº {numero} (série {serie}, modelo {modelo}) já foi lançada no sistema ({nomeForn})."
                });
            }

            return Json(new { existe = false });
        }

        // POST: Compras/CriarFornecedorAjax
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

        // POST: Compras/CriarProdutoAjax
        [HttpPost]
        public async Task<IActionResult> CriarProdutoAjax([FromBody] ProdutoViewModel? viewModel)
        {
            if (viewModel == null || string.IsNullOrWhiteSpace(viewModel.Descricao))
            {
                return Json(new { sucesso = false, mensagem = "A descrição do produto é obrigatória." });
            }

            if (!viewModel.IdMarca.HasValue || viewModel.IdMarca <= 0)
            {
                return Json(new { sucesso = false, mensagem = "Selecione uma marca para o produto." });
            }

            if (!viewModel.IdGrupo.HasValue || viewModel.IdGrupo <= 0)
            {
                return Json(new { sucesso = false, mensagem = "Selecione um grupo para o produto." });
            }

            if (!viewModel.IdUnidade.HasValue || viewModel.IdUnidade <= 0)
            {
                return Json(new { sucesso = false, mensagem = "Selecione a unidade de medida do produto." });
            }

            if (viewModel.PrecoVenda < 0)
            {
                return Json(new { sucesso = false, mensagem = "O preço de venda não pode ser negativo." });
            }

            try
            {
                var unidadeObj = await _unidadeService.ObterPorIdAsync(viewModel.IdUnidade.Value);
                var sigla = unidadeObj?.Sigla ?? "UN";

                var produto = new Produto
                {
                    Descricao = viewModel.Descricao.Trim(),
                    CodigoBarras = string.IsNullOrWhiteSpace(viewModel.CodigoBarras) ? null : viewModel.CodigoBarras.Trim(),
                    IdMarca = viewModel.IdMarca,
                    IdGrupo = viewModel.IdGrupo,
                    IdUnidade = viewModel.IdUnidade,
                    Unidade = sigla,
                    PesoBruto = viewModel.PesoBruto ?? 0,
                    PesoLiquido = viewModel.PesoLiquido ?? 0,
                    PrecoCompra = 0m,
                    PrecoVenda = viewModel.PrecoVenda,
                    CustoMedio = 0m,
                    Saldo = 0m
                };

                var novoProduto = await _produtoService.AdicionarAsync(produto);

                return Json(new
                {
                    sucesso = true,
                    id = novoProduto.Id,
                    descricao = novoProduto.Descricao,
                    codigoBarras = novoProduto.CodigoBarras ?? "",
                    sigla = sigla,
                    precoCompra = 0m,
                    saldo = 0m
                });
            }
            catch (Exception ex)
            {
                return Json(new { sucesso = false, mensagem = ex.InnerException?.Message ?? ex.Message });
            }
        }

        private static CompraViewModel MapearParaViewModel(Nfe c)
        {
            return new CompraViewModel
            {
                Numero = c.Numero,
                Serie = c.Serie,
                Modelo = c.Modelo,
                Pagina = c.Pagina ?? 1,
                FornCodigo = c.FornCodigo,
                NomeFornecedor = c.Fornecedor?.RazaoSocial ?? $"Fornecedor #{c.FornCodigo}",
                NatOper = c.NatOper,
                DataEmissao = c.DataEmissao,
                DataEntrada = c.DataEntrada,
                HoraEntrada = c.HoraEntrada,
                IdFormaPagamento = c.IdFormaPagamento,
                NomeFormaPagamento = c.FormaPagamento?.Descricao ?? "-",
                IdCondPagamento = c.IdCondPagamento,
                NomeCondPagamento = c.CondicaoPagamento?.Descricao ?? "-",
                Protocolo = c.Protocolo,
                DataProtocolo = c.DataProtocolo,
                HoraProtocolo = c.HoraProtocolo,
                ChaveAcesso = c.ChaveAcesso,
                ValorFrete = c.ValorFrete,
                ValorSeguro = c.ValorSeguro,
                ValorDesconto = c.ValorDesconto,
                OutrasDespAcessorias = c.OutrasDespAcessorias,
                TranspCodigo = c.TranspCodigo,
                NomeTransportadora = c.Transportadora?.RazaoSocial ?? "-",
                FreteConta = c.FreteConta,
                IdVeiculo = c.IdVeiculo,
                QuantidadeVolumes = c.QuantidadeVolumes,
                Especie = c.Especie,
                Marca = c.Marca,
                Numeracao = c.Numeracao,
                PesoBruto = c.PesoBruto,
                PesoLiquido = c.PesoLiquido,
                Itens = c.ProdutosNfe?.Select(p => new CompraItemViewModel
                {
                    ProdCodigo = p.ProdCodigo,
                    DescricaoProduto = p.Produto?.Descricao ?? $"Produto #{p.ProdCodigo}",
                    SiglaUnidade = p.Produto?.UnidadeMedida?.Sigla ?? p.Produto?.Unidade ?? "UN",
                    Quantidade = p.Quantidade ?? 1m,
                    ValorUnitario = p.ValorUnitario ?? 0m,
                    ValorDesconto = p.ValorDesconto ?? 0m
                }).ToList() ?? new List<CompraItemViewModel>(),
                Parcelas = c.ContasPagar?.OrderBy(cp => cp.Parcela).Select(cp => new CompraParcelaViewModel
                {
                    Parcela = cp.Parcela,
                    Vencimento = cp.Vencimento,
                    Valor = cp.Valor ?? 0m
                }).ToList() ?? new List<CompraParcelaViewModel>()
            };
        }
    }
}
