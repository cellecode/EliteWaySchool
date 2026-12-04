using EliteWaySchool.API.Data;
using EliteWaySchool.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EliteWaySchool.API.Repositories
{
    public class DisciplinaRepository : IDisciplinaRepository
    {
        private readonly AppDbContext _context;

        public DisciplinaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Disciplina>> ListarTodos() =>
            await _context.Disciplinas.OrderBy(d => d.Nome).ToListAsync();

        public async Task<Disciplina?> BuscarPorId(int id) =>
            await _context.Disciplinas.FindAsync(id);

        public async Task<bool> ExisteNome(string nome, int? ignorarId = null) =>
            await _context.Disciplinas.AnyAsync(d => d.Nome == nome && d.Id != ignorarId);

        // Disciplina com notas ou turmas não pode ser apagada
        public async Task<bool> EstaEmUso(int id) =>
            await _context.Notas.AnyAsync(n => n.DisciplinaId == id)
            || await _context.Turmas.AnyAsync(t => t.DisciplinaId == id);

        public async Task Adicionar(Disciplina disciplina)
        {
            await _context.Disciplinas.AddAsync(disciplina);
            await _context.SaveChangesAsync();
        }

        public async Task Atualizar(Disciplina disciplina)
        {
            _context.Disciplinas.Update(disciplina);
            await _context.SaveChangesAsync();
        }

        public async Task Remover(Disciplina disciplina)
        {
            _context.Disciplinas.Remove(disciplina);
            await _context.SaveChangesAsync();
        }
    }
}
