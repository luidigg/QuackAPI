const loginRegisterButton = document.getElementById('loginRegisterButton');

// Adiciona um evento de clique ao botão
loginRegisterButton.addEventListener('click', function() {
  // Redireciona para a página desejada
  window.location.href = '../LoginPage--/login.html';
});





/*/ Obtém uma referência para o botão
const loginRegisterButton = document.getElementById('loginRegisterButton');

// Define o estado inicial de autenticação
let isLoggedIn = false;

// Função para alternar o rótulo do botão com base no estado de autenticação
function updateButtonLabel() {
  if (isLoggedIn) {
    loginRegisterButton.textContent = 'Logout';
  } else {
    loginRegisterButton.textContent = 'Login';
  }
}

// Simulação de verificação de autenticação (substitua por sua lógica real)
function checkAuthentication() {
  // Simula uma verificação assíncrona (exemplo: usando uma Promise)
  return new Promise((resolve) => {
    // Suponha que você faça alguma verificação de autenticação assíncrona aqui
    // Verificamos apenas se o usuário está autenticado após 2 segundos
    setTimeout(() => {
      const isAuthenticated = true; // Simulação de resultado de autenticação

      // Atualiza o estado de autenticação
      isLoggedIn = isAuthenticated;

      // Atualiza o rótulo do botão
      updateButtonLabel();

      // Resolva a Promise com o estado de autenticação
      resolve(isAuthenticated);
    }, 2000);
  });
}

// Verifica a autenticação do usuário ao carregar a página
checkAuthentication().then((isAuthenticated) => {
  // Opcional: Você pode fazer algo com o resultado da verificação aqui
  console.log('Usuário autenticado:', isAuthenticated);
});

// Adiciona um ouvinte de evento para alternar o rótulo quando o botão for clicado
loginRegisterButton.addEventListener('click', () => {
  // Simula um processo de login/logout (substitua por sua lógica real)
  if (isLoggedIn) {
    // Simula um logout
    isLoggedIn = false;
    updateButtonLabel();
  } else {
    // Simula um login
    checkAuthentication();
  }
});*/
