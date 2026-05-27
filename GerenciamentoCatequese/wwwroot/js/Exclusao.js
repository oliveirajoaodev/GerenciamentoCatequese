var idCatequisandoExclusao = 0;

function abrirModalExclusao(elemento) {
    var idInput = elemento.closest('.dropdown-menu')?.querySelector('input[type="hidden"]');
    if (!idInput) return;
    idCatequisandoExclusao = idInput.value;
    document.getElementById('idParaExcluir').value = idCatequisandoExclusao;
    new bootstrap.Modal(document.getElementById('modalExcluir')).show();
}
