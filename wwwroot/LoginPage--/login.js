const signUpButton = document.getElementById('signUp');
const signInButton = document.getElementById('signIn');
const overlay = document.getElementById('overlay');
const signUpForm = document.getElementById('signUpForm');
const signInForm = document.getElementById('signInForm');


// Script da animação de deslizar entre as pages
signUpButton.addEventListener('click', () => {
  container.classList.add("right-panel-active");
});

signInButton.addEventListener('click', () => {
  container.classList.remove("right-panel-active");
});


/////// Verificação de dispositivo do usuário ////////////////

// Verificar se é um dispositivo móvel
function isMobileDevice() {
  return /Android|webOS|iPhone|iPad|iPod|BlackBerry|IEMobile|Opera Mini/i.test(navigator.userAgent);
}

// Verificar o tamanho da tela
function checkScreenSize() {
  var screenWidth = window.innerWidth;

  if (isMobileDevice() || screenWidth <= 550) {
    // Dispositivo móvel com tela menor que 550 pixels
    window.location.href = "login-smartphone/login-small.html";
  }
}

// Executar a verificação quando a página carregar ou redimensionar a tela
window.addEventListener('load', checkScreenSize);
window.addEventListener('resize', checkScreenSize);


////////////////////////////////////////////////////////



// LOADING SIMBOL
function showLoadingIcon(buttonId, loadingIconId) {
  const submitBtn = document.getElementById(buttonId);
  const loadingIcon = document.getElementById(loadingIconId);
  const overlay = document.querySelector(".loading-overlay");

  if (!loadingIcon) {
    const loadingIcon = document.createElement("div");
    loadingIcon.id = loadingIconId;
    loadingIcon.classList.add("loading-icon");

    if (submitBtn.nextSibling) {
      submitBtn.parentNode.insertBefore(loadingIcon, submitBtn.nextSibling);
    } else {
      submitBtn.parentNode.appendChild(loadingIcon);
    }
  }

  submitBtn.disabled = true;
  loadingIcon.style.display = "block";
  overlay.classList.add("show"); // exibir o overlay durante o carregamento
}

// DESATIVA O LOADING
function hideLoadingIcon(buttonId, loadingIconId) {
  const submitBtn = document.getElementById(buttonId);
  const loadingIcon = document.getElementById(loadingIconId);
  const overlay = document.querySelector(".loading-overlay");

  if (loadingIcon) {
    loadingIcon.style.display = "none";
  }

  if (submitBtn) {
    submitBtn.disabled = false;
  }

  if (overlay) {
    overlay.classList.remove("show");
  }
}

// APAGA O CAMPO DE MENSAGEM
function clearResponseMessage(responseId) {
  const responseDiv = document.getElementById(responseId);

  if (responseDiv) {
    responseDiv.style.display = "none";
    responseDiv.textContent = "";
  }
}

// EXIBE MENSAGEM DE RESPOSTA DO SERVIDOR
function showResponseMessage(responseId, message) {
  const responseDiv = document.getElementById(responseId);
  responseDiv.textContent = message;
  responseDiv.style.display = "block";
}



// Event listener para o formulário de criação de conta
signUpForm.addEventListener("submit", function (event) {
  event.preventDefault();

  const nome = document.querySelector("#container .sign-up-container input[name='Nome']").value;
  const email = document.querySelector("#container .sign-up-container input[name='Email']").value;
  const senha = document.querySelector("#container .sign-up-container input[name='Senha']").value;

  // Verificações nos dados de entrada
  if (!nome || nome.trim() === "") {
    showResponseMessage("responseCreate", "Por favor, informe seu nome.");
    return;
  }

  if (!email || email.trim() === "") {
    showResponseMessage("responseCreate", "Por favor, informe seu e-mail.");
    return;
  }

  if (!senha || senha.length < 5) {
    showResponseMessage("responseCreate", "A senha deve conter pelo menos 5 caracteres.");
    return;
  }

  else {
    clearResponseMessage("responseCreate");
  }

  const user = {
    nome: nome,
    email: email,
    senha: senha,
    fotoPerfil: "",
    torneios: [],
    registroatividades: []
  };

  showLoadingIcon("btnCreate", "loadCreate");

  fetch(signUpForm.action, {
    method: signUpForm.method,
    headers: {
      "Content-Type": "application/json"
    },
    body: JSON.stringify(user)
  })
    .then(response => {
      if (response.ok) {
        // Resposta de sucesso (código de status 2xx)
        return response.json(); // Faz o parsing da resposta como JSON
      } 
      
      else if (response.status === 400) {
        // Resposta de BadRequest (400)
        return response.text().then(errorMessage => {
          throw new Error(errorMessage);
        });
      } 
      
      else if (response.status === 401) {
        // Resposta de Unauthorized (401)
        return response.text().then(errorMessage => {
          throw new Error(errorMessage);
        });
      } 
      
      else {
        // Outros códigos de status
        throw new Error("Ocorreu um erro na requisição. Status: " + response.status);
      }
    })
    
    .then(data => {
      // Bloco para processar a resposta da API após o login
      
      console.log(data);

      // Armazena os dados em localStorage
      localStorage.setItem('userData', JSON.stringify(data));

      // Redirecionar para outra página após o registro bem-sucedido
      window.location.href = '../UserPage/profileDash.html';

    })
    
    .catch(error => {
      // Bloco executado apenas em erros de requisição
      console.error(error);
      showResponseMessage("responseCreate", error.message);
    })
    
    .finally(() => {
      hideLoadingIcon("btnCreate", "loadCreate");
    });
});












// Event listener para o formulário de login
signInForm.addEventListener("submit", function (event) {
  event.preventDefault();

  const email = document.querySelector("#container .sign-in-container input[name='Email']").value;
  const senha = document.querySelector("#container .sign-in-container input[name='Senha']").value;


  if (!email || email === "") {
    showResponseMessage("responseLogin", "Por favor, informe seu email");
    return;
  }

  if (!senha || senha.length < 1) {
    showResponseMessage("responseLogin", "Informe a senha");
    return;
  }

  else {
    clearResponseMessage("responseLogin");
  }


  const user = {
    email: email,
    senha: senha
  };

  showLoadingIcon("btnLogin", "loadLogin");

  fetch(signInForm.action, {
    method: signInForm.method,
    headers: {
      "Content-Type": "application/json"
    },
    body: JSON.stringify(user)
  })
    .then(response => {
      if (response.ok) {
        // Resposta de sucesso (código de status 2xx)
        return response.json(); // Faz o parsing da resposta como JSON
      }

      else if (response.status === 400) {
        // Resposta de BadRequest (400)
        return response.text().then(errorMessage => {
          throw new Error(errorMessage);
        });
      }

      else if (response.status === 401) {
        // Resposta de Unauthorized (401)
        return response.text().then(errorMessage => {
          throw new Error(errorMessage);
        });
      }

      else {
        // Outros códigos de status
        throw new Error("Ocorreu um erro na requisição. Status: " + response.status);
      }
    })
    .then(data => {
      // Esse bloco é executado somente se o server retornar código 200
      console.log(data);

      // Armazena os dados em localStorage
      localStorage.setItem('userData', JSON.stringify(data));

      console.log(document.cookie);

      // Redirecionar para outra página após o login bem-sucedido
      window.location.href = '../UserPage/profileDash.html';
    })
    .catch(error => {
      // Bloco que lida com erros de requisição

      console.error(error);
      showResponseMessage("responseLogin", error.message);
    })

    .finally(() => {
      // Bloco executado independentemente dos outros

      hideLoadingIcon("btnLogin", "loadLogin");
    });
});