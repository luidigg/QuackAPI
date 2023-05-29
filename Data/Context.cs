using System;
using System.Linq;
using System.Collections.Generic;
using Quack.Models;
using Microsoft.EntityFrameworkCore;

namespace Quack.Controllers
{
    public class DataContext : DbContext
    {
        public DbSet<Chaves> chaves { get; set; }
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
                DBbuilder.UseMySQL("server=192.168.0.193;user=janela88;password=teste;database=quackdb;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}