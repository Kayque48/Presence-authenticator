using ControlePromotores.Api.Utils;

namespace ControlePromotores.Api.Tests.Utils;

public class DiasPermitidosHelperTests
{
    [Fact]
    public void DiaArrayParaBitmask_DeveConverterDiasSelecionados()
    {
        var bitmask = DiasPermitidosHelper.DiaArrayParaBitmask([
            "segunda",
            "quarta",
            "sexta"
        ]);

        Assert.Equal(42, bitmask);
    }

    [Fact]
    public void BitmaskParaDiaArray_DeveRetornarDiasEmOrdemDaSemana()
    {
        var dias = DiasPermitidosHelper.BitmaskParaDiaArray(42);

        Assert.Equal(["segunda", "quarta", "sexta"], dias);
    }

    [Fact]
    public void IsDiaPermitido_DeveValidarDiaPresenteNoBitmask()
    {
        var bitmask = DiasPermitidosHelper.DiaArrayParaBitmask([
            "segunda",
            "quarta",
            "sexta"
        ]);

        Assert.True(DiasPermitidosHelper.IsDiaPermitido(bitmask, DayOfWeek.Monday));
        Assert.False(DiasPermitidosHelper.IsDiaPermitido(bitmask, DayOfWeek.Tuesday));
    }
}
