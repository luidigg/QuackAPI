// Script da animação de deslizar entre as pages
const signUpButton = document.getElementById('signUp');
const signInButton = document.getElementById('signIn');

const signUpForm = document.getElementById('signUpForm');
const signInForm = document.getElementById('signInForm');

signUpButton.addEventListener('click', () => {
  container.classList.add("right-panel-active");
});

signInButton.addEventListener('click', () => {
  container.classList.remove("right-panel-active");
});


///////////////////

signUpForm.addEventListener("submit", function (event) {
  event.preventDefault();

  const nome = document.querySelector("#container .sign-up-container input[name='Nome']").value;
  const email = document.querySelector("#container .sign-up-container input[name='Email']").value;
  const senha = document.querySelector("#container .sign-up-container input[name='Senha']").value;

  const user = {
    nome: nome,
    email: email,
    senha: senha,
    fotoPerfil: "",
    torneios: [],
    registroatividades: []
  };

  fetch(signUpForm.action, {
    method: signUpForm.method,
    headers: {
      "Content-Type": "application/json"
    },
    body: JSON.stringify(user)
  })
    .then(response => response.json())
    .then(data => {
      // Processar a resposta da API após o registro
      console.log(data);

      // Verificar se a resposta contém a propriedade "message" indicando sucesso
      if (data.message === "Registro concluído com sucesso.") {
        // Redirecionar para outra página após o registro bem-sucedido
        window.location.href = "testToken.html";
      }
    })
    .catch(error => {
      // Lidar com erros de requisição
      console.error(error);
    });
});


signInForm.addEventListener("submit", function (event) {
  event.preventDefault();

  const email = document.querySelector("#container .sign-in-container input[name='Email']").value;
  const senha = document.querySelector("#container .sign-in-container input[name='Senha']").value;

  const user = {
    email: email,
    senha: senha
  };

  fetch(signInForm.action, {
    method: signInForm.method,
    headers: {
      "Content-Type": "application/json"
    },
    body: JSON.stringify(user)
  })
    .then(response => response.json())
    .then(data => {
      // Processar a resposta da API após o login
      console.log(data);
      // Redirecionar para outra página após o login bem-sucedido
      window.location.href = "testToken.html";
    })
    .catch(error => {
      // Lidar com erros de requisição
      console.error(error);
    });
});
