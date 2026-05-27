function startProcess() {

    let container = document.getElementById("DadosPessoais");
    let campos = container.querySelectorAll("input, select, textarea");

    let camposVazios = 0;

    campos.forEach(campo => {

        if (campo.type === "hidden") return;
        if (campo.type === "checkbox") return;
        if (campo.disabled) return;

        if (!campo.value || campo.value.trim() === "") {
            camposVazios++;
        }

    });

    // 🔎 Se houver campos vazios
    if (camposVazios > 0) {

        Swal.fire({
            title: "Campos não preenchidos",
            text: "Existem " + camposVazios + " campo(s) não preenchido(s). Deseja enviar mesmo assim?",
            icon: "warning",
            showCancelButton: true,
            confirmButtonText: "Estou de acordo",
            cancelButtonText: "Revisar",
            confirmButtonColor: "#28a745",
            cancelButtonColor: "#d33"
        }).then((result) => {

            if (result.isConfirmed) {
                enviarFormulario(); // mantém seu fluxo
            }

        });

        return; // ⛔ impede envio automático
    }

    // Se estiver tudo preenchido
    enviarFormulario();
}

function enviarFormulario() {

    abrirEManterPor10s();

    let formData = new FormData(document.getElementById('SalvarDadosPessoais'));

    const params = new URLSearchParams();
    formData.forEach((value, key) => {
        params.append(key, value);
    });

    var xhr = new XMLHttpRequest();
    xhr.open('POST', '/Catequisando?handler=SalvarDadosPessoais', true);
    xhr.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded');

    var token = document.querySelector('input[name="__RequestVerificationToken"]').value;
    xhr.setRequestHeader('RequestVerificationToken', token);

    xhr.onreadystatechange = function () {
        if (xhr.readyState === 4) {
            if (xhr.status === 200) {

                var data = JSON.parse(xhr.responseText);

                Swal.fire({
                    title: "Sucesso!",
                    text: data.message,
                    icon: "success",
                    confirmButtonColor: "#3085d6"
                });

                document.getElementById('IdCatequisandoDocumento').value = data.idcatequisandoresponsavel;
                document.getElementById('IdCatequisandoResponsavel').value = data.idcatequisandoresponsavel;
                document.getElementById('IdCatequisandoObservacao').value = data.idcatequisandoresponsavel;
                document.getElementById('IdCatequisandoEditar').value = data.idcatequisandoresponsavel;

                step('DadosPessoais', 'DadosResponsaveis', 1);

            } else {

                Swal.fire({
                    title: "Erro!",
                    text: "Erro ao processar a requisição",
                    icon: "error"
                });

            }
        }
    };

    xhr.send(params.toString());
}

function abrirEManterPor10s() {
    var modalElem = document.getElementById("modal-small");

    if (!modalElem) {
        console.error("Modal não encontrado!");
        return;
    }

    modalElem.style.display = "block";// Abre o modal

    setTimeout(function () {
        modalElem.style.display = "none";
    }, 3000); // 10 segundos (10000 milissegundos)
}