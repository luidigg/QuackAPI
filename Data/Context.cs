using System.Collections.Generic;
using Quack.Models;
using Microsoft.EntityFrameworkCore;

namespace Quack.Controllers
{
    public class DataContext : DbContext
    {
        public DbSet<Chave> chaves { get; set; }
        public DbSet<Equipe> equipes { get; set; }
        public DbSet<Jogo> jogos { get; set; }
        public DbSet<ProgressoTorneio> progresso_torneio { get; set; }
        public DbSet<Torneio> torneios { get; set; }
        public DbSet<Usuario> usuarios { get; set; }
        public DbSet<RegistroAtividade> registroatividade { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder DBbuilder)
        {
            if (!DBbuilder.IsConfigured)
            {
                DBbuilder.UseMySQL("server=192.168.0.198;user=janela88;password=teste;database=quackdb;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            // Configuração do relacionamento entre Equipe e Jogo
            modelBuilder.Entity<Equipe>()
                .HasMany(e => e.JogosCasa)
                .WithOne(j => j.EquipeCasa)
                .HasForeignKey(j => j.EquipeCasaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuração do relacionamento entre RegistroAtividade e Usuario
            modelBuilder.Entity<RegistroAtividade>()
                .HasOne(ra => ra.Usuario)
                .WithMany(u => u.RegistroAtividades)
                .HasForeignKey(ra => ra.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuração do relacionamento entre Usuario e RegistroAtividade
            modelBuilder.Entity<Usuario>()
                .HasMany(u => u.RegistroAtividades)
                .WithOne(ra => ra.Usuario)
                .HasForeignKey(ra => ra.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);


            base.OnModelCreating(modelBuilder);
        }
    }
}