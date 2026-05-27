document.addEventListener('DOMContentLoaded', function () {

    //-------------------------------
    // FORMATAÇÃO DO TELEFONE
    //-------------------------------
    function aplicarMascaraTelefone(input) {
        input.addEventListener("input", function () {
            let valor = input.value.replace(/\D/g, "");
            if (valor.length > 11) valor = valor.slice(0, 11);
            if (valor.length >= 11)      valor = valor.replace(/^(\d{2})(\d{5})(\d{4})$/, "($1) $2-$3");
            else if (valor.length >= 7)  valor = valor.replace(/^(\d{2})(\d{4})(\d{0,4})$/, "($1) $2-$3");
            else if (valor.length >= 3)  valor = valor.replace(/^(\d{2})(\d{0,5})$/, "($1) $2");
            else if (valor.length >= 1)  valor = valor.replace(/^(\d{0,2})$/, "($1");
            input.value = valor;
        });
    }

    const inputCelular = document.getElementById("CelularCatequista");
    if (inputCelular) aplicarMascaraTelefone(inputCelular);

    const inputCelularResp = document.getElementById("CelularResponsavelCatequistaInput");
    if (inputCelularResp) aplicarMascaraTelefone(inputCelularResp);


    //-------------------------------
    // VARIÁVEIS DO CROP
    //-------------------------------
    let cropper = null;

    const inputFoto           = document.getElementById('inputFoto');
    const imagemParaRecorte   = document.getElementById('imagemParaRecorte');
    const imagemFinal         = document.getElementById('imagemFinal');
    const avatarPlaceholder   = document.getElementById('avatarPlaceholder');
    const imagemRecortadaInput = document.getElementById('imagemRecortada');
    const modalEl             = document.getElementById('cropModal');
    const confirmarCorteBtn   = document.getElementById('confirmarCorte');
    const fecharCropBtn       = document.getElementById('fecharCropModal');
    const cancelarCorteBtn    = document.getElementById('cancelarCorte');


    //-------------------------------
    // 1) Carregar imagem do servidor
    //-------------------------------
    const fotoServidor = imagemFinal ? imagemFinal.dataset.foto : '';

    if (fotoServidor && fotoServidor.trim() !== '') {
        imagemFinal.src = fotoServidor;
        imagemFinal.style.display = 'block';
        if (avatarPlaceholder) avatarPlaceholder.style.display = 'none';

        imagemFinal.onerror = function () {
            imagemFinal.style.display = 'none';
            if (avatarPlaceholder) avatarPlaceholder.style.display = 'flex';
            imagemFinal.removeAttribute('src');
        };
    }


    //-------------------------------
    // 2) Funções do modal customizado
    //-------------------------------
    function abrirCropModal() {
        modalEl.classList.remove('hidden');
        if (cropper) { cropper.destroy(); cropper = null; }
        cropper = new Cropper(imagemParaRecorte, {
            aspectRatio: 1,
            viewMode: 1,
            autoCropArea: 1,
            movable: true,
            zoomable: true,
            cropBoxMovable: true,
            cropBoxResizable: true
        });
    }

    function fecharCropModal() {
        modalEl.classList.add('hidden');
        if (cropper) { cropper.destroy(); cropper = null; }
    }


    //-------------------------------
    // 3) Ao selecionar arquivo → abrir cropper
    //-------------------------------
    if (inputFoto) {
        inputFoto.addEventListener('change', function (e) {
            const file = e.target.files?.[0];
            if (!file) return;

            const reader = new FileReader();
            reader.onload = function (ev) {
                imagemParaRecorte.src = ev.target.result;
                abrirCropModal();
            };
            reader.readAsDataURL(file);
        });
    }


    //-------------------------------
    // 4) Confirmar corte
    //-------------------------------
    if (confirmarCorteBtn) {
        confirmarCorteBtn.addEventListener('click', function () {
            if (!cropper) return;

            const canvas = cropper.getCroppedCanvas({ width: 150, height: 150 });
            const base64Image = canvas.toDataURL('image/png');

            imagemRecortadaInput.value = base64Image;
            imagemFinal.src = base64Image;
            imagemFinal.style.display = 'block';
            if (avatarPlaceholder) avatarPlaceholder.style.display = 'none';

            fecharCropModal();
        });
    }


    //-------------------------------
    // 5) Fechar modal
    //-------------------------------
    if (fecharCropBtn)    fecharCropBtn.addEventListener('click', fecharCropModal);
    if (cancelarCorteBtn) cancelarCorteBtn.addEventListener('click', fecharCropModal);

    modalEl.addEventListener('click', function (e) {
        if (e.target === modalEl) fecharCropModal();
    });

});
