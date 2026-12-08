using Microsoft.EntityFrameworkCore;
using SigAguia.Infrastructure.Persistence;
using SigAguia.Application.Unidades.CriarUnidade;
using SigAguia.Application.Unidades.Repositories;
using SigAguia.Infrastructure.Repositories;
using SigAguia.Application.Unidades.ListarUnidades;
using SigAguia.Application.Unidades.BuscarUnidadePorId;
using SigAguia.Application.Unidades.AtualizarUnidade;
using SigAguia.Application.Unidades.AlterarStatusUnidade;
using SigAguia.Application.Pessoas.CriarPessoa;
using SigAguia.Application.Pessoas.Repositories;
using SigAguia.Application.Pessoas.BuscarPessoaPorId;
using SigAguia.Application.Pessoas.ListarPessoas;
using SigAguia.Application.Pessoas.AtualizarPessoa;
using SigAguia.Application.Membros.CriarMembro;
using SigAguia.Application.Membros.Repositories;
using SigAguia.Application.Membros.BuscarMembroPorId;
using SigAguia.Application.Membros.ListarMembros;
using SigAguia.Application.Membros.AtualizarMembro;
using SigAguia.Application.Membros.CriarVinculoMembroUnidade;
using SigAguia.Application.Membros.ListarVinculosMembro;
using SigAguia.Application.Membros.EncerrarVinculoMembroUnidade;
using SigAguia.Application.Cargos.Repositories;
using SigAguia.Application.Cargos.CriarCargo;
using SigAguia.Application.Cargos.ListarCargos;
using SigAguia.Application.Cargos.AtualizarCargo;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("SigAguia")
    ?? throw new InvalidOperationException(
        "Connection string 'SigAguia' não configurada.");

builder.Services.AddDbContext<SigAguiaDbContext>(options =>
    options.UseNpgsql(connectionString));


builder.Services.AddScoped<IUnidadeRepository, UnidadeRepository>();
builder.Services.AddScoped<CriarUnidadeHandler>();
builder.Services.AddScoped<ListarUnidadesHandler>();
builder.Services.AddScoped<BuscarUnidadePorIdHandler>();
builder.Services.AddScoped<AtualizarUnidadeHandler>();
builder.Services.AddScoped<AlterarStatusUnidadeHandler>();

builder.Services.AddScoped<IPessoaRepository, PessoaRepository>();
builder.Services.AddScoped<CriarPessoaHandler>();
builder.Services.AddScoped<BuscarPessoaPorIdHandler>();
builder.Services.AddScoped<ListarPessoasHandler>();
builder.Services.AddScoped<AtualizarPessoaHandler>();

builder.Services.AddScoped<IMembroRepository, MembroRepository>();
builder.Services.AddScoped<CriarMembroHandler>();
builder.Services.AddScoped<BuscarMembroPorIdHandler>();
builder.Services.AddScoped<ListarMembrosHandler>();
builder.Services.AddScoped<AtualizarMembroHandler>();

builder.Services.AddScoped<IMembroUnidadeRepository, MembroUnidadeRepository>();
builder.Services.AddScoped<CriarVinculoMembroUnidadeHandler>();
builder.Services.AddScoped<ListarVinculosMembroHandler>();
builder.Services.AddScoped<EncerrarVinculoMembroUnidadeHandler>();

builder.Services.AddScoped<ICargoRepository, CargoRepository>();
builder.Services.AddScoped<CriarCargoHandler>();
builder.Services.AddScoped<ListarCargosHandler>();
builder.Services.AddScoped<AtualizarCargoHandler>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm",
    "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();

    return forecast;
})
.WithName("GetWeatherForecast");

app.MapPost("/unidades", async (
    CriarUnidadeCommand command,
    CriarUnidadeHandler handler,
    CancellationToken cancellationToken) =>
{
    try
    {
        var resultado = await handler.ExecutarAsync(
            command,
            cancellationToken);

        return Results.Created(
            $"/unidades/{resultado.Id}",
            resultado);
    }
    catch (NomeUnidadeInvalidoException exception)
    {
        return Results.BadRequest(new
        {
            mensagem = exception.Message
        });
    }
    catch (MatrizJaExisteException exception)
    {
        return Results.Conflict(new
        {
            mensagem = exception.Message
        });
    }
});

app.MapGet("/unidades", async (
    ListarUnidadesHandler handler,
    CancellationToken cancellationToken) =>
{
    var resultado = await handler.ExecutarAsync(cancellationToken);

    return Results.Ok(resultado);
});

app.MapGet("/unidades/{id:guid}", async (
   Guid id,
   BuscarUnidadePorIdHandler handler,
   CancellationToken cancellationToken) =>
{
    var resultado = await handler.ExecutarAsync(
        id,
        cancellationToken);

    if (resultado is null)
    {
        return Results.NotFound(new
        {
            mensagem = "Unidade não encontrada."
        });
    }

    return Results.Ok(resultado);
});

app.MapPut("/unidades/{id:guid}", async (
   Guid id,
   AtualizarUnidadeCommand command,
   AtualizarUnidadeHandler handler,
   CancellationToken cancellationToken) =>
{
    try
    {
        var atualizado = await handler.ExecutarAsync(
            id,
            command,
            cancellationToken);

        if (!atualizado)
        {
            return Results.NotFound(new
            {
                mensagem = "Unidade não encontrada."
            });
        }

        return Results.Ok(new
        {
            mensagem = "Unidade atualizada com sucesso."
        });
    }
    catch (NomeUnidadeInvalidoException exception)
    {
        return Results.BadRequest(new
        {
            mensagem = exception.Message
        });
    }
});

app.MapPatch("/unidades/{id:guid}/status", async (
  Guid id,
  AlterarStatusUnidadeCommand command,
  AlterarStatusUnidadeHandler handler,
  CancellationToken cancellationToken) =>
{
    var atualizado = await handler.ExecutarAsync(
        id,
        command,
        cancellationToken);

    if (!atualizado)
    {
        return Results.NotFound(new
        {
            mensagem = "Unidade não encontrada."
        });
    }

    return Results.Ok(new
    {
        mensagem = "Status da unidade atualizado com sucesso."
    });
}); 

app.MapPost("/pessoas", async (
    CriarPessoaCommand command,
    CriarPessoaHandler handler,
    CancellationToken cancellationToken) =>
{
    try
    {
        var id = await handler.ExecutarAsync(
            command,
            cancellationToken);

        return Results.Created($"/pessoas/{id}", new
        {
            id
        });
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(new
        {
            mensagem = exception.Message
        });
    }
});

app.MapGet("/pessoas/{id:guid}", async (
   Guid id,
   BuscarPessoaPorIdHandler handler,
   CancellationToken cancellationToken) =>
{
    var pessoa = await handler.ExecutarAsync(id, cancellationToken);

    if (pessoa is null)
        return Results.NotFound(new { mensagem = "Pessoa não encontrada." });

    return Results.Ok(pessoa);
});

app.MapGet("/pessoas", async (
    ListarPessoasHandler handler,
    CancellationToken cancellationToken) =>
{
    var pessoas = await handler.ExecutarAsync(cancellationToken);

    return Results.Ok(pessoas);
});

app.MapPut("/pessoas/{id:guid}", async (
    Guid id,
    AtualizarPessoaCommand command,
    AtualizarPessoaHandler handler,
    CancellationToken cancellationToken) =>
{
    try
    {
        var atualizado = await handler.ExecutarAsync(
            id,
            command,
            cancellationToken);

        if (!atualizado)
        {
            return Results.NotFound(new
            {
                mensagem = "Pessoa não encontrada."
            });
        }

        return Results.NoContent();
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(new
        {
            mensagem = exception.Message
        });
    }
});

app.MapPost("/membros", async (
    CriarMembroCommand command,
    CriarMembroHandler handler,
    CancellationToken cancellationToken) =>
{
    try
    {
        var id = await handler.ExecutarAsync(
            command,
            cancellationToken);

        return Results.Created($"/membros/{id}", new
        {
            id
        });
    }
    catch (ArgumentException exception)
    {
        if (exception.Message == "Pessoa não encontrada.")
        {
            return Results.NotFound(new
            {
                mensagem = exception.Message
            });
        }

        return Results.BadRequest(new
        {
            mensagem = exception.Message
        });
    }
    catch (InvalidOperationException exception)
    {
        return Results.Conflict(new
        {
            mensagem = exception.Message
        });
    }
});

app.MapGet("/membros/{id:guid}", async (
    Guid id,
    BuscarMembroPorIdHandler handler,
    CancellationToken cancellationToken) =>
{
    var membro = await handler.ExecutarAsync(
        id,
        cancellationToken);

    if (membro is null)
    {
        return Results.NotFound(new
        {
            mensagem = "Membro não encontrado."
        });
    }

    return Results.Ok(membro);
});

app.MapGet("/membros", async (
    ListarMembrosHandler handler,
    CancellationToken cancellationToken) =>
{
    var membros = await handler.ExecutarAsync(cancellationToken);

    return Results.Ok(membros);
}); 

app.MapPut("/membros/{id:guid}", async (
    Guid id,
    AtualizarMembroCommand command,
    AtualizarMembroHandler handler,
    CancellationToken cancellationToken) =>
{
    var atualizado = await handler.ExecutarAsync(
        id,
        command,
        cancellationToken);

    if (!atualizado)
    {
        return Results.NotFound();
    }

    return Results.NoContent();
});
app.MapPost("/membros/{id:guid}/unidades", async (
    Guid id,
    CriarVinculoMembroUnidadeCommand command,
    CriarVinculoMembroUnidadeHandler handler,
    CancellationToken cancellationToken) =>
{
    try
    {
        var vinculoId = await handler.ExecutarAsync(
            id,
            command,
            cancellationToken);

        return Results.Created(
            $"/membros/{id}/unidades",
            new { id = vinculoId });
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(new
        {
            mensagem = exception.Message
        });
    }
    catch (KeyNotFoundException exception)
    {
        return Results.NotFound(new
        {
            mensagem = exception.Message
        });
    }
    catch (InvalidOperationException exception)
    {
        return Results.Conflict(new
        {
            mensagem = exception.Message
        });
    }
});
app.MapGet("/membros/{id:guid}/unidades", async (
    Guid id,
    ListarVinculosMembroHandler handler,
    CancellationToken cancellationToken) =>
{
    var vinculos = await handler.ExecutarAsync(id, cancellationToken);

    return Results.Ok(vinculos);
});

app.MapPatch("/membros/unidades/{vinculoId:guid}/encerrar", async (
    Guid vinculoId,
    EncerrarVinculoRequest request,
    EncerrarVinculoMembroUnidadeHandler handler,
    CancellationToken cancellationToken) =>
{
    try
    {
        await handler.ExecutarAsync(
            vinculoId,
            request.DataFim,
            cancellationToken);

        return Results.Ok(new
        {
            mensagem = "Vínculo encerrado com sucesso."
        });
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(new { mensagem = exception.Message });
    }
    catch (KeyNotFoundException exception)
    {
        return Results.NotFound(new { mensagem = exception.Message });
    }
    catch (InvalidOperationException exception)
    {
        return Results.Conflict(new { mensagem = exception.Message });
    }
});

app.MapPost("/cargos", async (
    CriarCargoCommand command,
    CriarCargoHandler handler,
    CancellationToken cancellationToken) =>
{
    try
    {
        var id = await handler.ExecutarAsync(
            command,
            cancellationToken);

        return Results.Created($"/cargos/{id}", new { id });
    }

    catch (InvalidOperationException exception)
    {
        return Results.Conflict(new
        {
            mensagem = exception.Message
        });
    }

    catch (ArgumentException exception)
    {
        return Results.BadRequest(new
        {
            mensagem = exception.Message
        });
    }
});

app.MapGet("/cargos", async (
    ListarCargosHandler handler,
    CancellationToken cancellationToken) =>
{
    var cargos = await handler.HandleAsync(cancellationToken);

    return Results.Ok(cargos);
});

app.MapPut("/cargos/{id:guid}", async (
    Guid id,
    AtualizarCargoCommand command,
    AtualizarCargoHandler handler,
    CancellationToken cancellationToken) =>
{
    try
    {
        var atualizado = await handler.ExecutarAsync(
            id,
            command,
            cancellationToken);

        if (!atualizado)
        {
            return Results.NotFound(new
            {
                mensagem = "Cargo não encontrado."
            });
        }

        return Results.Ok(new
        {
            mensagem = "Cargo atualizado com sucesso."
        });
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(new
        {
            mensagem = exception.Message
        });
    }
    catch (InvalidOperationException exception)
    {
        return Results.Conflict(new
        {
            mensagem = exception.Message
        });
    }
});


app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
public record EncerrarVinculoRequest(DateOnly DataFim);