using Ejecutable.Components;
using Logica;
using Microsoft.EntityFrameworkCore;
using Repositorio;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

#region Repositorios como singleton (comentado)
// builder.Services.AddSingleton<UsuarioMemoria>();
// builder.Services.AddSingleton<ProyectoMemoria>();
// builder.Services.AddSingleton<RecursoMemoria>();
// builder.Services.AddSingleton<NotificacionMemoria>();
#endregion

#region Repositorios como scoped
builder.Services.AddScoped<UsuarioMemoria>();
builder.Services.AddScoped<ProyectoMemoria>();
builder.Services.AddScoped<RecursoMemoria>();
builder.Services.AddScoped<NotificacionMemoria>();
#endregion
// Base de datos
builder.Services.AddDbContext<SqlContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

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