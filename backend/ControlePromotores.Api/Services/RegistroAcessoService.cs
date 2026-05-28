using Microsoft.EntityFrameworkCore;
using ControlePromotores.Api.BD;
using ControlePromotores.Api.Models;
using ControlePromotores.Api.DTOs;
using ControlePromotores.Api.Utils;

namespace ControlePromotores.Api.Services
{
    /// <summary>
    /// Serviço que gerencia o ciclo de vida de registros de acesso (entrada/saída).
    /// Implementa validações de negócio: impede entradas duplicadas, calcula permanência ao registrar saída.
    /// Modelo: Cada visita = 2 registros (entrada + saída) com timestamp e duração armazenados.
    /// </summary>
    public class RegistroAcessoService
    {
        private readonly PromotoresContext _context;

        public RegistroAcessoService(PromotoresContext context)
        {
            _context = context;
        }

        public async Task<RegistroResponse> RegistrarEntradaAsync(int promotorId, int empresaId, int usuarioId, string? observacao = null)
        {
            var promotor = await _context.Promotores.FindAsync(promotorId);
            if (promotor == null)
                throw new KeyNotFoundException("Promotor não encontrado.");

            if (!promotor.Ativo)
                throw new InvalidOperationException("Promotor inativo não pode registrar entrada.");

            var empresa = await _context.Empresas.FindAsync(empresaId);
            if (empresa == null)
                throw new KeyNotFoundException("Empresa não encontrada.");

            if (!empresa.Ativo)
                throw new InvalidOperationException("Empresa inativa não pode receber registros de entrada.");

            var usuario = await _context.Usuarios.FindAsync(usuarioId);
            if (usuario == null)
                throw new KeyNotFoundException("Usuário não encontrado.");

            var dataEntrada = DateTime.UtcNow;
            var diaLocal = HorarioLocalHelper.ConverterUtcParaLocal(dataEntrada).DayOfWeek;
            await ValidarVinculoEDiasPermitidosAsync(promotor, empresaId, diaLocal, "Entrada");

            // Validação de negócio: Impede entradas duplicadas (promotor não pode ter 2 entradas abertas no mesmo dia/empresa).
            // Consulta: Busca entrada do dia atual SEM saída correspondente (saída posterior).
            // Garante que cada promotor tem no máximo 1 visita ativa por empresa.
            var entradaAberta = await _context.Registros
                .Where(r => r.PromotorId == promotorId
                            && r.EmpresaId == empresaId
                            && r.Tipo == "entrada")
                .AnyAsync(r => !_context.Registros.Any(rs =>
                    rs.PromotorId == r.PromotorId &&
                    rs.EmpresaId == r.EmpresaId &&
                    rs.Tipo == "saida" &&
                    rs.DataHora > r.DataHora));

            if (entradaAberta)
                throw new InvalidOperationException("Já existe uma entrada em aberto para este promotor nesta empresa.");

            var registro = new Registro
            {
                PromotorId = promotorId,
                EmpresaId = empresaId,
                Tipo = "entrada",
                DataHora = dataEntrada,
                RegistradoPor = usuarioId,
                Observacao = observacao
            };

            _context.Registros.Add(registro);
            await _context.SaveChangesAsync();

            return await MapearParaResponseAsync(registro.Id);
        }

        public async Task<RegistroResponse> RegistrarSaidaAsync(int promotorId, int empresaId, int usuarioId, string? observacao = null)
        {
            var promotor = await _context.Promotores.FindAsync(promotorId);
            if (promotor == null)
                throw new KeyNotFoundException("Promotor não encontrado.");

            var empresa = await _context.Empresas.FindAsync(empresaId);
            if (empresa == null)
                throw new KeyNotFoundException("Empresa não encontrada.");

            var usuario = await _context.Usuarios.FindAsync(usuarioId);
            if (usuario == null)
                throw new KeyNotFoundException("Usuário não encontrado.");

            // A restrição de dias bloqueia entrada; a saída deve encerrar atendimento aberto.
            await ValidarVinculoEDiasPermitidosAsync(promotor, empresaId, DayOfWeek.Sunday, "Saída", validarDiasPermitidos: false);

            // Busca entrada aberta (sem saída posterior) no mesmo dia/empresa.
            var entradaAberta = await _context.Registros
                .Where(r => r.PromotorId == promotorId
                            && r.EmpresaId == empresaId
                            && r.Tipo == "entrada")
                .Where(r => !_context.Registros.Any(rs =>
                    rs.PromotorId == r.PromotorId &&
                    rs.EmpresaId == r.EmpresaId &&
                    rs.Tipo == "saida" &&
                    rs.DataHora > r.DataHora))
                .OrderByDescending(r => r.DataHora)
                .FirstOrDefaultAsync();

            if (entradaAberta == null)
                throw new InvalidOperationException("Não há entrada em aberto para registrar saída.");

            // Cálculo de permanência: Diferença em minutos entre saída e entrada.
            // Armazenado na tabela Registros para análise: duração média de visita, time-on-site, etc.
            var dataSaida = DateTime.UtcNow;
            var permanenciaMin = (int)Math.Floor((dataSaida - entradaAberta.DataHora).TotalMinutes);

            var registro = new Registro
            {
                PromotorId = promotorId,
                EmpresaId = empresaId,
                Tipo = "saida",
                DataHora = dataSaida,
                PermanenciaMin = permanenciaMin,
                RegistradoPor = usuarioId,
                Observacao = observacao
            };

            _context.Registros.Add(registro);
            await _context.SaveChangesAsync();

            return await MapearParaResponseAsync(registro.Id);
        }

        public async Task<List<PromotorAtivoResponse>> GetPromotoresAtivosAsync()
        {
            var agora = DateTime.UtcNow;

            var entradasAbertas = await _context.Registros
                .Include(r => r.Promotor)
                .Include(r => r.Empresa)
                .Where(r => r.Tipo == "entrada")
                .Where(r => !_context.Registros.Any(rs =>
                    rs.PromotorId == r.PromotorId &&
                    rs.EmpresaId == r.EmpresaId &&
                    rs.Tipo == "saida" &&
                    rs.DataHora > r.DataHora))
                .OrderByDescending(r => r.DataHora)
                .ToListAsync();

            return entradasAbertas.Select(r => new PromotorAtivoResponse
            {
                PromotorId = r.PromotorId,
                PromotorNome = r.Promotor.Nome,
                EmpresaId = r.EmpresaId,
                EmpresaNome = r.Empresa.RazaoSocial,
                EntradaEm = HorarioLocalHelper.ConverterUtcParaLocal(r.DataHora),
                MinutosEmAtendimento = (int)Math.Floor((agora - r.DataHora).TotalMinutes)
            }).ToList();
        }

        public async Task<List<RegistroResponse>> GetRegistrosByPromotorAsync(int promotorId, DateTime? dataInicio = null, DateTime? dataFim = null)
        {
            var query = _context.Registros
                .Include(r => r.Promotor)
                .Include(r => r.Empresa)
                .Include(r => r.UsuarioRegistrador)
                .Where(r => r.PromotorId == promotorId)
                .AsQueryable();

            if (dataInicio.HasValue)
                query = query.Where(r => r.DataHora >= dataInicio.Value);

            if (dataFim.HasValue)
                query = query.Where(r => r.DataHora <= dataFim.Value);

            var registros = await query
                .OrderByDescending(r => r.DataHora)
                .ToListAsync();

            return registros.Select(MapearParaResponse).ToList();
        }

        public async Task<List<RegistroResponse>> GetRegistrosByEmpresaAsync(int empresaId, DateTime? dataInicio = null, DateTime? dataFim = null)
        {
            var query = _context.Registros
                .Include(r => r.Promotor)
                .Include(r => r.Empresa)
                .Include(r => r.UsuarioRegistrador)
                .Where(r => r.EmpresaId == empresaId)
                .AsQueryable();

            if (dataInicio.HasValue)
                query = query.Where(r => r.DataHora >= dataInicio.Value);

            if (dataFim.HasValue)
                query = query.Where(r => r.DataHora <= dataFim.Value);

            var registros = await query
                .OrderByDescending(r => r.DataHora)
                .ToListAsync();

            return registros.Select(MapearParaResponse).ToList();
        }

        public async Task<RegistroResponse?> GetByIdAsync(int id)
        {
            var registro = await _context.Registros
                .Include(r => r.Promotor)
                .Include(r => r.Empresa)
                .Include(r => r.UsuarioRegistrador)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (registro == null)
                return null;

            return MapearParaResponse(registro);
        }

        private async Task<RegistroResponse> MapearParaResponseAsync(int registroId)
        {
            var registro = await _context.Registros
                .Include(r => r.Promotor)
                .Include(r => r.Empresa)
                .Include(r => r.UsuarioRegistrador)
                .FirstAsync(r => r.Id == registroId);

            return MapearParaResponse(registro);
        }

        private async Task ValidarVinculoEDiasPermitidosAsync(
            Promotor promotor,
            int empresaId,
            DayOfWeek diaSemana,
            string operacao,
            bool validarDiasPermitidos = true)
        {
            if (string.Equals(promotor.Tipo, "exclusivo", StringComparison.OrdinalIgnoreCase))
            {
                if (promotor.EmpresaExclusivaId != empresaId)
                    throw new InvalidOperationException("Promotor exclusivo não possui vínculo com esta empresa.");

                return;
            }

            var vinculo = await _context.PromotoresEmpresas
                .FirstOrDefaultAsync(pe => pe.PromotorId == promotor.Id && pe.EmpresaId == empresaId);

            if (vinculo == null)
                throw new InvalidOperationException("Promotor não possui vínculo com esta empresa.");

            if (!vinculo.Ativo)
                throw new InvalidOperationException("Vinculo do promotor com esta empresa esta inativo.");

            if (validarDiasPermitidos && !DiasPermitidosHelper.IsDiaPermitido(vinculo.DiasPermitidos, diaSemana))
                throw new InvalidOperationException($"{operacao} não permitida para este dia da semana.");
        }

        private RegistroResponse MapearParaResponse(Registro registro)
        {
            return new RegistroResponse
            {
                Id = registro.Id,
                PromotorId = registro.PromotorId,
                PromotorNome = registro.Promotor?.Nome ?? string.Empty,
                EmpresaId = registro.EmpresaId,
                EmpresaNome = registro.Empresa?.RazaoSocial ?? string.Empty,
                Tipo = registro.Tipo,
                DataHora = HorarioLocalHelper.ConverterUtcParaLocal(registro.DataHora),
                PermanenciaMin = registro.PermanenciaMin,
                RegistradoPor = registro.RegistradoPor,
                NomeUsuario = registro.UsuarioRegistrador?.Nome ?? string.Empty,
                Observacao = registro.Observacao
            };
        }
    }
}
