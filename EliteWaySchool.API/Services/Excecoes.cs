namespace EliteWaySchool.API.Services
{
    // Exceções próprias para o Controller saber qual status HTTP devolver
    public class NaoEncontradoException : Exception        // -> 404 Not Found
    {
        public NaoEncontradoException(string mensagem) : base(mensagem) { }
    }

    public class RegraNegocioException : Exception         // -> 400 Bad Request
    {
        public RegraNegocioException(string mensagem) : base(mensagem) { }
    }
}
