/////// Verificação de dispositivo do usuário ////////////////

// Verificar se é um dispositivo móvel
function isMobileDevice() {
  return /Android|webOS|iPhone|iPad|iPod|BlackBerry|IEMobile|Opera Mini/i.test(navigator.userAgent);
}

// Verificar o tamanho da tela
function checkScreenSize() {
  var screenWidth = window.innerWidth;

  if (isMobileDevice() || screenWidth <= 1050) {
    // Dispositivo móvel com tela menor que 550 pixels
    window.location.href = "mobileAdvisor.html";
  }
}

// Executar a verificação quando a página carregar ou redimensionar a tela
window.addEventListener('load', checkScreenSize);
window.addEventListener('resize', checkScreenSize);

window.addEventListener('load', generateBrackets);


////////////////////////////////////////////////////////

function generateBrackets() {
  var knownBrackets = [2, 4, 8, 16, 32, 64]; // brackets with "perfect" proportions (full fields, no byes)

  var savedTeams = localStorage.getItem('equipes'); // Retrieve the teams from local storage
  var exampleTeams = JSON.parse(savedTeams); // Parse the JSON and get the teams

  var bracketCount = 0;

  function getBracket() {
    var base = exampleTeams.length;

    // Verificar se o número de equipes é ímpar e adicionar uma equipe bye
    if (base % 2 !== 0) {
      exampleTeams.push('%EQUIPE%');
      base++;
    }

    var brackets = [];

    for (i = 1; i <= (base - 1); i++) {
      brackets.push({
        lastGames: null,
        nextGame: null,
        teamnames: [exampleTeams[i - 1], exampleTeams[i]],
        bracketNo: i,
        roundNo: 1,
        bye: false
      });
      i++;
    }

    renderBrackets(brackets);
  }

  function renderBrackets(struct) {
    var groupCount = _.uniq(_.map(struct, function (s) { return s.roundNo; })).length;

    var group = $('<div class="group' + (groupCount + 1) + '" id="b' + bracketCount + '"></div>'),
      grouped = _.groupBy(struct, function (s) { return s.roundNo; });

    for (var round = 1; round <= groupCount; round++) {
      var roundDiv = $('<div class="r' + round + '"></div>');

      var roundBrackets = grouped[round];
      roundBrackets.forEach(function (bracket) {
        if (bracket.bye) {
          roundDiv.append('<div></div>');
        } else {
          roundDiv.append('<div><div class="bracketbox"><span class="info1">' + bracket.bracketNo + '</span><span class="info2">' + bracket.bracketNo + '</span><span class="teama">' + bracket.teamnames[0] + '</span><span class="teamb">' + bracket.teamnames[1] + '</span></div></div>');
        }
      });

      group.append(roundDiv);
    }

    $('#brackets').append(group);

    bracketCount++;
    $('html,body').animate({
      scrollTop: $("#b" + (bracketCount - 1)).offset().top
    });
  }



  getBracket();

  $('#clear').on('click', function () {
    $('#brackets').html("");
  });
};






function printBrackets() {
  var savedTeams = localStorage.getItem('equipes'); // Retrieve the teams from local storage
  var exampleTeams = JSON.parse(savedTeams); // Parse the JSON and get the teams

  var printableContent = '';
  var teamCount = exampleTeams.length;

  // Generate the printable content
  for (var i = 0; i < teamCount; i += 2) {
    var team1 = exampleTeams[i] || '';
    var team2 = exampleTeams[i + 1] || '';

    printableContent += '<div class="print-team">' + team1 + '</div>';
    printableContent += '<div class="print-team">' + team2 + '</div>';
    printableContent += '<div class="print-connector"></div>';
  }

  // Create a new window for printing
  var printWindow = window.open('', '_blank');
  printWindow.document.open();
  printWindow.document.write('<html><head><title>Print Brackets</title><style>');
  printWindow.document.write('@page { size: landscape; }'); // Set page orientation to landscape
  printWindow.document.write('.print-title { text-align: center; font-size: 20px; margin-bottom: 20px; }');
  printWindow.document.write('.print-info { text-align: center; font-size: 14px; margin-bottom: 10px; }');
  printWindow.document.write('.print-team { margin-bottom: 3px; font-size: 17px; }');
  printWindow.document.write('.print-connector { height: 25px; width: 0px; background-color: black; margin: 0 auto; position: relative; }');
  printWindow.document.write('.print-connector:before { content: ""; display: block; height: 50%; width: 100%; position: absolute; top: 0; left: 0; background-color: black; }');
  printWindow.document.write('</style></head><body>');
  printWindow.document.write('<h2 class="print-title">TheQuackSquad🦆 - Chaves geradas em:  ' + new Date().toLocaleString() + '</h2>');
  printWindow.document.write(printableContent);
  printWindow.document.write('</body></html>');
  printWindow.document.close();

  // Trigger the print dialog
  printWindow.print();
}
