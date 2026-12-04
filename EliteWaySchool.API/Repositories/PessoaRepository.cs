using EliteWaySchool.API.Data;
using Microsoft.EntityFrameworkCore;

namespace EliteWaySchool.API.Repositories
{
    public class PessoaRepository : IPessoaRepository
    {
        private readonly AppDbContext _context;

        public PessoaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExisteEmail(string email, int? ignorarId = null) =>
            await _context.Pessoas.AnyAsync(p => p.Email == email && p.Id != ignorarId);

        public async Task<bool> ExisteCpf(string cpf, int? ignorarId = null) =>
            await _context.Pessoas.AnyAsync(p => p.Cpf == cpf && p.Id != ignorarId);
    }
}
