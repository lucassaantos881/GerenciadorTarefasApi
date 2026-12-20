using GerenciadorTarefasApi.Context;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using GerenciadorTarefasApi.Services;
using GerenciadorTarefasApi.Repository;
using System.Text.Json.Serialization;
using Serilog;
using GerenciadorTarefasApi.Middleware;
using Microsoft.AspNetCore.Identity;
using GerenciadorTarefasCore.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.RateLimiting;
using GerenciadorTarefasApi.RateLimitOptions;
using System.Threading.RateLimiting;



Log.Logger = new LoggerConfiguration()
    .WriteTo.Console() //mostra no console
    .WriteTo.File("logs/log.txt", rollingInterval : RollingInterval.Day) //salva em arquivo de log a cada dia
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.



builder.Services.AddControllers().AddJsonOptions(options => 
    options.JsonSerializerOptions.
    ReferenceHandler = ReferenceHandler.IgnoreCycles);

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<ITarefaRepository, TarefaRepository>();
builder.Services.AddScoped<IProjetoRepository, ProjetoRepository>();

//Qualquer tipo que implemente IGerenciadorRepository<T> será resolvido para a implementação IGerenciadorRepository<T>
builder.Services.AddScoped(typeof(IGerenciadorRepository<>), typeof(GerenciadorRepository<>));

builder.Services.AddScoped<ITarefaService, TarefaService>();
builder.Services.AddScoped<IProjetoService, ProjetoService>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IRoleService, RoleService>();

string postgreConnection = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<GerenciadorContext>(options =>
        options.UseNpgsql(postgreConnection));

builder.Services.AddIdentity<Usuario, IdentityRole>().
   AddEntityFrameworkStores<GerenciadorContext>().
   AddDefaultTokenProviders();

var secretKey = builder.Configuration["JWT:SecretKey"]
   ?? throw new InvalidOperationException("Chave secreta inválida");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{

    options.SaveToken = true;
    options.RequireHttpsMetadata = false; //Deixar em true se em produção
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ClockSkew = TimeSpan.Zero,
        ValidAudience = builder.Configuration["JWT:ValidAudience"],
        ValidIssuer = builder.Configuration["JWT:ValidIssuer"],
        IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(secretKey))

    };

});

var myOptions = new MyRateLimitOptions();

builder.Configuration.GetSection(MyRateLimitOptions.MyRateLimit).Bind(myOptions);

builder.Services.AddRateLimiter(rateLimiterOptions =>
{
    rateLimiterOptions.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                                        RateLimitPartition.GetFixedWindowLimiter(
                                                            partitionKey: httpContext.User.Identity?.Name ??
                                                                          httpContext.Request.Headers.Host.ToString(),
                                            factory: partition => new FixedWindowRateLimiterOptions
                                            {
                                                PermitLimit = myOptions.PermitLimit,
                                                Window = TimeSpan.FromSeconds(myOptions.Window),
                                                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                                                QueueLimit = myOptions.QueueLimit
                                            }));

    rateLimiterOptions.AddFixedWindowLimiter(policyName: "login", options =>
    {
        options.PermitLimit = 3;//Número máximo de solicitações permitidas dentro da janela de tempo
        options.Window = TimeSpan.FromSeconds(30); //Duração da janela de tempo em segundos
        options.QueueLimit = 0; //Número máximo de solicitações que podem ser enfileiradas quando o limite é atingido
    });

    rateLimiterOptions.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});

builder.Services.AddAuthorization();

builder.Host.UseSerilog();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

}

//Configura o middleware de tratamento de exceções para capturar erros e retornar respostas apropriadas
app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseRateLimiter();

app.UseAuthorization();

app.MapControllers();

app.Run();
