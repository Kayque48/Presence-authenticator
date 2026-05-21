using ControlePromotores.Api.BD;
using ControlePromotores.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ControlePromotores.Api.Data
{
    public static class DataInitializer
    {
        /// <summary>
        /// Inicializa dados padrao do sistema e sincroniza ajustes pontuais do MySQL.
        /// Em SQLite, cria schema automaticamente para desenvolvimento offline.
        /// </summary>
        public static async Task InitializeAsync(PromotoresContext context, bool useSqlite = false)
        {
            try
            {
                if (useSqlite)
                {
                    await context.Database.EnsureCreatedAsync();
                    Console.WriteLine("Schema SQLite criado/verificado");
                }
                else
                {
                    Console.WriteLine("Usando schema MySQL oficial (PromoterAccessControlDB.sql)");
                    await SincronizarTriggersMySqlAsync(context);
                }

                if (await context.Usuarios.AnyAsync(u => u.Login == "admin"))
                {
                    Console.WriteLine("Usuario admin ja existe, pulando inicializacao");
                    return;
                }

                var usuarioAdmin = new Usuario
                {
                    Nome = "Administrador",
                    Login = "admin",
                    SenhaHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    Telefone = "0000-0000",
                    Cargo = "Administrador",
                    Perfil = "admin",
                    Ativo = true,
                };

                context.Usuarios.Add(usuarioAdmin);
                await context.SaveChangesAsync();
                Console.WriteLine("Usuario admin criado com sucesso");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao inicializar dados: {ex.Message}");
                throw;
            }
        }

        private static async Task SincronizarTriggersMySqlAsync(PromotoresContext context)
        {
            await context.Database.ExecuteSqlRawAsync("DROP TRIGGER IF EXISTS trg_impede_entrada_duplicada");

            await context.Database.ExecuteSqlRawAsync(@"
CREATE TRIGGER trg_impede_entrada_duplicada
BEFORE INSERT ON registros
FOR EACH ROW
BEGIN
  IF NEW.tipo = 'entrada' THEN
    IF EXISTS (
      SELECT 1
      FROM registros entrada
      WHERE entrada.promotor_id = NEW.promotor_id
        AND entrada.empresa_id = NEW.empresa_id
        AND entrada.tipo = 'entrada'
        AND DATE(entrada.data_hora) = DATE(NEW.data_hora)
        AND NOT EXISTS (
          SELECT 1
          FROM registros saida
          WHERE saida.promotor_id = entrada.promotor_id
            AND saida.empresa_id = entrada.empresa_id
            AND saida.tipo = 'saida'
            AND saida.data_hora > entrada.data_hora
        )
    ) THEN
      SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Ja existe uma entrada em aberto para este promotor nesta empresa.';
    END IF;
  END IF;
END");

            Console.WriteLine("Trigger trg_impede_entrada_duplicada sincronizado");
        }
    }
}
