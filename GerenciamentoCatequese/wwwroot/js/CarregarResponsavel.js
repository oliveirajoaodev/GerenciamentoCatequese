document.addEventListener("DOMContentLoaded", function () {
    // Event delegation para garantir que novos botões também sejam capturados
    document.addEventListener("click", function (event) {
        if (event.target.classList.contains("edit-link")) {
            let idResponsavel = event.target.closest("tr").querySelector(".id-documento").value;
            let IdCatequisandoEditar = document.getElementById("IdCatequisandoEditar").value;

            if (!idResponsavel) {
                console.error("ID do responsável não encontrado.");
                return;
            }

            let params = new URLSearchParams({ id: idResponsavel, IdCatequisandoEditarGet: IdCatequisandoEditar });
            let xhr = new XMLHttpRequest();
            xhr.open("GET", `/Catequisando?handler=GetResponsavel&` + params.toString(), true);
            xhr.onreadystatechange = function () {
                if (xhr.readyState === 4 && xhr.status === 200) {
                    let responsavel = JSON.parse(xhr.responseText);
                    if (!responsavel) return;

                    document.getElementById("modal-responsavel").querySelector(".modal-title").textContent = "Editar Responsável";

                    document.getElementById("NomeResponsavel").value = responsavel.nomeResponsavel;
                    document.getElementById("ParentescoResponsavel").value = responsavel.idTipoParentesco;
                    document.getElementById("DataNascimentoResponsavel").value = responsavel.dataNascimentoResponsavel? responsavel.dataNascimentoResponsavel.split("T")[0] : "";
                    document.getElementById("Religiao").value = responsavel.religiao;
                    document.getElementById("ProfissaoResponsavel").value = responsavel.profissaoResponsavel;
                    document.getElementById("DataCasamento").value = responsavel.dataCasamento ? responsavel.dataCasamento.split("T")[0] : "";

                    document.getElementById("batizadoResponsavel").checked = responsavel.batismo;
                    document.getElementById("eucatistiaResponsavel").checked = responsavel.eucaristia;
                    document.getElementById("crismaResponsavel").checked = responsavel.crisma;
                    document.getElementById("matrimonioResponsavel").checked = responsavel.matrimonio;
                    document.getElementById("CheckboxDizimistaResponsavel").checked = responsavel.dizimista;
                    document.getElementById("CheckboxPastoralResponsavel").checked = responsavel.outraPastoral;

                    document.getElementById("DescricaoPastoralResponsavel").value = responsavel.descricaoOutraPastoral || "";
                    document.getElementById("CelularResponsavel").value = responsavel.telefoneCelular;
                    document.getElementById("IdResponsavelCatequisando").value = responsavel.idResponsavelCatequisando;

                    // Exibir o modal
                    let modal = new bootstrap.Modal(document.getElementById("modal-responsavel"));
                    modal.show();
                }
            };
            xhr.send();
        }
    });

    document.addEventListener("click", function (event) {

        if (event.target.classList.contains("exclui-link")) {

            event.preventDefault(); // impede comportamento padrão do <a>

            let linha = event.target.closest("tr");
            let idResponsavel = linha.querySelector(".id-documento").value;
            let IdCatequisandoEditar =
                document.getElementById("IdCatequisandoEditar").value;

            if (!idResponsavel) {
                console.error("ID não encontrado.");
                return;
            }

            Swal.fire({
                title: "Deseja excluir?",
                text: "Essa ação não poderá ser desfeita.",
                icon: "warning",
                showCancelButton: true,
                confirmButtonText: "Sim, excluir",
                cancelButtonText: "Cancelar",
                confirmButtonColor: "#d33"
            }).then((result) => {

                if (result.isConfirmed) {

                    const params = new URLSearchParams();
                    params.append("id", idResponsavel);
                    params.append("IdCatequisandoEditar", IdCatequisandoEditar);

                    var xhr = new XMLHttpRequest();
                    xhr.open('POST', '/Catequisando?handler=RemoverResponsavel', true);
                    xhr.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded');

                    var token = document.querySelector('input[name="__RequestVerificationToken"]').value;
                    xhr.setRequestHeader('RequestVerificationToken', token);

                    xhr.onreadystatechange = function () {

                        if (xhr.readyState === 4) {

                            if (xhr.status === 200) {

                                var data = JSON.parse(xhr.responseText);

                                Swal.fire({
                                    title: "Excluído!",
                                    text: data.message,
                                    icon: "success"
                                }).then(() => {
                                    window.location.reload();
                                });

                            } else {

                                Swal.fire({
                                    title: "Erro!",
                                    text: "Erro ao excluir.",
                                    icon: "error"
                                });

                            }
                        }
                    };

                    xhr.send(params.toString());
                }

            });

        }
    });
});
