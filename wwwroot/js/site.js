// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
document.addEventListener("DOMContentLoaded", function () {
    const contrasteAtivo = localStorage.getItem("modoContraste") === "ativo";
    const fonteSalva = localStorage.getItem("tamanhoFonte");

    if (contrasteAtivo) {
        document.body.classList.add("modo-contraste");
    }

    if (fonteSalva) {
        document.body.style.fontSize = fonteSalva + "%";
    }
});

function aumentarFonte() {
    let tamanhoAtual = parseInt(localStorage.getItem("tamanhoFonte") || "100");

    if (tamanhoAtual < 120) {
        tamanhoAtual += 10;
        document.body.style.fontSize = tamanhoAtual + "%";
        localStorage.setItem("tamanhoFonte", tamanhoAtual);
    }
}

function reduzirFonte() {
    let tamanhoAtual = parseInt(localStorage.getItem("tamanhoFonte") || "100");

    if (tamanhoAtual > 90) {
        tamanhoAtual -= 10;
        document.body.style.fontSize = tamanhoAtual + "%";
        localStorage.setItem("tamanhoFonte", tamanhoAtual);
    }
}

function alternarContraste() {
    document.body.classList.toggle("modo-contraste");

    if (document.body.classList.contains("modo-contraste")) {
        localStorage.setItem("modoContraste", "ativo");
    } else {
        localStorage.setItem("modoContraste", "inativo");
    }
}