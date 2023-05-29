namespace Quack.Models
{
    public class Chaves
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int TorneioId { get; set; }
        public Torneio Torneio { get; set; }
    }

    public class Equipe
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int ChaveId { get; set; }
        public Chaves Chave { get; set; }
        public int Pontos { get; set; }
        public int Posicao { get; set; }
    }

    public class Jogo
    {
        public int Id { get; set; }
        public int EquipeCasaId { get; set; }
        public Equipe EquipeCasa { get; set; }
        public int EquipeVisitanteId { get; set; }
        public Equipe EquipeVisitante { get; set; }
        public int PlacarCasa { get; set; }
        public int PlacarVisitante { get; set; }
        public int ChaveId { get; set; }
        public Chaves Chave { get; set; }
    }

    public class ProgressoTorneio
    {
        public int Id { get; set; }
        public int TorneioId { get; set; }
        public Torneio Torneio { get; set; }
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
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }
    }

    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Senha { get; set; }
        public byte[] FotoPerfil { get; set; }
    }

    public class RegistroAtividade
    {
        public int Id { get; set; }
        public DateTime DataHora { get; set; }
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }
        public string TipoEvento { get; set; }
        public string Descricao { get; set; }
        public string IPCliente { get; set; }
    }

}