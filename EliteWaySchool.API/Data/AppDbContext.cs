using EliteWaySchool.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EliteWaySchool.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Pessoa> Pessoas { get; set; }
        public DbSet<Aluno> Alunos { get; set; }
        public DbSet<Professor> Professores { get; set; }
        public DbSet<Disciplina> Disciplinas { get; set; }
        public DbSet<Turma> Turmas { get; set; }
        public DbSet<Nota> Notas { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---------- PESSOAS (Alunos + Professores na mesma tabela) ----------
            modelBuilder.Entity<Pessoa>().ToTable("pessoas");
            modelBuilder.Entity<Pessoa>()
                .HasDiscriminator<string>("TipoPessoa")
                .HasValue<Aluno>("Aluno")
                .HasValue<Professor>("Professor");

            modelBuilder.Entity<Pessoa>().HasIndex(p => p.Email).IsUnique();
            modelBuilder.Entity<Pessoa>().HasIndex(p => p.Cpf).IsUnique();

            // ---------- DISCIPLINAS ----------
            modelBuilder.Entity<Disciplina>().ToTable("disciplinas");
            modelBuilder.Entity<Disciplina>().HasIndex(d => d.Nome).IsUnique();

            // ---------- TURMAS: Professor 1:N Turmas ----------
            modelBuilder.Entity<Turma>().ToTable("turmas");
            modelBuilder.Entity<Turma>()
                .HasOne(t => t.Professor)
                .WithMany(p => p.Turmas)
                .HasForeignKey(t => t.ProfessorId)
                .OnDelete(DeleteBehavior.Restrict)          // não apaga professor que tem turma
                .HasConstraintName("fk_turmas_professores");

            modelBuilder.Entity<Turma>()
                .HasOne(t => t.Disciplina)
                .WithMany()
                .HasForeignKey(t => t.DisciplinaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_turmas_disciplinas");

            // ---------- NOTAS: Aluno 1:N Notas ----------
            modelBuilder.Entity<Nota>().ToTable("notas");
            modelBuilder.Entity<Nota>()
                .Property(n => n.Valor)
                .HasPrecision(4, 2);                       

            modelBuilder.Entity<Nota>()
                .HasOne(n => n.Aluno)
                .WithMany(a => a.Notas)
                .HasForeignKey(n => n.AlunoId)
                .OnDelete(DeleteBehavior.Cascade)          
                .HasConstraintName("fk_notas_alunos");

            modelBuilder.Entity<Nota>()
                .HasOne(n => n.Disciplina)
                .WithMany()
                .HasForeignKey(n => n.DisciplinaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_notas_disciplinas");

            // Regra de integridade: só 1 nota por aluno + disciplina + bimestre
            modelBuilder.Entity<Nota>()
                .HasIndex(n => new { n.AlunoId, n.DisciplinaId, n.Bimestre })
                .IsUnique();

            // ---------- USUÁRIOS ----------
            modelBuilder.Entity<Usuario>().ToTable("usuarios");
            modelBuilder.Entity<Usuario>().HasIndex(u => u.NomeUsuario).IsUnique();
        }
    }
}
