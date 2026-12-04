namespace EliteWaySchool.API.Repositories
{
    // Consultas que valem para qualquer pessoa (aluno ou professor)
    public interface IPessoaRepository
    {
        Task<bool> ExisteEmail(string email, int? ignorarId = null);
        Task<bool> ExisteCpf(string cpf, int? ignorarId = null);
    }
}
