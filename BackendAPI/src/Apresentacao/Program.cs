using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Dominio.Interfaces;
using Infra.Services;
using Infra.Repositories;
using Infra.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using MediatR;
using Aplicacao.Settings;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.NumberHandling =
            System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:4200", "https://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Configure MySQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Missing connection string 'DefaultConnection'.");
}
builder.Services.AddDbContext<Infra.Data.AppDbContext>(options =>
    options.UseMySql(
        connectionString,
        new MySqlServerVersion(new Version(8, 0, 31)),
        mySqlOptions => mySqlOptions
            .EnableRetryOnFailure()
            .UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery))
    .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning)));

// Add MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Aplicacao.Commands.Veiculos.CreateVeiculoCommand).Assembly));

// Pix settings
builder.Services.Configure<PixSettings>(builder.Configuration.GetSection("PixSettings"));

// AutoGestor Oficinas repositories
builder.Services.AddScoped<Dominio.Interfaces.IClienteRepository, Infra.Repositories.ClienteRepository>();
builder.Services.AddScoped<Dominio.Interfaces.IVeiculoRepository, Infra.Repositories.VeiculoRepository>();
builder.Services.AddScoped<Dominio.Interfaces.IServicoRepository, Infra.Repositories.ServicoRepository>();
builder.Services.AddScoped<Dominio.Interfaces.IUsuarioRepository, Infra.Repositories.UsuarioRepository>();
builder.Services.AddScoped<Dominio.Interfaces.IMovimentacaoFinanceiraRepository, Infra.Repositories.MovimentacaoFinanceiraRepository>();
builder.Services.AddScoped<Dominio.Interfaces.IManutencaoPeriodicaRepository, Infra.Repositories.ManutencaoPeriodicaRepository>();
builder.Services.AddScoped<Dominio.Interfaces.IItemServicoRepository, Infra.Repositories.ItemServicoRepository>();
builder.Services.AddScoped<Dominio.Interfaces.IItemPecaRepository, Infra.Repositories.ItemPecaRepository>();
builder.Services.AddScoped<Dominio.Interfaces.IAgendamentoRepository, Infra.Repositories.AgendamentoRepository>();
builder.Services.AddScoped<Dominio.Interfaces.IEmpresaConfiguracaoRepository, Infra.Repositories.EmpresaConfiguracaoRepository>();
builder.Services.AddScoped<Dominio.Interfaces.IOrcamentoRepository, Infra.Repositories.OrcamentoRepository>();
builder.Services.AddScoped<Dominio.Interfaces.IPecaBaseRepository, Infra.Repositories.PecaBaseRepository>();
builder.Services.AddScoped<Dominio.Interfaces.ITipoServicoRepository, Infra.Repositories.TipoServicoRepository>();
// Register auth services
builder.Services.AddScoped<Dominio.Services.IAuthService, Infra.Services.AuthService>();
// Register LGPD services
builder.Services.AddScoped<Dominio.Interfaces.IAceiteTermoRepository, Infra.Repositories.AceiteTermoRepository>();
builder.Services.AddScoped<Dominio.Interfaces.ISolicitacaoLgpdRepository, Infra.Repositories.SolicitacaoLgpdRepository>();
builder.Services.AddScoped<Dominio.Interfaces.IRecuperacaoSenhaRepository, Infra.Repositories.RecuperacaoSenhaRepository>();

// Configure JWT
var jwtSettings = builder.Configuration.GetSection("Jwt");
var secretKey = jwtSettings["SecretKey"] ?? "AutoGestorLocalDevelopmentSecretKey_ChangeMe_2026!";
var issuer = jwtSettings["Issuer"] ?? "AutoGestorAPI";
var audience = jwtSettings["Audience"] ?? "AutoGestorApp";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = issuer,
        ValidAudience = audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();

// Auto-apply pending migrations on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<Infra.Data.AppDbContext>();
    db.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors("AllowAngularApp");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
