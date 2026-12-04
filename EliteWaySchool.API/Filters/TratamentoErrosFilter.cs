using EliteWaySchool.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace EliteWaySchool.API.Filters
{
    // Filtro global: transforma as exceções dos Services em respostas HTTP padronizadas.
    // Assim os Controllers ficam limpos, sem try/catch repetido.
    public class TratamentoErrosFilter : IExceptionFilter
    {
        private readonly ILogger<TratamentoErrosFilter> _logger;

        public TratamentoErrosFilter(ILogger<TratamentoErrosFilter> logger)
        {
            _logger = logger;
        }

        public void OnException(ExceptionContext context)
        {
            var ex = context.Exception;

            context.Result = ex switch
            {
                NaoEncontradoException => new NotFoundObjectResult(new { mensagem = ex.Message }),
                RegraNegocioException => new BadRequestObjectResult(new { mensagem = ex.Message }),
                UnauthorizedAccessException => new UnauthorizedObjectResult(new { mensagem = ex.Message }),
                _ => new ObjectResult(new { mensagem = "Erro interno no servidor." }) { StatusCode = 500 }
            };

            if (context.Result is ObjectResult { StatusCode: 500 })
                _logger.LogError(ex, "Erro não tratado");   // aparece nos logs da nuvem (monitoramento)

            context.ExceptionHandled = true;
        }
    }
}
