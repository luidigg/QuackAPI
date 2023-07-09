/*function saveTourTeams() {
    var nameInput = document.getElementById('tournament-name');
    var tournamentName = nameInput.value.trim();

    // Verificar se o nome do torneio está vazio
    if (tournamentName === '') {
        alert('Por favor, insira um nome para o torneio.');
        return;
    }

    var teamsInput = document.getElementById('tournament-teams');
    var teams = teamsInput.value.trim().split('\n');

    var numTeams = teams.filter(team => team.trim() !== '').length;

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
    fetch('/api/tournaments/save', {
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


// Função para criar um torneio
function createTournament() {
    
    // Obter os valores dos campos de entrada
   
    var tournamentName = document.getElementById("tournament-name").value;
    //var tournamentTeams = document.getElementById("tournament-teams").value;

    // data atual com horario zerado
    var today = new Date();
    today.setHours(0, 0, 0, 0);

    // Montar o objeto de requisição
    var requestData = {
        Nome: tournamentName,
        DataInicio: today,
    };

    // Realizar a requisição HTTP POST para criar o torneio
    fetch("/api/tournament/create-tournament", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(requestData)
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
        .then(data => {
            console.log(data); // Exibir a resposta da API no console
            alert(data); // Exibir uma mensagem de sucesso para o usuário
        })
        .catch(error => {
            console.error(error); // Exibir erros no console
            alert("Ocorreu um erro ao criar o torneio");
        });
}


// Função para excluir um torneio
function deleteTournament(tournamentId) {
    // Realizar a requisição HTTP DELETE para excluir o torneio
    fetch(`/api/tournament/delete/${tournamentId}`, {
        method: "DELETE"
    })
        .then(response => {
            if (response.ok) {
                // Resposta de sucesso (código de status 2xx)
                console.log('okkkkk');
            } else {
                // Outros códigos de status
                throw new Error("Ocorreu um erro na requisição. Status: " + response.status);
            }
        })
        .then(data => {
            console.log(data); // Exibir a resposta da API no console
            alert(data); // Exibir uma mensagem de sucesso para o usuário
        })
        .catch(error => {
            console.error(error); // Exibir erros no console
            alert("Ocorreu um erro ao excluir o torneio");
        });
}*/

function createTournament() {
    var tournamentName = document.getElementById("tournament-name").value;
    var tournamentTeams = document.getElementById("tournament-teams").value;

    // Verifica se o usuário atingiu o limite de torneios (6 torneios por usuário)
    if (hasReachedTournamentLimit()) {
        alert("Você atingiu o limite máximo de torneios.");
        return;
    }

    // Crie um novo card com os dados fornecidos
    var newCard = document.createElement("div");
    newCard.className = "card-1";
    //newCard.onclick = openPopup;

    newCard.style.border = "4px";

    var cardImg = document.createElement("div");
    cardImg.className = "card-img";
    var img = document.createElement("img");
    img.src = "https://static.vecteezy.com/ti/fotos-gratis/p2/4493273-fundo-gradiente-verde-laranja-e-vermelho-gratis-foto.jpg";
    cardImg.appendChild(img);

    var cardTitle = document.createElement("div");
    cardTitle.className = "card-title title-white";
    var title = document.createElement("p");
    title.textContent = tournamentName;
    title.className = "card-title-text";
    if (tournamentName.length > 7) {
        title.textContent = tournamentName.slice(0, 7) + "\n" + tournamentName.slice(7);
    } else {
        title.textContent = tournamentName;
    }
    cardTitle.appendChild(title);

    newCard.appendChild(cardImg);
    newCard.appendChild(cardTitle);

    // Adicione o novo card à lista de cards existentes
    var cardContainer = document.getElementsByClassName("tour-cards")[0];
    cardContainer.appendChild(newCard);

    // Feche o popup
    closePopup();
}