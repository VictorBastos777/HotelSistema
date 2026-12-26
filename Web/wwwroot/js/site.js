// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// ==========================================
// PROTEÇÃO CSRF
// O servidor recusa (erro 400) todo POST sem este token. Os formulários já o enviam
// sozinhos, e o $.ajax recebe o cabeçalho aqui. No fetch, é preciso incluir:
// headers: { 'RequestVerificationToken': tokenCsrf() }
// ==========================================
function tokenCsrf() {
    return document.querySelector('meta[name="csrf-token"]')?.content || '';
}

$.ajaxPrefilter(function (options, originalOptions, xhr) {
    // Nunca envia o token para outro site
    if (!options.crossDomain) xhr.setRequestHeader('RequestVerificationToken', tokenCsrf());
});

// ==========================================
// TEMA CLARO / ESCURO
// O tema fica no atributo data-bs-theme do <html> (padrão do Bootstrap 5.3)
// e a escolha é salva no navegador para valer em todas as telas.
// ==========================================
(function () {
    const CHAVE_TEMA = 'hotelsistema-tema';

    function temaAtual() {
        return document.documentElement.getAttribute('data-bs-theme') === 'dark' ? 'dark' : 'light';
    }

    function atualizarBotao(tema) {
        const botao = document.getElementById('btnAlternarTema');
        const icone = document.getElementById('iconeTema');
        if (!botao || !icone) return;
        const escuro = tema === 'dark';
        icone.className = (escuro ? 'bi bi-sun' : 'bi bi-moon-stars') + ' fs-4';
        const texto = escuro ? 'Alternar para tema claro' : 'Alternar para tema escuro';
        botao.title = texto;
        botao.setAttribute('aria-label', texto);
    }

    function aplicarTema(tema) {
        document.documentElement.setAttribute('data-bs-theme', tema);
        try { localStorage.setItem(CHAVE_TEMA, tema); } catch (e) { }
        atualizarBotao(tema);
    }

    document.addEventListener('DOMContentLoaded', function () {
        atualizarBotao(temaAtual());
        const botao = document.getElementById('btnAlternarTema');
        if (botao) {
            botao.addEventListener('click', function () {
                aplicarTema(temaAtual() === 'dark' ? 'light' : 'dark');
            });
        }
    });

    // Mantém abas abertas sincronizadas quando o tema muda em outra aba
    window.addEventListener('storage', function (e) {
        if (e.key === CHAVE_TEMA && (e.newValue === 'dark' || e.newValue === 'light')) {
            document.documentElement.setAttribute('data-bs-theme', e.newValue);
            atualizarBotao(e.newValue);
        }
    });
})();

// ==========================================
// POP-UP DENTRO DE POP-UP
// O Bootstrap fecha o pop-up aberto quando um botão dele abre outro
// (ex.: "Novo Produto" -> "+ Marca"). Aqui guardamos quem abriu quem e,
// quando o pop-up de cima fecha (salvando ou cancelando), reabrimos o
// anterior com tudo o que já tinha sido preenchido.
// ==========================================
(function () {
    // Captura o clique antes do Bootstrap para saber qual pop-up estava aberto
    document.addEventListener('click', function (e) {
        const botao = e.target.closest('[data-bs-toggle="modal"]');
        if (!botao) return;

        // Botão dentro de um pop-up só pode ser clicado com ele visível
        // (mesmo que a animação de abertura ainda não tenha terminado)
        const pai = botao.closest('.modal');
        const seletor = botao.getAttribute('data-bs-target') || botao.getAttribute('href') || '';
        const filho = seletor.startsWith('#') ? document.querySelector(seletor) : null;
        if (!pai || !pai.id || !filho || filho === pai) return;

        filho.dataset.modalPai = pai.id;
        pai.dataset.abrindoSubModal = '1';
    }, true);

    // Se o clique aconteceu durante a animação de abertura, o Bootstrap não fecha
    // o pop-up de baixo (os dois ficam empilhados): descarta a marcação
    document.addEventListener('shown.bs.modal', function (e) {
        delete e.target.dataset.abrindoSubModal;
    });

    document.addEventListener('hidden.bs.modal', function (e) {
        const modal = e.target;

        // Fechou só porque abriu um pop-up por cima: não volta ainda
        if (modal.dataset.abrindoSubModal) {
            delete modal.dataset.abrindoSubModal;
            return;
        }

        const idPai = modal.dataset.modalPai;
        if (!idPai) return;
        delete modal.dataset.modalPai;

        const pai = document.getElementById(idPai);
        if (pai && !pai.classList.contains('show') && window.bootstrap) {
            bootstrap.Modal.getOrCreateInstance(pai).show();
        }
    });
})();
