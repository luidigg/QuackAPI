const loginRegisterButton = document.getElementById('loginRegisterButton');

// Adiciona um evento de clique ao botão
loginRegisterButton.addEventListener('click', function() {
  // Redireciona para a página desejada
  window.location.href = '../LoginPage--/login.html';
});

/* A ideia aqui é a de implantar uma função que, verifique a validade do token do usuário caso
ele tenha, e mude o texto e o link para que ele possa entrar direto na sua página de perfil, sem precisar
necessariamente passar pelo login de novo.  */