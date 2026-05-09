using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Data.Common;
using Dapper;

namespace Basic.Repository
{
    public class DapperContext
    {
        private readonly BasicDbContext _context;

        public DapperContext(BasicDbContext context)
        {
            _context = context;
        }

        private async Task<DbConnection> CreateConnectionAsync()
        {
            var connection = _context.Database.GetDbConnection();

            if (connection.State != ConnectionState.Open)
                await connection.OpenAsync();

            return connection;
        }

        public async Task<IEnumerable<T>> QueryAsync<T>(
            string storedProcedure,
            object? param = null)
        {
            var connection = await CreateConnectionAsync();

            return await connection.QueryAsync<T>(
                storedProcedure,
                param,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<SqlMapper.GridReader> QueryMultipleAsync(
            string storedProcedure,
            object? param = null)
        {
            var connection = await CreateConnectionAsync();

            return await connection.QueryMultipleAsync(
                storedProcedure,
                param,
                commandType: CommandType.StoredProcedure);
        }
    }
}
