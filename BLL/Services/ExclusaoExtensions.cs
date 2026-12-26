using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using HotelSistema.Data.Contexts;

namespace HotelSistema.BLL.Services
{
    internal static class ExclusaoExtensions
    {
        // Grava a exclusão. Se o banco bloquear porque o registro é usado em outra tabela,
        // troca o erro técnico por uma mensagem que o usuário entende.
        public static async Task SalvarExclusaoAsync(this HotelDbContext context)
        {
            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation })
            {
                throw new Exception("o cadastro está em uso em outros registros do sistema.", ex);
            }
        }
    }
}
