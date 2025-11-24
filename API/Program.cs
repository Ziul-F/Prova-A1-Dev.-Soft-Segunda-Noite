using API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDataContext>();

builder.Services.AddCors(options => options.AddPolicy("AcessoTotal", configs => configs
    .AllowAnyOrigin()
    .AllowAnyHeader()
    .AllowAnyMethod())
);

var app = builder.Build();

app.UseCors("AcessoTotal");

app.MapGet("/", () => "Luiz Fernando dos Santos RGM: 39003876");

//ENDPOINTS DE TAREFA
//GET: http://localhost:5273/api/chamado/listar
app.MapGet("/api/chamado/listar", ([FromServices] AppDataContext ctx) =>
{
    if (ctx.Chamados.Any())
    {
        return Results.Ok(ctx.Chamados.ToList());
    }
    return Results.NotFound("Nenhum chamado encontrada");
});

//POST: http://localhost:5273/api/chamado/cadastrar
app.MapPost("/api/chamado/cadastrar", ([FromServices] AppDataContext ctx, [FromBody] Chamado chamado) =>
{
    ctx.Chamados.Add(chamado);
    ctx.SaveChanges();
    return Results.Created("", chamado);
});

//PUT: http://localhost:5273/chamado/alterar/{id}
app.MapPatch("/api/chamado/alterar/{id}", ([FromRoute] int id, [FromServices] AppDataContext ctx) =>
{
    var chamado = ctx.Chamados.Find(id);
    if (chamado is null) return Results.NotFound();

    if (chamado.Status == "Aberto")
    {
        chamado.Status = "Em atendimento";
    }
    else if (chamado.Status == "Em atendimento")
    {
        chamado.Status = "Resolvido";
    }

    ctx.Chamados.Update(chamado);
    ctx.SaveChanges();
    return Results.Ok(chamado);
});

//GET: http://localhost:5273/chamado/naoconcluidas
app.MapGet("/api/chamado/naoresolvido", ([FromServices] AppDataContext ctx) =>
{
    var pendentes = ctx.Chamados
        .Where(x => x.Status == "Aberto" || x.Status == "Em atendimento")
        .ToList();

    return Results.Ok(pendentes);
});

//GET: http://localhost:5273/chamado/concluidas
app.MapGet("/api/chamado/resolvidos", ([FromServices] AppDataContext ctx) =>
{
    var resolvidos = ctx.Chamados
        .Where(x => x.Status == "Resolvido")
        .ToList();

    return Results.Ok(resolvidos);
});

app.Run();
