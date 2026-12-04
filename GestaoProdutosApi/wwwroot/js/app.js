const API_BASE_URL = "/api";
const TOKEN_KEY = "jwt_token";
const USER_KEY = "user_info";

let categoriasCache = [];
let produtosCache = [];
let editProdutoModalInstance = null;
let editCategoriaModalInstance = null;

document.addEventListener("DOMContentLoaded", () => {
    editProdutoModalInstance = new bootstrap.Modal(document.getElementById("editProdutoModal"));
    editCategoriaModalInstance = new bootstrap.Modal(document.getElementById("editCategoriaModal"));

    document.getElementById("loginForm").addEventListener("submit", handleLogin);
    document.getElementById("registerForm").addEventListener("submit", handleRegister);
    document.getElementById("btnLogout").addEventListener("click", handleLogout);

    document.getElementById("produtoForm").addEventListener("submit", handleCreateProduto);
    document.getElementById("editProdutoForm").addEventListener("submit", handleUpdateProduto);
    document.getElementById("btnRecarregarProdutos").addEventListener("click", loadProdutos);

    document.getElementById("categoriaForm").addEventListener("submit", handleCreateCategoria);
    document.getElementById("editCategoriaForm").addEventListener("submit", handleUpdateCategoria);
    document.getElementById("btnRecarregarCategorias").addEventListener("click", loadCategorias);

    syncAuthUI();
});

function getToken() {
    return localStorage.getItem(TOKEN_KEY);
}

function getUserInfo() {
    const raw = localStorage.getItem(USER_KEY);
    return raw ? JSON.parse(raw) : null;
}

function saveSession(authData) {
    localStorage.setItem(TOKEN_KEY, authData.token);
    localStorage.setItem(USER_KEY, JSON.stringify({
        nome: authData.nome,
        email: authData.email,
        role: authData.role
    }));
}

function clearSession() {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(USER_KEY);
}

function syncAuthUI() {
    const token = getToken();
    const user = getUserInfo();
    const authSection = document.getElementById("authSection");
    const appSection = document.getElementById("appSection");
    const navbarUserArea = document.getElementById("navbarUserArea");
    const userBadge = document.getElementById("userBadge");

    if (token && user) {
        authSection.style.display = "none";
        appSection.style.display = "block";
        navbarUserArea.style.setProperty("display", "flex", "important");
        userBadge.textContent = `${user.nome} (${user.role})`;
        loadInitialData();
    } else {
        authSection.style.display = "flex";
        appSection.style.display = "none";
        navbarUserArea.style.setProperty("display", "none", "important");
        userBadge.textContent = "";
    }
}

async function loadInitialData() {
    await loadCategorias();
    await loadProdutos();
}

function showAlert(message, type = "info") {
    const container = document.getElementById("alertContainer");
    const wrapper = document.createElement("div");
    wrapper.className = `alert alert-${type} alert-dismissible fade show`;
    wrapper.role = "alert";
    wrapper.innerHTML = `
        ${escapeHtml(message)}
        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Fechar"></button>
    `;
    container.replaceChildren(wrapper);
}

function escapeHtml(text) {
    const div = document.createElement("div");
    div.textContent = text ?? "";
    return div.innerHTML;
}

async function fetchWithFriendlyError(url, options) {
    try {
        return await fetch(url, options);
    } catch {
        throw new Error("Não foi possível conectar à API. Verifique se o servidor está em execução.");
    }
}

function validateForm(form) {
    if (!form.checkValidity()) {
        form.classList.add("was-validated");
        showAlert("Verifique os campos destacados no formulário.", "warning");
        return false;
    }
    form.classList.remove("was-validated");
    return true;
}

function resetForm(form) {
    form.reset();
    form.classList.remove("was-validated");
}

async function apiFetch(endpoint, options = {}) {
    const headers = {
        "Content-Type": "application/json",
        ...(options.headers || {})
    };

    const token = getToken();
    if (token) {
        headers["Authorization"] = `Bearer ${token}`;
    }

    const response = await fetchWithFriendlyError(`${API_BASE_URL}${endpoint}`, {
        ...options,
        headers
    });

    if (response.status === 204) {
        return null;
    }

    let data = null;
    const contentType = response.headers.get("content-type") || "";
    if (contentType.includes("application/json")) {
        data = await response.json();
    }

    if (!response.ok) {
        const errorMsg = extractErrorMessage(response.status, data);
        if (response.status === 401 && endpoint !== "/auth/login") {
            clearSession();
            syncAuthUI();
        }
        throw new Error(errorMsg);
    }

    return data;
}

function extractErrorMessage(status, data) {
    if (status === 409) {
        return data?.message || "Conflito (409): o registro já existe ou possui vínculos.";
    }
    if (status === 401) {
        return data?.message || "Não autorizado (401). Faça login novamente.";
    }
    if (status === 403) {
        return "Acesso negado (403): apenas usuários com perfil Admin podem executar esta operação.";
    }
    if (data?.errors && typeof data.errors === "object") {
        const messages = Object.values(data.errors).flat();
        if (messages.length > 0) {
            return messages.join(" ");
        }
    }
    if (data?.message) {
        return data.message;
    }
    return `Erro na requisição (HTTP ${status}).`;
}

async function handleLogin(event) {
    event.preventDefault();
    if (!validateForm(event.target)) return;
    const email = document.getElementById("loginEmail").value.trim();
    const senha = document.getElementById("loginSenha").value;

    try {
        const authData = await apiFetch("/auth/login", {
            method: "POST",
            body: JSON.stringify({ email, senha })
        });
        saveSession(authData);
        showAlert(`Bem-vindo(a), ${authData.nome}!`, "success");
        syncAuthUI();
    } catch (error) {
        showAlert(error.message, "danger");
    }
}

async function handleRegister(event) {
    event.preventDefault();
    if (!validateForm(event.target)) return;
    const nome = document.getElementById("regNome").value.trim();
    const email = document.getElementById("regEmail").value.trim();
    const senha = document.getElementById("regSenha").value;
    const role = document.getElementById("regRole").value;

    try {
        const authData = await apiFetch("/auth/register", {
            method: "POST",
            body: JSON.stringify({ nome, email, senha, role })
        });
        saveSession(authData);
        showAlert(`Conta criada com sucesso! Bem-vindo(a), ${authData.nome}.`, "success");
        syncAuthUI();
    } catch (error) {
        showAlert(error.message, "danger");
    }
}

function handleLogout() {
    clearSession();
    showAlert("Sessão encerrada.", "info");
    syncAuthUI();
}

async function loadCategorias() {
    try {
        categoriasCache = await apiFetch("/categorias", { method: "GET" });
        renderCategoriaSelects();
        renderCategoriasTable();
    } catch (error) {
        showAlert(error.message, "danger");
    }
}

function renderCategoriaSelects() {
    const selects = [
        document.getElementById("produtoCategoriaId"),
        document.getElementById("editProdutoCategoriaId")
    ];

    selects.forEach((select, idx) => {
        const currentValue = select.value;
        select.innerHTML = idx === 0 ? '<option value="">Selecione...</option>' : "";
        categoriasCache.forEach(cat => {
            const option = document.createElement("option");
            option.value = cat.id;
            option.textContent = cat.nome;
            select.appendChild(option);
        });
        if (currentValue) {
            select.value = currentValue;
        }
    });
}

function renderCategoriasTable() {
    const tbody = document.getElementById("categoriasTableBody");
    if (categoriasCache.length === 0) {
        tbody.innerHTML = '<tr><td colspan="5" class="text-center text-muted py-3">Nenhuma categoria cadastrada.</td></tr>';
        return;
    }

    tbody.innerHTML = categoriasCache.map(cat => `
        <tr>
            <td>${cat.id}</td>
            <td class="fw-medium">${escapeHtml(cat.nome)}</td>
            <td>${escapeHtml(cat.descricao || "-")}</td>
            <td>
                <span class="badge ${cat.ativo ? "bg-success" : "bg-secondary"}">
                    ${cat.ativo ? "Ativo" : "Inativo"}
                </span>
            </td>
            <td class="text-end">
                <button class="btn btn-sm btn-outline-primary me-1" onclick="openEditCategoria(${cat.id})">
                    <i class="bi bi-pencil"></i> Editar
                </button>
                <button class="btn btn-sm btn-outline-danger" onclick="deleteCategoria(${cat.id})">
                    <i class="bi bi-trash"></i> Excluir
                </button>
            </td>
        </tr>
    `).join("");
}

async function handleCreateCategoria(event) {
    event.preventDefault();
    if (!validateForm(event.target)) return;
    const payload = {
        nome: document.getElementById("categoriaNome").value.trim(),
        descricao: document.getElementById("categoriaDescricao").value.trim() || null,
        ativo: document.getElementById("categoriaAtivo").checked
    };

    try {
        await apiFetch("/categorias", {
            method: "POST",
            body: JSON.stringify(payload)
        });
        resetForm(event.target);
        document.getElementById("categoriaAtivo").checked = true;
        showAlert("Categoria cadastrada com sucesso!", "success");
        await loadCategorias();
    } catch (error) {
        showAlert(error.message, "warning");
    }
}

window.openEditCategoria = function (id) {
    const cat = categoriasCache.find(c => c.id === id);
    if (!cat) return;

    document.getElementById("editCategoriaId").value = cat.id;
    document.getElementById("editCategoriaNome").value = cat.nome;
    document.getElementById("editCategoriaDescricao").value = cat.descricao || "";
    document.getElementById("editCategoriaAtivo").checked = cat.ativo;
    editCategoriaModalInstance.show();
};

async function handleUpdateCategoria(event) {
    event.preventDefault();
    if (!validateForm(event.target)) return;
    const id = document.getElementById("editCategoriaId").value;
    const payload = {
        nome: document.getElementById("editCategoriaNome").value.trim(),
        descricao: document.getElementById("editCategoriaDescricao").value.trim() || null,
        ativo: document.getElementById("editCategoriaAtivo").checked
    };

    try {
        await apiFetch(`/categorias/${id}`, {
            method: "PUT",
            body: JSON.stringify(payload)
        });
        editCategoriaModalInstance.hide();
        showAlert("Categoria atualizada com sucesso!", "success");
        await loadCategorias();
        await loadProdutos();
    } catch (error) {
        showAlert(error.message, "warning");
    }
}

window.deleteCategoria = async function (id) {
    if (!confirm("Deseja realmente excluir esta categoria?")) return;

    try {
        await apiFetch(`/categorias/${id}`, { method: "DELETE" });
        showAlert("Categoria excluída com sucesso!", "success");
        await loadCategorias();
    } catch (error) {
        showAlert(error.message, "warning");
    }
};

async function loadProdutos() {
    try {
        produtosCache = await apiFetch("/produtos", { method: "GET" });
        renderProdutosTable();
    } catch (error) {
        showAlert(error.message, "danger");
    }
}

function renderProdutosTable() {
    const tbody = document.getElementById("produtosTableBody");
    if (produtosCache.length === 0) {
        tbody.innerHTML = '<tr><td colspan="6" class="text-center text-muted py-3">Nenhum produto cadastrado.</td></tr>';
        return;
    }

    tbody.innerHTML = produtosCache.map(prod => `
        <tr>
            <td>${prod.id}</td>
            <td>
                <div class="fw-medium">${escapeHtml(prod.nome)}</div>
                <small class="text-muted">${escapeHtml(prod.descricao || "")}</small>
            </td>
            <td><span class="badge bg-info text-dark">${escapeHtml(prod.categoriaNome)}</span></td>
            <td>R$ ${Number(prod.preco).toFixed(2)}</td>
            <td>${prod.quantidadeEstoque}</td>
            <td class="text-end">
                <button class="btn btn-sm btn-outline-primary me-1" onclick="openEditProduto(${prod.id})">
                    <i class="bi bi-pencil"></i> Editar
                </button>
                <button class="btn btn-sm btn-outline-danger" onclick="deleteProduto(${prod.id})">
                    <i class="bi bi-trash"></i> Excluir
                </button>
            </td>
        </tr>
    `).join("");
}

async function handleCreateProduto(event) {
    event.preventDefault();
    if (!validateForm(event.target)) return;
    const payload = {
        nome: document.getElementById("produtoNome").value.trim(),
        descricao: document.getElementById("produtoDescricao").value.trim() || null,
        preco: parseFloat(document.getElementById("produtoPreco").value) || 0,
        quantidadeEstoque: parseInt(document.getElementById("produtoEstoque").value, 10),
        categoriaId: parseInt(document.getElementById("produtoCategoriaId").value, 10) || 0
    };

    if (Number.isNaN(payload.quantidadeEstoque)) {
        payload.quantidadeEstoque = -1;
    }

    try {
        await apiFetch("/produtos", {
            method: "POST",
            body: JSON.stringify(payload)
        });
        resetForm(event.target);
        showAlert("Produto cadastrado com sucesso!", "success");
        await loadProdutos();
    } catch (error) {
        showAlert(error.message, "warning");
    }
}

window.openEditProduto = function (id) {
    const prod = produtosCache.find(p => p.id === id);
    if (!prod) return;

    document.getElementById("editProdutoId").value = prod.id;
    document.getElementById("editProdutoNome").value = prod.nome;
    document.getElementById("editProdutoDescricao").value = prod.descricao || "";
    document.getElementById("editProdutoPreco").value = prod.preco;
    document.getElementById("editProdutoEstoque").value = prod.quantidadeEstoque;
    document.getElementById("editProdutoCategoriaId").value = prod.categoriaId;
    editProdutoModalInstance.show();
};

async function handleUpdateProduto(event) {
    event.preventDefault();
    if (!validateForm(event.target)) return;
    const id = document.getElementById("editProdutoId").value;
    const payload = {
        nome: document.getElementById("editProdutoNome").value.trim(),
        descricao: document.getElementById("editProdutoDescricao").value.trim() || null,
        preco: parseFloat(document.getElementById("editProdutoPreco").value) || 0,
        quantidadeEstoque: parseInt(document.getElementById("editProdutoEstoque").value, 10),
        categoriaId: parseInt(document.getElementById("editProdutoCategoriaId").value, 10) || 0
    };

    if (Number.isNaN(payload.quantidadeEstoque)) {
        payload.quantidadeEstoque = -1;
    }

    try {
        await apiFetch(`/produtos/${id}`, {
            method: "PUT",
            body: JSON.stringify(payload)
        });
        editProdutoModalInstance.hide();
        showAlert("Produto atualizado com sucesso!", "success");
        await loadProdutos();
    } catch (error) {
        showAlert(error.message, "warning");
    }
}

window.deleteProduto = async function (id) {
    if (!confirm("Deseja realmente excluir este produto?")) return;

    try {
        await apiFetch(`/produtos/${id}`, { method: "DELETE" });
        showAlert("Produto excluído com sucesso!", "success");
        await loadProdutos();
    } catch (error) {
        showAlert(error.message, "warning");
    }
};
