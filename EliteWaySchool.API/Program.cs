using System.Text;
using System.Text.Json.Serialization;
using EliteWaySchool.API.Data;
using EliteWaySchool.API.Filters;
using EliteWaySchool.API.Repositories;
using EliteWaySchool.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------
// 1) PORTA (nuvem): plataformas como o Render informam a porta pela variável PORT
// ---------------------------------------------------------------
var porta = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(porta))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{porta}");
}

// ---------------------------------------------------------------
// 2) CONTROLLERS + filtro global de erros + JSON 
// ---------------------------------------------------------------
builder.Services.AddControllers(options =>
    {
        options.Filters.Add<TratamentoErrosFilter>();
    })
    .AddJsonOptions(options =>
    {
        
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });


var connectionString = builder.Configuration.GetConnectionString("ConexaoBanco");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Connection string não configurada. Defina ConnectionStrings:ConexaoBanco " +
        "(appsettings.Development.json) ou a variável ConnectionStrings__ConexaoBanco (produção).");
}

builder.Services.AddDbContext<AppDbContext>(options =>
    // Versão fixa: não precisa conectar no banco só para descobrir a versão
    options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 36))));

// ---------------------------------------------------------------
// 4) INJEÇÃO DE DEPENDÊNCIA (Repositories e Services)
// ---------------------------------------------------------------
builder.Services.AddScoped<IPessoaRepository, PessoaRepository>();
builder.Services.AddScoped<IAlunoRepository, AlunoRepository>();
builder.Services.AddScoped<IProfessorRepository, ProfessorRepository>();
builder.Services.AddScoped<IDisciplinaRepository, DisciplinaRepository>();
builder.Services.AddScoped<ITurmaRepository, TurmaRepository>();
builder.Services.AddScoped<INotaRepository, NotaRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();

builder.Services.AddScoped<IAlunoService, AlunoService>();
builder.Services.AddScoped<IProfessorService, ProfessorService>();
builder.Services.AddScoped<IDisciplinaService, DisciplinaService>();
builder.Services.AddScoped<ITurmaService, TurmaService>();
builder.Services.AddScoped<INotaService, NotaService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// ---------------------------------------------------------------
// 5) JWT (autenticação)
//    Produção: a chave vem da variável de ambiente Jwt__Key
// ---------------------------------------------------------------
var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey) || jwtKey.Length < 32)
{
    throw new InvalidOperationException("Configure Jwt:Key com pelo menos 32 caracteres.");
}
var key = Encoding.ASCII.GetBytes(jwtKey);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateLifetime = true
        };
    });

builder.Services.AddAuthorization();

// ---------------------------------------------------------------
// 6) DOCUMENTAÇÃO: OpenAPI nativo (/openapi/v1.json) + Swagger UI com "cadeado"
// ---------------------------------------------------------------
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Elite Way School - API de Gestão Acadêmica",
        Version = "v1",
        Description = "Cadastro de alunos, professores, disciplinas, turmas e lançamento de notas."
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Faça login em /api/Auth/login e cole aqui somente o token."
    });

    c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

// ===============================================================
var app = builder.Build();
// ===============================================================

// Aplica as migrations automaticamente ao subir (cria/atualiza as tabelas no banco da nuvem)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// Swagger liberado também em produção, para o professor testar a API online
app.MapOpenApi();
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Elite Way School API v1");
    c.DocumentTitle = "Elite Way School - API";
});

if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();   // na nuvem o HTTPS é feito pela própria plataforma
}

app.UseDefaultFiles();   // abre wwwroot/index.html na raiz do site
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Endpoint simples de monitoramento (health check)
app.MapGet("/health", () => Results.Ok(new
{
    status = "online",
    sistema = "Elite Way School - Gestão Acadêmica",
    ambiente = app.Environment.EnvironmentName,
    horarioUtc = DateTime.UtcNow
}));

app.Run();
