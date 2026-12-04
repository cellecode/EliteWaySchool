using EliteWaySchool.API.Data;
using EliteWaySchool.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EliteWaySchool.API.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _context;

        public UsuarioRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Usuario?> BuscarPorNome(string nomeUsuario) =>
            await _context.Usuarios.FirstOrDefaultAsync(u => u.NomeUsuario == nomeUsuario);

        public async Task Adicionar(Usuario usuario)
        {
            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();
        }
    }
}
