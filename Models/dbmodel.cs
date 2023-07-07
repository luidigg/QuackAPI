namespace Quack.Models
{
    public class Chave
    {
        public int Id { get; set; }
        public string Nome { get; set; }

        // Contém chave estrangeira da tabela torneio
        public int TorneioId { get; set; }
        public Torneio Torneio { get; set; }

        // Relações de um pra muitos no DB
        public ICollection<Equipe> Equipes { get; set; }
        public ICollection<Jogo> Jogos { get; set; }

    }

    public class Equipe
    {
        public int Id { get; set; }
        public string Nome { get; set; }

        // Contém chave estrangeira da tabela chaves
        public int ChaveId { get; set; }
        public Chave Chave { get; set; }

        // Relações de um pra muitos no DB
        public ICollection<ProgressoTorneio> ProgressoTorneios { get; set; }
        public ICollection<Jogo> JogosCasa { get; set; }
        public ICollection<Jogo> JogosVisitante { get; set; }
    }

    public class Jogo
    {
        public int Id { get; set; }

        // Contém as chaves estrangeiras da tabela equipe
        public int EquipeCasaId { get; set; }
        public Equipe EquipeCasa { get; set; }
        public int EquipeVisitanteId { get; set; }
        public Equipe EquipeVisitante { get; set; }


        public int PlacarCasa { get; set; }
        public int PlacarVisitante { get; set; }

        // Contém chave estrangeira da tabela equipe
        public int ChaveId { get; set; }
        public Chave Chave { get; set; }
    }

    public class ProgressoTorneio
    {
        public int Id { get; set; }

        // Contém chave estrangeira da tabela torneio
        public int TorneioId { get; set; }
        public Torneio Torneio { get; set; }

        // Contém chave estrangeira da tabela equipe
        public int EquipeId { get; set; }
        public Equipe Equipe { get; set; }

        public string Fase { get; set; }
        public int Pontos { get; set; }
        public int Posicao { get; set; }
    }

    public class Torneio
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime? DataFim { get; set; }

        // Contém chave estrangeira da tabela usuario
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }

        // Relações de um pra muitos no DB
        public ICollection<Chave> Chaves { get; set; }
        public ICollection<ProgressoTorneio> ProgressoTorneios { get; set; }

    }

    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Senha { get; set; }
        public string FotoPerfil { get; set; }

        // Relações de um pra muitos no DB
        public ICollection<Torneio> Torneios { get; set; }
        public ICollection<RegistroAtividade> RegistroAtividades { get; set; }
    }

    public class RegistroAtividade
    {
        public int Id { get; set; }
        public DateTime DataHora { get; set; }

        // Contém chave estrangeira da tabela usuario
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }
        
        public string TipoEvento { get; set; }
        public string Descricao { get; set; }
        public string IPCliente { get; set; }
    }

}