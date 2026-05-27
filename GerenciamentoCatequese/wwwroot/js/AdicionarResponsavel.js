function AdicionarOuEditarResponsavel() {
    let formData = new FormData(document.getElementById('AdicionarResponsavel'));

    const params = new URLSearchParams();
    formData.forEach((value, key) => { params.append(key, value); });

    var xhr = new XMLHttpRequest();
    xhr.open("POST", "/Catequisando?handler=AdicionarResponsavel", true);
    xhr.setRequestHeader("Content-Type", "application/x-www-form-urlencoded");

    var token = document.querySelector('input[name="__RequestVerificationToken"]').value;
    xhr.setRequestHeader("RequestVerificationToken", token);

    xhr.onreadystatechange = function () {
        if (xhr.readyState !== 4) return;

        if (xhr.status === 200) {
            var data = JSON.parse(xhr.responseText);

            if (data.success) {
                let idResponsavel = data.responsavel.idResponsavelCatequisando;
                let tbody = document.querySelector("table tbody");
                let row = tbody.querySelector("tr[data-id='" + idResponsavel + "']");

                if (row) {
                    // Atualiza linha existente (edição)
                    row.querySelector(".nome").textContent = data.responsavel.nomeResponsavel;
                    var cells = row.querySelectorAll("td");
                    if (cells[1]) cells[1].textContent = data.responsavel.idTipoParentesco;
                    if (cells[2]) cells[2].textContent = data.responsavel.telefoneCelular || "";
                } else {
                    // Remove linha de "vazio" se existir
                    var emptyRow = tbody.querySelector("tr[data-empty]");
                    if (emptyRow) emptyRow.remove();

                    var newRow = document.createElement("tr");
                    newRow.setAttribute("data-id", idResponsavel);
                    newRow.className = "resp-row hover:bg-slate-50 transition-colors";
                    newRow.innerHTML =
                        '<td class="px-4 py-3 nome font-medium text-slate-800">' + data.responsavel.nomeResponsavel + '</td>' +
                        '<td class="px-4 py-3 text-slate-500">' + (data.responsavel.idTipoParentesco || "") + '</td>' +
                        '<td class="px-4 py-3 text-slate-500">' + (data.responsavel.telefoneCelular || "") + '</td>' +
                        '<td class="px-4 py-3 text-right">' +
                            '<div class="inline-flex gap-1">' +
                                '<a class="edit-link cursor-pointer p-1.5 rounded-lg text-slate-400 hover:text-amber-600 hover:bg-amber-50 transition-colors">' +
                                    '<svg class="w-4 h-4 pointer-events-none" fill="none" stroke="currentColor" viewBox="0 0 24 24">' +
                                        '<path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z"/>' +
                                    '</svg>' +
                                '</a>' +
                                '<input type="hidden" value="' + idResponsavel + '" class="id-documento" />' +
                                '<input type="hidden" value="' + (data.idCatequisandoEditar || "") + '" id="IdCatequisandoEditar" />' +
                                '<a class="exclui-link cursor-pointer p-1.5 rounded-lg text-slate-400 hover:text-red-600 hover:bg-red-50 transition-colors">' +
                                    '<svg class="w-4 h-4 pointer-events-none" fill="none" stroke="currentColor" viewBox="0 0 24 24">' +
                                        '<path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16"/>' +
                                    '</svg>' +
                                '</a>' +
                            '</div>' +
                        '</td>';

                    tbody.appendChild(newRow);
                }

                var modal = bootstrap.Modal.getInstance(document.getElementById("modal-responsavel"));
                if (modal) modal.hide();

                Swal.fire({ icon: "success", title: "Salvo!", text: data.message, confirmButtonColor: "#4f46e5", timer: 2000, showConfirmButton: false });
            } else {
                Swal.fire({ icon: "error", title: "Erro", text: "Não foi possível salvar o responsável.", confirmButtonColor: "#4f46e5" });
            }
        } else {
            Swal.fire({ icon: "error", title: "Erro", text: "Erro ao processar a requisição.", confirmButtonColor: "#4f46e5" });
        }
    };

    xhr.send(params.toString());
}
