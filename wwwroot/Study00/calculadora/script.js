var resultado = document.getElementById('resultado');

function adicionarValor(valor) {
  resultado.value += valor;
}

function limpar() {
  resultado.value = '';
}

function calcular() {
  try {
    resultado.value = parseFloat(eval(resultado.value).toFixed(2));
  } catch (e) {
    resultado.value = "Erro";
  }
}