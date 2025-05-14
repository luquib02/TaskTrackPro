using Ejecutable.Components;
using Logica;
using Repositorio;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Registrar repositorios como Singleton
builder.Services.AddSingleton<UsuarioMemoria>();
builder.Services.AddSingleton<ProyectoMemoria>();
builder.Services.AddSingleton<RecursoMemoria>();
builder.Services.AddSingleton<NotificacionMemoria>();

// Registrar el servicio principal como Scoped
builder.Services.AddScoped<SistemaServicio>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();