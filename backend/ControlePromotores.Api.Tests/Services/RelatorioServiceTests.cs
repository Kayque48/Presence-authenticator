using System.Text;
using ControlePromotores.Api.BD;
using ControlePromotores.Api.DTOs;
using ControlePromotores.Api.Models;
using ControlePromotores.Api.Services;
using ControlePromotores.Api.Tests.TestSupport;
using ControlePromotores.Api.Utils;

namespace ControlePromotores.Api.Tests.Services;

public class RelatorioServiceTests
{
    [Fact]
    public async Task GetRelatorioAgregadoAsync_DevePreencherSaidaEDuracao()
    {
        using var db = TestDbContextFactory.Create();
        var filtro = await CriarVisitaFechadaAsync(db.Context);
        var service = new RelatorioService(db.Context);

        var relatorio = await service.GetRelatorioAgregadoAsync(filtro);

        var registro = Assert.Single(relatorio.Registros!);
        var entradaEsperada = HorarioLocalHelper.ConverterUtcParaLocal(new DateTime(2026, 5, 27, 9, 0, 0, DateTimeKind.Utc));
        var saidaEsperada = HorarioLocalHelper.ConverterUtcParaLocal(new DateTime(2026, 5, 27, 9, 45, 0, DateTimeKind.Utc));

        Assert.Equal(entradaEsperada, registro.Entrada);
        Assert.NotNull(registro.Saida);
        Assert.Equal(saidaEsperada, registro.Saida.Value);
        Assert.Equal(45, registro.DuracaoMinutos);
        Assert.Equal(45m, relatorio.DuracaoMediaMinutos);
    }

    [Fact]
    public async Task ExportarCSVAsync_DeveExportarSaidaDuracaoENomeIntuitivo()
    {
        using var db = TestDbContextFactory.Create();
        var filtro = await CriarVisitaFechadaAsync(db.Context);
        var service = new RelatorioService(db.Context);

        var response = await service.ExportarCSVAsync(filtro);
        var csv = Encoding.UTF8.GetString(response.ConteudoArquivo);

        Assert.StartsWith("relatorio-acessos_20260527-20260527_", response.NomeArquivo);
        Assert.EndsWith(".csv", response.NomeArquivo);
        Assert.Contains("2026-05-27 06:00:00,2026-05-27 06:45:00,45", csv);
    }

    private static async Task<FiltroRelatorioRequest> CriarVisitaFechadaAsync(PromotoresContext context)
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

        var entradaEm = new DateTime(2026, 5, 27, 9, 0, 0, DateTimeKind.Utc);
        var saidaEm = entradaEm.AddMinutes(45);

        context.Registros.AddRange(
            new Registro
            {
                PromotorId = promotor.Id,
                EmpresaId = empresa.Id,
                Tipo = "entrada",
                DataHora = entradaEm,
                RegistradoPor = usuario.Id
            },
            new Registro
            {
                PromotorId = promotor.Id,
                EmpresaId = empresa.Id,
                Tipo = "saida",
                DataHora = saidaEm,
                PermanenciaMin = 45,
                RegistradoPor = usuario.Id
            });

        await context.SaveChangesAsync();

        var entradaLocal = HorarioLocalHelper.ConverterUtcParaLocal(entradaEm);

        return new FiltroRelatorioRequest
        {
            DataInicio = entradaLocal.Date,
            DataFim = entradaLocal.Date.AddDays(1).AddTicks(-1)
        };
    }
}
