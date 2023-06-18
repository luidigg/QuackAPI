// Script da animação de deslizar entre as pages
const signUpButton = document.getElementById('signUp');
const signInButton = document.getElementById('signIn');
const container = document.getElementById('container');

signUpButton.addEventListener('click', () => {
  container.classList.add("right-panel-active");
});

signInButton.addEventListener('click', () => {
  container.classList.remove("right-panel-active");
});


// Recebendo o token de autenticação
const responseJson = {
    token: "seu-token-de-autenticacao"
  };
  
  // Obtém o valor do token do JSON retornado
  const token = responseJson.token;
  
  // Define a data de expiração do cookie
  const expirationDate = new Date();
  expirationDate.setDate(expirationDate.getDate() + 3); // Expira em 3 dias
  
  // Define o nome e o valor do cookie
  const cookieName = "token";
  const cookieValue = token;
  
  // Monta a string do cookie
  const cookie = `${encodeURIComponent(cookieName)}=${encodeURIComponent(cookieValue)};expires=${expirationDate.toUTCString()};path=/;secure`;
  
  // Armazena o cookie no navegador
  document.cookie = cookie;
  