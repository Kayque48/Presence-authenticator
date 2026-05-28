using ControlePromotores.Api.BD;
using ControlePromotores.Api.Models;
using ControlePromotores.Api.Services;
using ControlePromotores.Api.Tests.TestSupport;
using ControlePromotores.Api.Utils;
using Microsoft.EntityFrameworkCore;

namespace ControlePromotores.Api.Tests.Services;

public class RegistroAcessoServiceTests
{
    [Fact]
    public async Task RegistrarEntradaAsync_DeveRegistrarEntradaValida()
    {
        using var db = TestDbContextFactory.Create();
        var (promotor, empresa, usuario) = await CriarCenarioBasicoAsync(db.Context);
        var service = new RegistroAcessoService(db.Context);

        var response = await service.RegistrarEntradaAsync(promotor.Id, empresa.Id, usuario.Id);

        Assert.Equal("entrada", response.Tipo);
        Assert.Equal(promotor.Id, response.PromotorId);
        Assert.Equal(empresa.Id, response.EmpresaId);
        Assert.Equal(1, await db.Context.Registros.CountAsync());
    }

    [Fact]
    public async Task RegistrarEntradaAsync_DeveBloquearEntradaDuplicadaAberta()
    {
        using var db = TestDbContextFactory.Create();
        var (promotor, empresa, usuario) = await CriarCenarioBasicoAsync(db.Context);
        var service = new RegistroAcessoService(db.Context);

        await service.RegistrarEntradaAsync(promotor.Id, empresa.Id, usuario.Id);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.RegistrarEntradaAsync(promotor.Id, empresa.Id, usuario.Id));

        Assert.Contains("entrada em aberto", exception.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(1, await db.Context.Registros.CountAsync());
    }

    [Fact]
    public async Task RegistrarEntradaAsync_DeveBloquearEntradaQuandoDiaLocalNaoPermitido()
    {
        using var db = TestDbContextFactory.Create();
        var (promotor, empresa, usuario) = await CriarCenarioBasicoAsync(db.Context);
        var vinculo = await db.Context.PromotoresEmpresas.SingleAsync();
        vinculo.DiasPermitidos = (byte)(127 & ~ObterBitDia(HorarioLocalHelper.AgoraLocal().DayOfWeek));
        await db.Context.SaveChangesAsync();
        var service = new RegistroAcessoService(db.Context);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.RegistrarEntradaAsync(promotor.Id, empresa.Id, usuario.Id));

        Assert.Contains("permitida", exception.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(0, await db.Context.Registros.CountAsync());
    }

    [Fact]
    public async Task RegistrarSaidaAsync_DeveRegistrarSaidaEGravarPermanencia()
    {
        using var db = TestDbContextFactory.Create();
        var (promotor, empresa, usuario) = await CriarCenarioBasicoAsync(db.Context);
        var service = new RegistroAcessoService(db.Context);

        await service.RegistrarEntradaAsync(promotor.Id, empresa.Id, usuario.Id);

        var entrada = await db.Context.Registros.SingleAsync(r => r.Tipo == "entrada");
        entrada.DataHora = DateTime.UtcNow.Date;
        await db.Context.SaveChangesAsync();

        var response = await service.RegistrarSaidaAsync(promotor.Id, empresa.Id, usuario.Id);

        Assert.Equal("saida", response.Tipo);
        Assert.True(response.PermanenciaMin.HasValue);
        Assert.True(response.PermanenciaMin >= 0);
        Assert.Equal(2, await db.Context.Registros.CountAsync());
    }

    [Fact]
    public async Task RegistrarSaidaAsync_DeveEncerrarEntradaAbertaAntiga()
    {
        using var db = TestDbContextFactory.Create();
        var (promotor, empresa, usuario) = await CriarCenarioBasicoAsync(db.Context);

        db.Context.Registros.Add(new Registro
        {
            PromotorId = promotor.Id,
            EmpresaId = empresa.Id,
            Tipo = "entrada",
            DataHora = DateTime.UtcNow.AddDays(-2),
            RegistradoPor = usuario.Id
        });
        await db.Context.SaveChangesAsync();

        await using var contextoAposRestart = db.CreateContext();
        var service = new RegistroAcessoService(contextoAposRestart);

        var response = await service.RegistrarSaidaAsync(promotor.Id, empresa.Id, usuario.Id);

        Assert.Equal("saida", response.Tipo);
        Assert.Equal(2, await contextoAposRestart.Registros.CountAsync());
        Assert.Empty(await service.GetPromotoresAtivosAsync());
    }

    [Fact]
    public async Task RegistrarSaidaAsync_DevePermitirSaidaMesmoQuandoDiaAtualNaoPermitido()
    {
        using var db = TestDbContextFactory.Create();
        var (promotor, empresa, usuario) = await CriarCenarioBasicoAsync(db.Context);
        var service = new RegistroAcessoService(db.Context);

        await service.RegistrarEntradaAsync(promotor.Id, empresa.Id, usuario.Id);

        var vinculo = await db.Context.PromotoresEmpresas.SingleAsync();
        vinculo.DiasPermitidos = (byte)(127 & ~ObterBitDia(HorarioLocalHelper.AgoraLocal().DayOfWeek));
        await db.Context.SaveChangesAsync();

        var response = await service.RegistrarSaidaAsync(promotor.Id, empresa.Id, usuario.Id);

        Assert.Equal("saida", response.Tipo);
        Assert.Equal(2, await db.Context.Registros.CountAsync());
    }

    [Fact]
    public async Task GetPromotoresAtivosAsync_DeveReconstruirEntradaAbertaAntiga()
    {
        using var db = TestDbContextFactory.Create();
        var (promotor, empresa, usuario) = await CriarCenarioBasicoAsync(db.Context);
        var entradaAntiga = DateTime.UtcNow.AddDays(-1).AddHours(-2);
        db.Context.Registros.Add(new Registro
        {
            PromotorId = promotor.Id,
            EmpresaId = empresa.Id,
            Tipo = "entrada",
            DataHora = entradaAntiga,
            RegistradoPor = usuario.Id
        });
        await db.Context.SaveChangesAsync();
        var service = new RegistroAcessoService(db.Context);

        var ativos = await service.GetPromotoresAtivosAsync();

        var ativo = Assert.Single(ativos);
        Assert.Equal(promotor.Id, ativo.PromotorId);
        Assert.Equal(empresa.Id, ativo.EmpresaId);
        Assert.Equal(HorarioLocalHelper.ConverterUtcParaLocal(entradaAntiga), ativo.EntradaEm);
        Assert.True(ativo.MinutosEmAtendimento > 0);
    }

    private static int ObterBitDia(DayOfWeek diaSemana)
    {
        return diaSemana switch
        {
            DayOfWeek.Sunday => 1,
            DayOfWeek.Monday => 2,
            DayOfWeek.Tuesday => 4,
            DayOfWeek.Wednesday => 8,
            DayOfWeek.Thursday => 16,
            DayOfWeek.Friday => 32,
            DayOfWeek.Saturday => 64,
            _ => 0
        };
    }

    private static async Task<(Promotor Promotor, Empresa Empresa, Usuario Usuario)> CriarCenarioBasicoAsync(
        PromotoresContext context)
    {
        var empresa = new Empresa
        {
            CNPJ = "12345678000190",
            RazaoSocial = "Empresa Teste LTDA",
            NomeFantasia = "Empresa Teste",
            Telefone = "11999999999",
            Email = "empresa@teste.com",
            Endereco = "Rua Teste, 123",
            Ativo = true
        };

        var usuario = new Usuario
        {
            Nome = "Usuario Teste",
            Login = "usuario.teste",
            SenhaHash = "hash",
            Telefone = "11988888888",
            Cargo = "Admin",
            Perfil = "admin",
            Ativo = true
        };

        var promotor = new Promotor
        {
            CPF = "12345678901",
            Nome = "Promotor Teste",
            Tipo = "promotor",
            Ativo = true
        };

        context.Empresas.Add(empresa);
        context.Usuarios.Add(usuario);
        context.Promotores.Add(promotor);
        await context.SaveChangesAsync();

        context.PromotoresEmpresas.Add(new PromotorEmpresa
        {
            PromotorId = promotor.Id,
            EmpresaId = empresa.Id,
            DiasPermitidos = 127,
            Ativo = true
        });
        await context.SaveChangesAsync();

        return (promotor, empresa, usuario);
    }
}
