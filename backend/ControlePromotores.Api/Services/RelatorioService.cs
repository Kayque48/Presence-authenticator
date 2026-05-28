using Microsoft.EntityFrameworkCore;
using System.Text;
using ControlePromotores.Api.BD;
using ControlePromotores.Api.DTOs;
using ControlePromotores.Api.Models;
using ControlePromotores.Api.Utils;

namespace ControlePromotores.Api.Services
{
    /// <summary>
    /// Serviço de relatórios com filtragem por período, empresa e promotor.
    /// Suporta exportação CSV para análise em ferramentas externas.
    /// Agregações: total de visitas, permanência média, e contagem de promotores/empresas únicos.
    /// </summary>
    public class RelatorioService
    {
        private readonly PromotoresContext _context;

        public RelatorioService(PromotoresContext context)
        {
            _context = context;
        }

        public async Task<RelatorioAgregadoResponse> GetRelatorioAgregadoAsync(FiltroRelatorioRequest filtro)
        {
            // Filtros chegam em horário local; a consulta usa UTC como o banco.
            var dataInicioUtc = HorarioLocalHelper.ConverterLocalParaUtc(filtro.DataInicio);
            var dataFimUtc = HorarioLocalHelper.ConverterLocalParaUtc(filtro.DataFim);

            // Query base: Filtra por período (DataInicio-DataFim) e tipo entrada (exclui saídas).
            // Relaciona Promotor e Empresa para dados de nome/empresa no relatório.
            var query = _context.Registros
                .Include(r => r.Promotor)
                    .ThenInclude(p => p.PromotorEmpresas)
                .Include(r => r.Empresa)
                .Where(r => r.DataHora >= dataInicioUtc && r.DataHora <= dataFimUtc && r.Tipo == "entrada");

            // Filtros opcionais: Permitem drill-down por empresa específica ou promotor específico.
            // Caso base (null): Retorna relatório consolidado para todo o período/sistema.
            if (filtro.EmpresaId.HasValue)
            {
                query = query.Where(r => r.EmpresaId == filtro.EmpresaId.Value);
            }

            if (filtro.PromotorId.HasValue)
            {
                query = query.Where(r => r.PromotorId == filtro.PromotorId.Value);
            }

            var registros = await query.ToListAsync();
            var saidasPorEntrada = await ObterSaidasPorEntradaAsync(registros);
            var registrosResponse = registros.Select(r =>
            {
                saidasPorEntrada.TryGetValue(r.Id, out var saida);
                var duracaoMinutos = ObterDuracaoMinutos(r, saida);
                var entradaLocal = HorarioLocalHelper.ConverterUtcParaLocal(r.DataHora);

                return new RelatorioRegistroResponse
                {
                    Id = r.Id,
                    PromotorNome = r.Promotor.Nome,
                    EmpresaNome = r.Empresa.NomeFantasia ?? r.Empresa.RazaoSocial,
                    Entrada = entradaLocal,
                    Saida = saida == null ? null : HorarioLocalHelper.ConverterUtcParaLocal(saida.DataHora),
                    DuracaoMinutos = duracaoMinutos,
                    DiasPermitidos = ObterDiasPermitidos(r.Promotor, r.EmpresaId).Dias,
                    DiaCorreto = CalcularDiaCorreto(r.Promotor, r.EmpresaId, entradaLocal.DayOfWeek)
                };
            }).ToList();

            var duracoes = registrosResponse
                .Where(r => r.DuracaoMinutos.HasValue)
                .Select(r => r.DuracaoMinutos!.Value)
                .ToList();
            var totalMinutos = duracoes.Sum();
            var countComDuracao = duracoes.Count;
            var mediaMinutos = countComDuracao > 0 ? (decimal)totalMinutos / countComDuracao : 0;

            return new RelatorioAgregadoResponse
            {
                TotalRegistros = registros.Count,
                DuracaoMediaMinutos = mediaMinutos,
                PromotoresUnicos = registros.Select(r => r.PromotorId).Distinct().Count(),
                EmpresasUnicos = registros.Select(r => r.EmpresaId).Distinct().Count(),
                Registros = registrosResponse
            };
        }

        public async Task<RelatorioCsvResponse> ExportarCSVAsync(FiltroRelatorioRequest filtro)
        {
            var relatorio = await GetRelatorioAgregadoAsync(filtro);
            var csv = GerarCSV(relatorio);
            var nomeArquivo = MontarNomeArquivo(filtro);

            return new RelatorioCsvResponse
            {
                ConteudoArquivo = Encoding.UTF8.GetBytes(csv),
                NomeArquivo = nomeArquivo,
                ContentType = "text/csv"
            };
        }

        private string GerarCSV(RelatorioAgregadoResponse relatorio)
        {
            var sb = new StringBuilder();

            sb.AppendLine("Id,Promotor,Empresa,Entrada,Saída,Duração (minutos)");

            if (relatorio.Registros != null)
            {
                foreach (var registro in relatorio.Registros)
                {
                    var saida = registro.Saida?.ToString("yyyy-MM-dd HH:mm:ss") ?? "";
                    sb.AppendLine($"{registro.Id},\"{registro.PromotorNome}\",\"{registro.EmpresaNome}\"," +
                        $"{registro.Entrada:yyyy-MM-dd HH:mm:ss},{saida},{registro.DuracaoMinutos ?? 0}");
                }
            }

            sb.AppendLine();
            sb.AppendLine("Resumo");
            sb.AppendLine($"Total de Registros,{relatorio.TotalRegistros}");
            sb.AppendLine($"Duração Média (minutos),{relatorio.DuracaoMediaMinutos:F2}");
            sb.AppendLine($"Promotores Únicos,{relatorio.PromotoresUnicos}");
            sb.AppendLine($"Empresas Únicas,{relatorio.EmpresasUnicos}");

            return sb.ToString();
        }

        private async Task<Dictionary<int, Registro>> ObterSaidasPorEntradaAsync(List<Registro> entradas)
        {
            if (entradas.Count == 0)
                return new Dictionary<int, Registro>();

            // Pareia cada entrada com a primeira saída posterior ainda não usada.
            var dataInicial = entradas.Min(r => r.DataHora);
            var promotorIds = entradas.Select(r => r.PromotorId).Distinct().ToList();
            var empresaIds = entradas.Select(r => r.EmpresaId).Distinct().ToList();

            var saidas = await _context.Registros
                .Where(r => r.Tipo == "saida"
                            && r.DataHora > dataInicial
                            && promotorIds.Contains(r.PromotorId)
                            && empresaIds.Contains(r.EmpresaId))
                .OrderBy(r => r.DataHora)
                .ToListAsync();

            var saidasUsadas = new HashSet<int>();
            var pares = new Dictionary<int, Registro>();

            foreach (var entrada in entradas.OrderBy(r => r.DataHora))
            {
                var saida = saidas.FirstOrDefault(s =>
                    !saidasUsadas.Contains(s.Id) &&
                    s.PromotorId == entrada.PromotorId &&
                    s.EmpresaId == entrada.EmpresaId &&
                    s.DataHora > entrada.DataHora);

                if (saida == null)
                    continue;

                saidasUsadas.Add(saida.Id);
                pares[entrada.Id] = saida;
            }

            return pares;
        }

        private static int? ObterDuracaoMinutos(Registro entrada, Registro? saida)
        {
            if (saida == null)
                return null;

            if (saida.PermanenciaMin.HasValue)
                return saida.PermanenciaMin.Value;

            return Math.Max(0, (int)Math.Floor((saida.DataHora - entrada.DataHora).TotalMinutes));
        }

        private static string MontarNomeArquivo(FiltroRelatorioRequest filtro)
        {
            var dataInicioLocal = HorarioLocalHelper.ConverterUtcParaLocal(
                HorarioLocalHelper.ConverterLocalParaUtc(filtro.DataInicio));
            var dataFimLocal = HorarioLocalHelper.ConverterUtcParaLocal(
                HorarioLocalHelper.ConverterLocalParaUtc(filtro.DataFim));

            var partes = new List<string>
            {
                "relatorio-acessos",
                $"{dataInicioLocal:yyyyMMdd}-{dataFimLocal:yyyyMMdd}"
            };

            if (filtro.EmpresaId.HasValue)
                partes.Add($"empresa-{filtro.EmpresaId.Value}");

            if (filtro.PromotorId.HasValue)
                partes.Add($"promotor-{filtro.PromotorId.Value}");

            partes.Add(DateTime.Now.ToString("HHmmss"));

            return string.Join("_", partes) + ".csv";
        }

        private static bool CalcularDiaCorreto(Promotor promotor, int empresaId, DayOfWeek diaSemana)
        {
            var diasPermitidos = ObterDiasPermitidos(promotor, empresaId);

            return diasPermitidos.SemRestricao ||
                (diasPermitidos.Bitmask.HasValue &&
                 DiasPermitidosHelper.IsDiaPermitido(diasPermitidos.Bitmask.Value, diaSemana));
        }

        private static (string[] Dias, int? Bitmask, bool SemRestricao) ObterDiasPermitidos(Promotor promotor, int empresaId)
        {
            if (string.Equals(promotor.Tipo, "exclusivo", StringComparison.OrdinalIgnoreCase))
                return (new[] { "Sem restrição" }, null, true);

            var vinculo = promotor.PromotorEmpresas
                .FirstOrDefault(pe => pe.EmpresaId == empresaId && pe.Ativo);

            if (vinculo == null)
                return (Array.Empty<string>(), null, false);

            return (DiasPermitidosHelper.BitmaskParaDiaArray(vinculo.DiasPermitidos), vinculo.DiasPermitidos, false);
        }
    }
}
