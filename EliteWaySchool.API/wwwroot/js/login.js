const authURL = "/api/Auth";

// Se já estiver logado, vai direto para o painel
if (localStorage.getItem("token")) {
    window.location.href = "principal.html";
}

function mostrarAlerta(mensagem, tipo = "danger") {
    document.getElementById("alerta").innerHTML = `
        <div class="alert alert-${tipo} alert-dismissible fade show" role="alert">
            ${mensagem}
            <button type="button" class="btn-close" data-bs-dismiss="alert" onclick="this.parentElement.remove()"></button>
        </div>`;
}

function lerCampos() {
    const usuario = document.getElementById("authUsuario").value.trim();
    const senha = document.getElementById("authSenha").value;
    if (!usuario || !senha) {
        mostrarAlerta("Preencha usuário e senha.");
        return null;
    }
    return { usuario, senha };
}

// Lê a mensagem de erro que a API devolveu (nosso padrão { mensagem } ou validação do ASP.NET)
async function lerErro(resposta) {
    try {
        const dados = await resposta.json();
        if (dados.mensagem) return dados.mensagem;
        if (dados.errors) return Object.values(dados.errors).flat().join("<br>");
    } catch { }
    return "Não foi possível concluir a operação.";
}

async function cadastrar() {
    const dados = lerCampos();
    if (!dados) return;

    try {
        const resposta = await fetch(`${authURL}/registrar`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(dados)
        });

        if (resposta.ok) {
            mostrarAlerta("Acesso criado! Agora clique em <strong>Entrar</strong>.", "success");
        } else {
            mostrarAlerta(await lerErro(resposta));
        }
    } catch {
        mostrarAlerta("Erro de conexão com o servidor.");
    }
}

async function login(evento) {
    evento.preventDefault();
    const dados = lerCampos();
    if (!dados) return;

    try {
        const resposta = await fetch(`${authURL}/login`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(dados)
        });

        if (resposta.ok) {
            const json = await resposta.json();
            localStorage.setItem("token", json.token);
            localStorage.setItem("usuario", json.usuario);
            window.location.href = "principal.html";
        } else {
            mostrarAlerta(await lerErro(resposta));
        }
    } catch {
        mostrarAlerta("Erro de conexão com o servidor.");
    }
}

document.getElementById("formLogin").addEventListener("submit", login);
document.getElementById("btnCadastrar").addEventListener("click", cadastrar);
