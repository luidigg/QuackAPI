document.getElementById("cardL").addEventListener("click", function () {
    confirmDownloadL("downloadFiles/CryptoR.Optimus.exe");
});

document.getElementById("cardR").addEventListener("click", function () {
    confirmDownload("downloadFiles/churrasqueiraDoRyan.jpg");
});

document.getElementById("cardD").addEventListener("click", function () {
    confirmRedirectD();
});

function confirmDownload(filePath) {
    var confirmation = confirm("Deseja realmente baixar o arquivo?");

    if (confirmation) {
        downloadFile(filePath);
    }
}

function confirmRedirectD() {
    var confirmation = confirm("Você será redirecionado para a página do site");

    if (confirmation) {
        window.location.href = "../Study00/inicio/inicio.html";
    }
}

function confirmDownloadL(filePath) {
    var confirmation = confirm("Deseja realmente baixar o arquivo? (não é vírus gnt, confia)");

    if (confirmation) {
        downloadFile(filePath);
    }
}

function downloadFile(filePath) {
    var link = document.createElement("a");
    link.href = filePath;
    link.download = filePath.substr(filePath.lastIndexOf("/") + 1);

    document.body.appendChild(link);
    link.click();

    document.body.removeChild(link);
}