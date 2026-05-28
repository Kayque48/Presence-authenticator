using ControlePromotores.Api.DTOs;
using ControlePromotores.Api.Models;
using ControlePromotores.Api.Services;
using ControlePromotores.Api.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;

namespace ControlePromotores.Api.Tests.Services;

public class EmpresaServiceTests
{
    [Fact]
    public async Task CreateAsync_DeveCriarEmpresaComCnpjNovo()
    {
        using var db = TestDbContextFactory.Create();
        var service = new EmpresaService(db.Context);
        var request = new CriarEmpresaRequest
        {
            CNPJ = "12.345.678/0001-90",
            RazaoSocial = "Empresa Nova LTDA",
            NomeFantasia = "Empresa Nova",
            Telefone = "11999999999",
            Email = "nova@teste.com",
            Endereco = "Rua Teste, 123"
        };

        var response = await service.CreateAsync(request);

        Assert.Equal("12345678000190", response.CNPJ);
        Assert.Equal("Empresa Nova LTDA", response.RazaoSocial);
        Assert.True(response.Ativo);
        Assert.Equal(1, await db.Context.Empresas.CountAsync());
    }

    [Fact]
    public async Task CreateAsync_DeveInformarQuandoCnpjJaExiste()
    {
        using var db = TestDbContextFactory.Create();
        db.Context.Empresas.Add(new Empresa
        {
            CNPJ = "12345678000190",
            RazaoSocial = "Empresa Existente LTDA",
            NomeFantasia = "Empresa Existente",
            Telefone = "11999999999",
            Email = "existente@teste.com",
            Endereco = "Rua Teste, 123",
            Ativo = true
        });
        await db.Context.SaveChangesAsync();

        var service = new EmpresaService(db.Context);
        var request = new CriarEmpresaRequest
        {
            CNPJ = "12.345.678/0001-90",
            RazaoSocial = "Empresa Duplicada LTDA",
            NomeFantasia = "Empresa Duplicada",
            Telefone = "11888888888",
            Email = "duplicada@teste.com",
            Endereco = "Rua Teste, 456"
        };

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(request));

        Assert.Equal("Já existe empresa com esse CNPJ.", exception.Message);
    }
}
