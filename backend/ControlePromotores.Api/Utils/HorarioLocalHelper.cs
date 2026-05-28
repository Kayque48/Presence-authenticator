namespace ControlePromotores.Api.Utils
{
    /// <summary>
    /// Centraliza conversões entre UTC do banco e horário local de São Paulo.
    /// </summary>
    public static class HorarioLocalHelper
    {
        private static readonly TimeZoneInfo FusoHorario = ObterFusoHorario();

        public static DateTime AgoraLocal()
        {
            return ConverterUtcParaLocal(DateTime.UtcNow);
        }

        public static DateTime ConverterUtcParaLocal(DateTime dataUtc)
        {
            var utc = dataUtc.Kind == DateTimeKind.Utc
                ? dataUtc
                : DateTime.SpecifyKind(dataUtc, DateTimeKind.Utc);

            return TimeZoneInfo.ConvertTimeFromUtc(utc, FusoHorario);
        }

        public static DateTime ConverterLocalParaUtc(DateTime dataLocal)
        {
            if (dataLocal.Kind == DateTimeKind.Utc)
                return dataLocal;

            if (dataLocal.Kind == DateTimeKind.Local)
                return dataLocal.ToUniversalTime();

            return TimeZoneInfo.ConvertTimeToUtc(
                DateTime.SpecifyKind(dataLocal, DateTimeKind.Unspecified),
                FusoHorario);
        }

        private static TimeZoneInfo ObterFusoHorario()
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
            }
            catch (TimeZoneNotFoundException)
            {
            }
            catch (InvalidTimeZoneException)
            {
            }

            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
            }
            catch (TimeZoneNotFoundException)
            {
            }
            catch (InvalidTimeZoneException)
            {
            }

            return TimeZoneInfo.CreateCustomTimeZone(
                "America/Sao_Paulo_Fallback",
                TimeSpan.FromHours(-3),
                "America/Sao_Paulo",
                "America/Sao_Paulo");
        }
    }
}
