using EliteWaySchool.API.Data;
using EliteWaySchool.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EliteWaySchool.API.Repositories
{
    public class ProfessorRepository : IProfessorRepository
    {
        private readonly AppDbContext _context;

        public ProfessorRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Professor>> ListarTodos() =>
            await _context.Professores.OrderBy(p => p.Nome).ToListAsync();

        public async Task<Professor?> BuscarPorId(int id) =>
            await _context.Professores.FindAsync(id);

        public async Task<Professor?> BuscarComTurmas(int id)
        {
            return await _context.Professores
                .Include(p => p.Turmas)
                    .ThenInclude(t => t.Disciplina)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task Adicionar(Professor professor)
        {
            await _context.Professores.AddAsync(professor);
            await _context.SaveChangesAsync();
        }

        public async Task Atualizar(Professor professor)
        {
            _context.Professores.Update(professor);
            await _context.SaveChangesAsync();
        }

        public async Task Remover(Professor professor)
        {
            _context.Professores.Remove(professor);
            await _context.SaveChangesAsync();
        }
    }
}
