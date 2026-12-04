// ============================================================
// Elite Way School - Painel principal
// ============================================================
const token = localStorage.getItem("token");
if (!token) {
    window.location.href = "index.html";   // sem login, volta para a tela de acesso
}

document.getElementById("nomeUsuario").textContent = localStorage.getItem("usuario") ?? "";

const modalNota = new bootstrap.Modal("#modalNota");
const modalAluno = new bootstrap.Modal("#modalAluno");
const modalDisciplina = new bootstrap.Modal("#modalDisciplina");
const modalBoletim = new bootstrap.Modal("#modalBoletim");

let alunos = [];   // guarda a última lista recebida da API

// ---------------- utilidades ----------------
function escapar(valor) {
    const div = document.createElement("div");
    div.textContent = valor ?? "";
    return div.innerHTML;
}

function formatarMedia(media) {
    return media === null || media === undefined ? "—" : Number(media).toFixed(1).replace(".", ",");
}

function badgeSituacao(situacao) {
    const cor = situacao === "Aprovado" ? "primary" : situacao === "Reprovado" ? "danger" : "secondary";
    return `<span class="badge text-bg-${cor} px-3 py-2">${escapar(situacao)}</span>`;
}

function mostrarAlerta(idDiv, mensagem, tipo = "danger") {
    document.getElementById(idDiv).innerHTML = `
        <div class="alert alert-${tipo} alert-dismissible fade show" role="alert">
            ${mensagem}
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </div>`;
}

async function lerErro(resposta) {
    if (resposta.status === 401) {
        sair();
        return "Sessão expirada. Faça login novamente.";
    }
    try {
        const dados = await resposta.json();
        if (dados.mensagem) return escapar(dados.mensagem);
        if (dados.errors) return Object.values(dados.errors).flat().map(escapar).join("<br>");
    } catch { }
    return "Não foi possível concluir a operação.";
}

// fetch que já envia o token JWT
function api(url, opcoes = {}) {
    return fetch(url, {
        ...opcoes,
        headers: {
            "Content-Type": "application/json",
            "Authorization": `Bearer ${token}`,
            ...(opcoes.headers ?? {})
        }
    });
}

function sair() {
    localStorage.removeItem("token");
    localStorage.removeItem("usuario");
    window.location.href = "index.html";
}

// Foto do aluno: wwwroot/img/alunos/{MATRICULA}.jpg
// Se não existir a imagem, mostra as iniciais do nome num círculo azul marinho
function fotoAluno(a, classe = "foto-aluno") {
    const iniciais = a.nome.split(" ").filter(p => p).slice(0, 2).map(p => p[0].toUpperCase()).join("");
    return `<img src="img/alunos/${encodeURIComponent(a.matricula)}.jpg" alt="${escapar(a.nome)}" class="${classe}"
                 onerror="this.outerHTML='<span class=&quot;${classe} foto-iniciais&quot;>${escapar(iniciais)}</span>'">`;
}

// ---------------- TABELA DINÂMICA ----------------
async function carregarAlunos() {
    try {
        const resposta = await api("api/Alunos");
        if (!resposta.ok) {
            mostrarAlerta("alerta", await lerErro(resposta));
            return;
        }
        alunos = await resposta.json();
        desenharTabela();
        atualizarResumo();
    } catch {
        mostrarAlerta("alerta", "Erro de conexão com a API.");
    }
}

function desenharTabela() {
    const termo = document.getElementById("filtro").value.trim().toLowerCase();
    const lista = alunos.filter(a =>
        a.nome.toLowerCase().includes(termo) || a.matricula.toLowerCase().includes(termo));

    const tbody = document.getElementById("tabelaAlunos");

    if (lista.length === 0) {
        tbody.innerHTML = `<tr><td colspan="7" class="text-center text-muted py-4">Nenhum aluno encontrado.</td></tr>`;
        return;
    }

    tbody.innerHTML = lista.map(a => `
        <tr>
            <td class="fw-semibold">${escapar(a.matricula)}</td>
            <td>
                <div class="d-flex align-items-center gap-2">
                    ${fotoAluno(a)}
                    <span>${escapar(a.nome)}</span>
                </div>
            </td>
            <td class="text-muted">${escapar(a.email)}</td>
            <td class="text-center">${a.quantidadeNotas}</td>
            <td class="text-center fw-bold">${formatarMedia(a.media)}</td>
            <td class="text-center">${badgeSituacao(a.situacao)}</td>
            <td class="text-end text-nowrap">
                <button class="btn btn-sm btn-outline-primary" onclick="abrirBoletim(${a.id})" title="Ver boletim">
                    <i class="bi bi-clipboard-data"></i>
                </button>
                <button class="btn btn-sm btn-danger" onclick="abrirLancarNota(${a.id})">
                    <i class="bi bi-pencil-square"></i> Lançar Notas
                </button>
            </td>
        </tr>`).join("");
}

function atualizarResumo() {
    document.getElementById("totalAlunos").textContent = alunos.length;
    document.getElementById("totalAprovados").textContent = alunos.filter(a => a.situacao === "Aprovado").length;
    document.getElementById("totalReprovados").textContent = alunos.filter(a => a.situacao === "Reprovado").length;
}

document.getElementById("filtro").addEventListener("input", desenharTabela);

// ---------------- LANÇAR NOTAS (formulário) ----------------
async function abrirLancarNota(alunoId) {
    const aluno = alunos.find(a => a.id === alunoId);
    document.getElementById("formNota").reset();
    document.getElementById("alertaNota").innerHTML = "";
    document.getElementById("notaAlunoId").value = alunoId;
    document.getElementById("notaAlunoNome").value = `${aluno.matricula} - ${aluno.nome}`;

    const select = document.getElementById("notaDisciplina");
    select.innerHTML = `<option value="">Carregando...</option>`;
    modalNota.show();

    const resposta = await api("api/Disciplinas");
    const disciplinas = resposta.ok ? await resposta.json() : [];

    if (disciplinas.length === 0) {
        select.innerHTML = `<option value="">Nenhuma disciplina cadastrada</option>`;
        mostrarAlerta("alertaNota", "Cadastre uma disciplina antes de lançar notas.", "warning");
        return;
    }

    select.innerHTML = `<option value="">Selecione...</option>` +
        disciplinas.map(d => `<option value="${d.id}">${escapar(d.nome)}</option>`).join("");
}

document.getElementById("formNota").addEventListener("submit", async (e) => {
    e.preventDefault();

    const nota = {
        alunoId: parseInt(document.getElementById("notaAlunoId").value),
        disciplinaId: parseInt(document.getElementById("notaDisciplina").value),
        bimestre: parseInt(document.getElementById("notaBimestre").value),
        valor: parseFloat(document.getElementById("notaValor").value)
    };

    if (!nota.disciplinaId || isNaN(nota.valor)) {
        mostrarAlerta("alertaNota", "Selecione a disciplina e informe a nota.");
        return;
    }

    const resposta = await api("api/Notas", { method: "POST", body: JSON.stringify(nota) });

    if (resposta.ok) {
        modalNota.hide();
        mostrarAlerta("alerta", "Nota lançada com sucesso!", "success");
        carregarAlunos();
    } else {
        mostrarAlerta("alertaNota", await lerErro(resposta));
    }
});

// ---------------- NOVO ALUNO ----------------
document.getElementById("formAluno").addEventListener("submit", async (e) => {
    e.preventDefault();

    const aluno = {
        nome: document.getElementById("alunoNome").value.trim(),
        email: document.getElementById("alunoEmail").value.trim(),
        cpf: document.getElementById("alunoCpf").value.trim(),
        dataNascimento: document.getElementById("alunoNascimento").value,
        matricula: document.getElementById("alunoMatricula").value.trim()
    };

    const resposta = await api("api/Alunos", { method: "POST", body: JSON.stringify(aluno) });

    if (resposta.ok) {
        document.getElementById("formAluno").reset();
        document.getElementById("alertaAluno").innerHTML = "";
        modalAluno.hide();
        mostrarAlerta("alerta", "Aluno cadastrado com sucesso!", "success");
        carregarAlunos();
    } else {
        mostrarAlerta("alertaAluno", await lerErro(resposta));
    }
});

// ---------------- NOVA DISCIPLINA ----------------
document.getElementById("formDisciplina").addEventListener("submit", async (e) => {
    e.preventDefault();

    const disciplina = {
        nome: document.getElementById("disciplinaNome").value.trim(),
        cargaHoraria: parseInt(document.getElementById("disciplinaCarga").value)
    };

    const resposta = await api("api/Disciplinas", { method: "POST", body: JSON.stringify(disciplina) });

    if (resposta.ok) {
        document.getElementById("formDisciplina").reset();
        document.getElementById("alertaDisciplina").innerHTML = "";
        modalDisciplina.hide();
        mostrarAlerta("alerta", "Disciplina cadastrada com sucesso!", "success");
    } else {
        mostrarAlerta("alertaDisciplina", await lerErro(resposta));
    }
});

// ---------------- BOLETIM (usa a regra de negócio da API) ----------------
async function abrirBoletim(alunoId) {
    const div = document.getElementById("conteudoBoletim");
    div.innerHTML = `<p class="text-muted">Carregando...</p>`;
    modalBoletim.show();

    const resposta = await api(`api/Alunos/${alunoId}/media`);
    if (!resposta.ok) {
        div.innerHTML = `<div class="alert alert-danger">${await lerErro(resposta)}</div>`;
        return;
    }

    const b = await resposta.json();
    const linhas = b.disciplinas.map(d => `
        <tr>
            <td>${escapar(d.disciplina)}</td>
            <td>${d.notas.map(n => formatarMedia(n)).join(" · ")}</td>
            <td class="text-center fw-bold">${formatarMedia(d.media)}</td>
            <td class="text-center">${badgeSituacao(d.situacao)}</td>
        </tr>`).join("");

    div.innerHTML = `
        <div class="d-flex justify-content-between flex-wrap gap-2 mb-3">
            <div class="d-flex align-items-center gap-3">
                ${fotoAluno(b, "foto-aluno-grande")}
                <div>
                <h6 class="titulo-secao mb-0">${escapar(b.nome)}</h6>
                <small class="text-muted">Matrícula ${escapar(b.matricula)} · ${b.quantidadeNotas} nota(s)</small>
                </div>
            </div>
            <div class="text-end">
                <div class="h4 mb-0 titulo-secao">Média ${formatarMedia(b.media)}</div>
                ${badgeSituacao(b.situacao)}
            </div>
        </div>
        ${b.disciplinas.length === 0
            ? `<p class="text-muted mb-0">Nenhuma nota lançada ainda.</p>`
            : `<div class="table-responsive"><table class="table table-ews mb-0">
                 <thead><tr><th>Disciplina</th><th>Notas (bimestres)</th><th class="text-center">Média</th><th class="text-center">Situação</th></tr></thead>
                 <tbody>${linhas}</tbody></table></div>`}
        <p class="small text-muted mt-3 mb-0">Média mínima para aprovação: ${formatarMedia(b.mediaMinima)}</p>`;
}

// ---------------- início ----------------
carregarAlunos();
