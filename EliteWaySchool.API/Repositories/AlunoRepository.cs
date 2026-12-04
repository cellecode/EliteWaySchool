using EliteWaySchool.API.Data;
using EliteWaySchool.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EliteWaySchool.API.Repositories
{
    public class AlunoRepository : IAlunoRepository
    {
        private readonly AppDbContext _context;

        public AlunoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Aluno>> ListarTodosComNotas()
        {
            // Include = JOIN com a tabela de notas
            return await _context.Alunos
                .Include(a => a.Notas)
                .OrderBy(a => a.Nome)
                .ToListAsync();
        }

        public async Task<Aluno?> BuscarPorId(int id) =>
            await _context.Alunos.FindAsync(id);

        public async Task<Aluno?> BuscarComNotas(int id)
        {
            return await _context.Alunos
                .Include(a => a.Notas)
                    .ThenInclude(n => n.Disciplina)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<bool> ExisteMatricula(string matricula, int? ignorarId = null) =>
            await _context.Alunos.AnyAsync(a => a.Matricula == matricula && a.Id != ignorarId);

        public async Task Adicionar(Aluno aluno)
        {
            await _context.Alunos.AddAsync(aluno);
            await _context.SaveChangesAsync();
        }

        public async Task Atualizar(Aluno aluno)
        {
            _context.Alunos.Update(aluno);
            await _context.SaveChangesAsync();
        }

        public async Task Remover(Aluno aluno)
        {
            _context.Alunos.Remove(aluno);
            await _context.SaveChangesAsync();
        }
    }
}
