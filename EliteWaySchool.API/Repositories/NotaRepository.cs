using EliteWaySchool.API.Data;
using EliteWaySchool.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EliteWaySchool.API.Repositories
{
    public class NotaRepository : INotaRepository
    {
        private readonly AppDbContext _context;

        public NotaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Nota>> ListarPorAluno(int alunoId)
        {
            return await _context.Notas
                .Include(n => n.Disciplina)
                .Where(n => n.AlunoId == alunoId)
                .OrderBy(n => n.Disciplina!.Nome).ThenBy(n => n.Bimestre)
                .ToListAsync();
        }

        public async Task<Nota?> BuscarPorId(int id) =>
            await _context.Notas.FindAsync(id);

        public async Task<bool> ExisteNotaNoBimestre(int alunoId, int disciplinaId, int bimestre, int? ignorarId = null) =>
            await _context.Notas.AnyAsync(n =>
                n.AlunoId == alunoId &&
                n.DisciplinaId == disciplinaId &&
                n.Bimestre == bimestre &&
                n.Id != ignorarId);

        public async Task Adicionar(Nota nota)
        {
            await _context.Notas.AddAsync(nota);
            await _context.SaveChangesAsync();
        }

        public async Task Atualizar(Nota nota)
        {
            _context.Notas.Update(nota);
            await _context.SaveChangesAsync();
        }

        public async Task Remover(Nota nota)
        {
            _context.Notas.Remove(nota);
            await _context.SaveChangesAsync();
        }
    }
}
