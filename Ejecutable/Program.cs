using Ejecutable.Components;
using Logica;
using Microsoft.EntityFrameworkCore;
using Repositorio;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// IMPORTANTE: Usar DbContextFactory para Blazor Server
builder.Services.AddDbContextFactory<SqlContext>(options => 
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registrar repositorios como Scoped
builder.Services.AddScoped<UsuarioMemoria>();
builder.Services.AddScoped<ProyectoMemoria>();
builder.Services.AddScoped<RecursoMemoria>();
builder.Services.AddScoped<NotificacionMemoria>();
builder.Services.AddScoped<AsignacionRecursoMemoria>();

// Registrar servicios como Scoped
builder.Services.AddScoped<UsuarioServicio>();
builder.Services.AddScoped<ProyectoServicio>();
builder.Services.AddScoped<RecursoServicio>();
builder.Services.AddScoped<NotificacionServicio>();
builder.Services.AddScoped<TareaServicio>();
builder.Services.AddScoped<GestionRecursoServicio>();
// SistemaServicio como Scoped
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