const suButton = document.querySelector(".sf label[for='t']");
const siButton = document.querySelector(".lf label[for='t']");
const cont = document.querySelector(".container");

// Funções para manipulação de loading e mensagens de resposta
function showLoadIcon(btnId, loadIconId) {
  const submitBtn = document.getElementById(btnId);
  const loadingIcon = document.getElementById(loadIconId);
  const overlay = document.querySelector(".loading-overlay");

  if (!loadingIcon) {
    const loadingIcon = document.createElement("div");
    loadingIcon.id = loadIconId;
    loadingIcon.classList.add("loading-icon");

    if (submitBtn.nextSibling) {
      submitBtn.parentNode.insertBefore(loadingIcon, submitBtn.nextSibling);
    } else {
      submitBtn.parentNode.appendChild(loadingIcon);
    }
  }

  submitBtn.disabled = true;
  loadingIcon.style.display = "block";
  overlay.classList.add("show");
}

function hideLoadIcon(btnId, loadIconId) {
  const submitBtn = document.getElementById(btnId);
  const loadingIcon = document.getElementById(loadIconId);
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

function clearResMessage(resId) {
  const responseDiv = document.getElementById(resId);

  if (responseDiv) {
    responseDiv.style.display = "none";
    responseDiv.textContent = "";
  }
}

function showResMessage(resId, message) {
  const responseDiv = document.getElementById(resId);
  responseDiv.textContent = message;
  responseDiv.style.display = "block";
}

// Event listener para o formulário de criação de conta
const suForm = document.getElementById("regForm");
const btnReg = document.getElementById("btnReg");

suForm.addEventListener("submit", function (event) {
  event.preventDefault();

  const nome = document.getElementById("regName").value;
  const email = document.getElementById("regEmail").value;
  const senha = document.getElementById("regPassword").value;

  if (!nome || nome.trim() === "") {
    showResMessage("resCreate", "Por favor, informe seu nome.");
    return;
  }

  if (!email || email.trim() === "") {
    showResMessage("resCreate", "Por favor, informe seu e-mail.");
    return;
  }

  if (!senha || senha.length < 5) {
    showResMessage("resCreate", "A senha deve conter pelo menos 5 caracteres.");
    return;
  } else {
    clearResMessage("resCreate");
  }

  const user = {
    nome: nome,
    email: email,
    senha: senha,
    fotoPerfil: "",
    torneios: [],
    registroatividades: []
  };

  showLoadIcon("btnReg", "loadCreate");

  fetch('/api/account/register', {
    method: 'POST',
    headers: {
      "Content-Type": "application/json"
    },
    body: JSON.stringify(user)
  })
    .then(response => {
      if (response.ok) {
        return response.json();
      } else if (response.status === 400) {
        return response.text().then(errorMessage => {
          throw new Error(errorMessage);
        });
      } else if (response.status === 401) {
        return response.text().then(errorMessage => {
          throw new Error(errorMessage);
        });
      } else {
        throw new Error("Ocorreu um erro na requisição. Status: " + response.status);
      }
    })
    .then(data => {
      console.log(data);
      localStorage.setItem('userData', JSON.stringify(data));
      window.location.href = "../../UserPage/profileDash.html";
    })
    .catch(error => {
      console.error(error);
      showResMessage("resCreate", error.message);
    })
    .finally(() => {
      hideLoadIcon("btnReg", "loadCreate");
    });
});


// Event listener para o formulário de login
const siForm = document.getElementById("logForm");
const btnLog = document.getElementById("btnLog");

siForm.addEventListener("submit", function (event) {
  event.preventDefault();

  const email = document.getElementById("logEmail").value;
  const senha = document.getElementById("logPassword").value;

  if (!email || email === "") {
    showResMessage("resLogin", "Por favor, informe seu email");
    return;
  }

  if (!senha || senha.length < 1) {
    showResMessage("resLogin", "Informe a senha");
    return;
  } else {
    clearResMessage("resLogin");
  }

  const user = {
    email: email,
    senha: senha
  };

  showLoadIcon("btnLog", "loadLogin");

  fetch('/api/account/login', {
    method: 'POST',
    headers: {
      "Content-Type": "application/json"
    },
    body: JSON.stringify(user)
  })
    .then(response => {
      if (response.ok) {
        return response.json();
      } else if (response.status === 400) {
        return response.text().then(errorMessage => {
          throw new Error(errorMessage);
        });
      } else if (response.status === 401) {
        return response.text().then(errorMessage => {
          throw new Error(errorMessage);
        });
      } else {
        throw new Error("Ocorreu um erro na requisição. Status: " + response.status);
      }
    })
    .then(data => {
      console.log(data);
      localStorage.setItem('userData', JSON.stringify(data));
      window.location.href = "../../UserPage/profileDash.html";
    })
    .catch(error => {
      console.error(error);
      showResMessage("resLogin", error.message);
    })
    .finally(() => {
      hideLoadIcon("btnLog", "loadLogin");
    });
});