function createCard(tournamentName) {
  // Crie um novo card com os dados fornecidos
  var newCard = document.createElement("div");
  newCard.className = "card-1";
  newCard.addEventListener("click", function () {
    getTeamsByTournament(tournamentName);
  });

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

  var deleteButton = document.createElement("button");
  deleteButton.className = "delete-button";
  deleteButton.innerHTML = '<i class="material-icons">delete</i>'; // Substitua "delete" pelo ícone desejado da biblioteca Material Design

  deleteButton.addEventListener("click", function () {
    deleteTournament(tournamentName);
  });

  newCard.appendChild(cardImg);
  newCard.appendChild(cardTitle);
  newCard.appendChild(deleteButton);

  // Adicione o novo card à lista de cards existentes
  var cardContainer = document.getElementsByClassName("tour-cards")[0];
  cardContainer.appendChild(newCard);

  // Feche o popup
  closePopup();
}

function deleteTournament(tournamentName) {
  var confirmDelete = confirm("Tem certeza que deseja excluir o torneio?");
  if (confirmDelete) {
    // Enviar a solicitação para excluir o torneio
    fetch('/api/tournament/delete/' + encodeURIComponent(tournamentName), {
      method: 'DELETE',
      headers: {
        'Content-Type': 'application/json'
      }
    })
      .then(response => {
        if (response.ok) {
          // Remover o card do torneio da interface
          var cardContainer = document.getElementsByClassName("tour-cards")[0];
          var cards = cardContainer.getElementsByClassName("card-1");
          for (var i = 0; i < cards.length; i++) {
            var card = cards[i];
            var cardTitle = card.querySelector(".card-title-text");
            if (cardTitle.textContent === tournamentName) {
              cardContainer.removeChild(card);
              break;
            }
          }
        } else {
          throw new Error("Ocorreu um erro ao excluir o torneio. Status: " + response.status);
        }

      })
      .catch(error => {
        console.error("Erro:", error);
      });

  }

  // Aguardar 0,05 segundos antes de recarregar a página
  setTimeout(function () {
    window.location.reload();
  }, 50);

}



function createTournament() {
  var nameInput = document.getElementById('tournament-name');
  var tournamentNameR = nameInput.value.trim();

  // Verificar se o nome do torneio está vazio
  if (tournamentNameR === '') {
    alert('Por favor, insira um nome para o torneio.');
    return;
  }

  var teamsInput = document.getElementById('tournament-teams');
  var teams = teamsInput.value.trim().split('\n');

  // Limpar espaços em branco e caracteres extras das equipes
  teams = teams.map(function(team) {
    return team.trim();
  });

  // Verificar se há equipes adicionadas
  if (teams.length < 2 || teams.length > 32) {
    alert('Para gerar as chaves corretamente, o número de equipes deve ficar entre 2 e 32');
    return;
  }

  // Verificar se há nomes de equipe repetidos
  var uniqueTeams = [...new Set(teams)];
  if (uniqueTeams.length !== teams.length) {
    alert('Não são permitidos nomes de equipe repetidos.');
    return;
  }

  // Armazenar os dados no objeto a ser enviado ao servidor
  var requestData = {
    Name: tournamentNameR,
    Teams: teams.join('\n')
  };

  // Enviar os dados para o servidor
  fetch('/api/tournament/create-tournament', {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json'
    },
    body: JSON.stringify(requestData)
  })
    .then(response => {
      if (response.ok) {
        // Resposta de sucesso (código de status 2xx)
        // Feche o popup
        closePopup();
        window.location.reload();
      }
      else if (response.status === 400) {
        // Bad Request
        response.text().then(errorMessage => {
          console.error("Erro de requisição:", errorMessage);
        });
        alert("Você já possui um torneio com o mesmo nome.")
      }

      else {
        // Outros códigos de status
        throw new Error("Ocorreu um erro na requisição. Status: " + response.status);
      }
    })
    .then(responseData => {
      // Aqui você pode tratar a resposta do servidor, se necessário
      console.log('Resposta do servidor:', responseData);
      // Redirecionar para outra página
      //window.location.href = '../BracketsPage/index.html';
    })
    .catch(error => {
      // Caso ocorra algum erro durante a requisição
      console.error('Erro:', error);
    });
}







function limitTournamentNameLength() {
  var tournamentNameInput = document.getElementById("tournament-name");
  var maxLength = 18; // Define o número máximo de caracteres permitidos

  if (tournamentNameInput.value.length > maxLength) {
    tournamentNameInput.value = tournamentNameInput.value.slice(0, maxLength); // Trunca o texto para o número máximo de caracteres
  }
}






function getTournaments() {
  fetch('/api/tournament/get-tour', {
    method: 'GET',
    headers: {
      'Content-Type': 'application/json'
    }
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
    .then(tournaments => {
      // Aqui você pode tratar a lista de torneios recebida
      tournaments.forEach(tournament => {
        createCard(tournament.nome);
      });
    })
    .catch(error => {
      // Caso ocorra algum erro durante a requisição
      console.error('Erro:', error);
    });
}

// Chame a função getTournaments ao carregar a página
window.onload = function () {
  getTournaments();
};




function getTeamsByTournament(tournamentName) {
  // Enviar a solicitação para obter as equipes do torneio
  fetch(`/api/teams/tournament/${encodeURIComponent(tournamentName)}`, {
    method: 'GET',
    headers: {
      'Content-Type': 'application/json'
    }
  })
    .then(response => {
      if (response.ok) {
        return response.json(); // Faz o parsing da resposta como JSON
      } else {
        throw new Error("Ocorreu um erro ao obter as equipes do torneio. Status: " + response.status);
      }
    })
    .then(data => {
      // Verifique se a resposta possui a propriedade "equipes" válida
      if (data.equipes && Array.isArray(data.equipes) && data.equipes.length > 0) {
        const teams = data.equipes;

        // Recupere o valor atual do item 'equipes' no LocalStorage
        const savedTeams = localStorage.getItem('equipes');
        
        if (savedTeams !== null) {
          // Verifique se já existem equipes salvas no LocalStorage
          const parsedSavedTeams = JSON.parse(savedTeams);
          if (arraysAreEqual(teams, parsedSavedTeams)) {
            // As equipes são as mesmas, não há necessidade de salvar novamente
            console.log("As mesmas equipes já estão salvas no localStorage.");
          } else {
            // As equipes são diferentes, substitua o valor no LocalStorage
            localStorage.setItem('equipes', JSON.stringify(teams));
            console.log("Equipes retornadas com sucesso e salvas no localStorage:", teams);
          }
        } else {
          // Nenhum item 'equipes' encontrado no LocalStorage, salve as equipes
          localStorage.setItem('equipes', JSON.stringify(teams));
          console.log("Equipes retornadas com sucesso e salvas no localStorage:", teams);
        }
    
        // Redirecionar para outra página
        window.location.href = '../BracketsPage/index.html';

      } else {
        console.log("Nenhuma equipe encontrada.");
      }
    })
    .catch(error => {
      console.error("Erro:", error);
    });
}


// Função para verificar se dois arrays são iguais, independentemente da ordem
function arraysAreEqual(array1, array2) {
  if (array1.length !== array2.length) {
    return false;
  }

  const sortedArray1 = array1.slice().sort();
  const sortedArray2 = array2.slice().sort();

  return sortedArray1.every((value, index) => {
    return value === sortedArray2[index];
  });
}

// Adicione um evento de clique ao card do torneio
var tournamentCards = document.getElementsByClassName("card-1");
for (var i = 0; i < tournamentCards.length; i++) {
  (function (tournamentCard) {
    var cardTitle = tournamentCard.querySelector(".card-title-text");
    var tournamentName = cardTitle.textContent;

    tournamentCard.addEventListener("click", function () {
      getTeamsByTournament(tournamentName);
    });
  })(tournamentCards[i]);
}