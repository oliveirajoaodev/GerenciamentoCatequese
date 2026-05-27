document.addEventListener("DOMContentLoaded", function () {
    const searchNome  = document.getElementById("searchNome");
    const filterTurma = document.getElementById("filterTurma");
    const tableBody   = document.getElementById("tabela-body");

    if (!tableBody) return;

    const tableRows = Array.from(tableBody.getElementsByTagName("tr"));
    const pageSize  = 10;
    let currentPage = 1;
    let filteredRows = [...tableRows];

    // Popula o select de turmas a partir dos dados da tabela
    const turmas = new Set();
    tableRows.forEach(row => {
        const el = row.querySelector(".turma");
        if (el) turmas.add(el.textContent.trim());
    });
    turmas.forEach(turma => {
        const option = document.createElement("option");
        option.value = turma;
        option.textContent = turma;
        filterTurma.appendChild(option);
    });

    function updateCounters() {
        const showing = document.getElementById("showing-count");
        const total   = document.getElementById("total-filtered");
        if (!showing || !total) return;

        const totalPages  = Math.ceil(filteredRows.length / pageSize) || 1;
        const start       = (currentPage - 1) * pageSize + 1;
        const end         = Math.min(currentPage * pageSize, filteredRows.length);
        showing.textContent = filteredRows.length === 0 ? "0" : `${start}–${end}`;
        total.textContent   = filteredRows.length;
    }

    function showPage(page) {
        const totalPages = Math.ceil(filteredRows.length / pageSize) || 1;
        currentPage = Math.min(Math.max(page, 1), totalPages);

        tableRows.forEach(row => row.style.display = "none");
        filteredRows
            .slice((currentPage - 1) * pageSize, currentPage * pageSize)
            .forEach(row => row.style.display = "table-row");

        const pageInfo = document.getElementById("page-info");
        if (pageInfo) pageInfo.textContent = `Página ${currentPage} de ${totalPages}`;

        const btnPrev = document.getElementById("btnPrev");
        const btnNext = document.getElementById("btnNext");
        if (btnPrev) btnPrev.disabled = currentPage === 1;
        if (btnNext) btnNext.disabled = currentPage === totalPages;

        updateCounters();
    }

    function filtrarTabela() {
        const nomeFiltro  = searchNome ? searchNome.value.toLowerCase() : "";
        const turmaFiltro = filterTurma ? filterTurma.value : "";

        filteredRows = tableRows.filter(row => {
            const nome  = row.querySelector(".nome")?.textContent.toLowerCase() ?? "";
            const turma = row.querySelector(".turma")?.textContent.trim() ?? "";
            return nome.includes(nomeFiltro) && (turmaFiltro === "" || turma === turmaFiltro);
        });

        currentPage = 1;
        showPage(currentPage);
    }

    if (searchNome)  searchNome.addEventListener("input", filtrarTabela);
    if (filterTurma) filterTurma.addEventListener("change", filtrarTabela);

    document.getElementById("btnNext")?.addEventListener("click", () => {
        if (currentPage < Math.ceil(filteredRows.length / pageSize)) showPage(currentPage + 1);
    });
    document.getElementById("btnPrev")?.addEventListener("click", () => {
        if (currentPage > 1) showPage(currentPage - 1);
    });

    showPage(1);
});
