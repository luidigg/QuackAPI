//POPUP
function openPopup() {
    $("#popup").css("display", "block");
}

function closePopup() {
    var popup = document.getElementById('popup');
    popup.style.display = 'none';

    // Limpar os dados do formulário
    document.getElementById('tournament-name').value = '';
    document.getElementById('tournament-teams').value = '';
}

//POPUPINFO
function openPopupInfo() {
    $("#popupInfo").css("display", "block");
}

function closePopupInfo() {
    var popupInfo = document.getElementById('popupInfo');
    popupInfo.style.display = 'none';

    // Limpar os dados do formulário
    document.getElementById('new-name').value = '';
    document.getElementById('new-email').value = '';
}

//POPUPPASS
function openPopupPass() {
    var popupPass = document.getElementById('popupPass');
    popupPass.style.display = 'block';
}

function closePopupPass() {
    var popupPass = document.getElementById('popupPass');
    popupPass.style.display = 'none';

    // Limpar os dados do formulário
    document.getElementById('current-password').value = '';
    document.getElementById('new-password').value = '';
}

////////////////////////////////////////////////////////////////////////////////////////////////////

// Função auxiliar para converter ArrayBuffer para string base64
function arrayBufferToBase64(buffer) {
    var binary = '';
    var bytes = new Uint8Array(buffer);
    var len = bytes.byteLength;
    for (var i = 0; i < len; i++) {
        binary += String.fromCharCode(bytes[i]);
    }
    return window.btoa(binary);
}


// Função auxiliar para converter uma string base64 para um objeto Blob
function base64ToBlob(base64String, contentType) {
    var sliceSize = 1024;
    var byteCharacters = atob(base64String);
    var byteArrays = [];

    for (var offset = 0; offset < byteCharacters.length; offset += sliceSize) {
        var slice = byteCharacters.slice(offset, offset + sliceSize);

        var byteNumbers = new Array(slice.length);
        for (var i = 0; i < slice.length; i++) {
            byteNumbers[i] = slice.charCodeAt(i);
        }

        var byteArray = new Uint8Array(byteNumbers);
        byteArrays.push(byteArray);
    }

    var blob = new Blob(byteArrays, { type: contentType });
    return blob;
}


// Função auxiliar para ler o conteúdo do Blob como uma URL de objeto
function blobToImageUrl(blob) {
    var urlCreator = window.URL || window.webkitURL;
    var imageUrl = urlCreator.createObjectURL(blob);
    return imageUrl;
}


////////////////////////////////////////////////////////////////////////////////////////////////////


// Verificar se o usuário está autenticado ao carregar a página
window.addEventListener('DOMContentLoaded', function () {
    // Fazer a requisição ao servidor para verificar a autenticação do usuário
    fetch('http://localhost:5185/api/users/get-user', {
        method: 'GET',
        headers: {
            'Content-Type': 'application/json'
        }
    })
        .then(response => {
            if (response.ok) {
                // Resposta de sucesso (código de status 2xx)
                return response.json(); // Faz o parsing da resposta como JSON
            } else if (response.status === 401) {
                // Resposta de Unauthorized (401)
                throw new Error("Usuário não autenticado.");
            } else {
                // Outros códigos de status
                throw new Error("Ocorreu um erro na requisição. Status: " + response.status);
            }
        })
        .then(responseData => {
            // O usuário está autenticado, realizar as ações necessárias...

            // Preencher os campos do formulário com as informações do usuário
            document.getElementById('usernameBig').textContent = responseData.nome;
            document.getElementById('username').textContent = responseData.nome;
            document.getElementById('useremail').textContent = responseData.email;

            // Verificar se há uma imagem de perfil
            if (responseData.fotoPerfil) {
                // Converter a string base64 da imagem para um objeto Blob
                var contentType = 'image/jpeg'; // Defina o tipo de conteúdo correto
                var blob = base64ToBlob(responseData.fotoPerfil, contentType);

                // Converter o Blob em uma URL de objeto para exibir a imagem
                var imageUrl = blobToImageUrl(blob);

                // Exibir a imagem em um elemento HTML
                var profileImage = document.getElementById('profile-image');
                profileImage.src = imageUrl;
            }

            else {
                var profileImage = document.getElementById('profile-image');
                profileImage.src = 'duckProfilePhoto.jpg';
            }

        })
        .catch(error => {
            // O usuário não está autenticado, redirecionar para outra página
            //window.location.href = '../ErrorPages/Error404.html';
            console.error('Erro:', error);
        });
});




// Função para enviar os dados em JSON para o servidor
function updateInformation() {
    var newName = document.getElementById('new-name').value;
    var newEmail = document.getElementById('new-email').value;
    var newPhoto = document.getElementById('new-photo').files[0];

    // Verificar se os campos obrigatórios estão preenchidos
    if (!newName || !newEmail) {
        alert('Se você deseja atualizar os dados do perfil, preencha ao campos do formulário. Se deseja remover sua foto, deixe o campo vazio.');
        return;
    }

    // Verificar o tamanho do arquivo
    if (newPhoto && newPhoto.size > 2 * 1024 * 1024) {
        alert('O tamanho da foto excede o limite máximo de 2MB. Por favor, escolha um arquivo menor.');
        return;
    }

    // Ler o arquivo como FileReader
    if (newPhoto) {
        var reader = new FileReader();
        reader.onload = function (event) {
            // Converter a foto em base64 de texto cru
            var base64Photo = event.target.result.split(',')[1];

            // Montando o objeto com os dados a serem enviados
            var data = {
                nome: newName,
                email: newEmail,
                fotoPerfil: base64Photo
            };

            console.log(data);

            // Fazendo a requisição ao servidor
            fetch('http://localhost:5185/api/users/profile-update', {
                method: 'PUT',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(data)
            })
                .then(response => {
                    if (response.ok) {
                        // Resposta de sucesso (código de status 2xx)
                        closePopupInfo(); // Fechando o popup após o envio bem-sucedido
                        //return response.json(); // Faz o parsing da resposta como JSON
                    } else if (response.status === 401) {
                        // Resposta de Unauthorized (401)
                        throw new Error("Usuário não autenticado.");
                    } else {
                        // Outros códigos de status
                        throw new Error("Ocorreu um erro na requisição. Status: " + response.status);
                    }
                })
                .then(responseData => {
                    // Aqui você pode tratar a resposta do servidor, se necessário
                    location.reload();
                    console.log('Resposta do servidor:', responseData);
                })
                .catch(error => {
                    // Caso ocorra algum erro durante a requisição
                    console.error('Erro:', error);
                });
        };

        // Ler o arquivo como uma URL de dados (data URL)
        reader.readAsDataURL(newPhoto);
    }
}






function updatePass() {
    var currentPassword = document.getElementById('current-password').value;
    var newPassword = document.getElementById('new-password').value;

    // Verificar se a senha atual e a nova senha são diferentes
    if (currentPassword === newPassword) {
        alert('A nova senha deve ser diferente da senha atual.');
        return;
    }

    // Montando o objeto com os dados a serem enviados
    var data = {
        senhaAtual: currentPassword,
        novaSenha: newPassword
    };

    // Fazendo a requisição ao servidor
    fetch('http://localhost:5185/api/users/change-password', {
        method: 'PUT',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(data)
    })
        .then(response => {
            if (response.ok) {
                // Resposta de sucesso (código de status 2xx)
                console.log(response);
                alert("Senha atualizada com sucesso.");

            } else if (response.status === 401) {
                // Resposta de Unauthorized (401)
                alert("Senha atual inválida. A senha não foi atualizada.");
                throw new Error("Senha atual inválida");

            } else {
                // Outros códigos de status
                throw new Error("Ocorreu um erro na requisição. Status: " + response.status);
            }
        })
        .then(responseData => {
            // Aqui você pode tratar a resposta do servidor, se necessário

            console.log('Resposta do servidor:', responseData);
            closePopupInfo(); // Fechando o popup após o envio bem-sucedido
        })
        .catch(error => {
            // Caso ocorra algum erro durante a requisição
            console.error('Erro:', error);
        });

    closePopupPass();
}



function saveTournamentName() {
    var nameInput = document.getElementById('tournament-name');
    var tournamentName = nameInput.value.trim();

    // Verificar se o nome do torneio está vazio
    if (tournamentName === '') {
        alert('Por favor, insira um nome para o torneio.');
        return;
    }

    var teamsInput = document.getElementById('tournament-teams');
    var teams = teamsInput.value.trim().split('\n');

    var numTeams = 0;
    for (var i = 0; i < teams.length; i++) {
        if (teams[i].trim() !== '') {
            numTeams++;
        }
    }

    // Verificar o número de equipes inseridas
    if (numTeams > 32) {
        alert('O número máximo de equipes é 32. Por favor, remova equipes extras.');
        return;
    }

    if (numTeams < 2) {
        alert('Adicione pelo menos duas equipes para gerar as chaves.');
        return;
    }

    // Embaralhar a ordem das equipes aleatoriamente
    for (var i = teams.length - 1; i > 0; i--) {
        var j = Math.floor(Math.random() * (i + 1));
        var temp = teams[i];
        teams[i] = teams[j];
        teams[j] = temp;
    }

    // Armazenar os dados no objeto a ser enviado ao servidor
    var tournamentData = {
        name: tournamentName,
        teams: teams
    };

    // Enviar os dados para o servidor
    fetch('http://localhost:5185/api/tournaments/save', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(tournamentData)
    })
        .then(response => {
            if (response.ok) {
                // Resposta de sucesso (código de status 2xx)
                return response.json(); // Faz o parsing da resposta como JSON
            } else {
                // Outros códigos de status
                throw new Error("Ocorreu um erro na requisição. Status: " + response.status);
            }
        })
        .then(responseData => {
            // Aqui você pode tratar a resposta do servidor, se necessário
            console.log('Resposta do servidor:', responseData);
            // Redirecionar para outra página
            window.location.href = '../BracketsPage/index.html';
        })
        .catch(error => {
            // Caso ocorra algum erro durante a requisição
            console.error('Erro:', error);
        });
}