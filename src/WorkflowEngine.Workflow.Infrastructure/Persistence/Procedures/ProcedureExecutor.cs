using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using WorkflowEngine.Workflow.Application.Abstractions.Procedures;
using WorkflowDbContext = WorkflowEngine.Workflow.Infrastructure.Persistence.DbContext;

namespace WorkflowEngine.Workflow.Infrastructure.Persistence.Procedures
{

    public class ProcedureExecutor : IProcedureExecutor
    {
        private readonly WorkflowDbContext _context;

        public ProcedureExecutor(WorkflowDbContext context)
        {
            _context = context;
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(_context.Database.GetConnectionString());
        }

        private int GetCommandTimeout()
        {
            int timeout = _context.Database.GetCommandTimeout() ?? 30;
            return timeout;
        }
        public async Task<int> ExecuteNonQueryAsync(
            string storedProcedure,
            object? parameters = null)
        {
            using var connection = CreateConnection();

            return await connection.ExecuteAsync(
                storedProcedure,
                parameters,
                commandType: CommandType.StoredProcedure,
                commandTimeout: GetCommandTimeout()
            );
        }

        public async Task<T?> ExecuteScalarAsync<T>(
            string storedProcedure,
            object? parameters = null)
        {
            using var connection = CreateConnection();

            return await connection.ExecuteScalarAsync<T>(
                storedProcedure,
                parameters,
                commandType: CommandType.StoredProcedure,
                commandTimeout: GetCommandTimeout()
            );
        }

        public async Task<List<T>> ExecuteListAsync<T>(
            string storedProcedure,
            object? parameters = null)
        {
            using var connection = CreateConnection();

            var result = await connection.QueryAsync<T>(
                storedProcedure,
                parameters,
                commandType: CommandType.StoredProcedure,
                commandTimeout: GetCommandTimeout()
            );

            return result.ToList();
        }

        public async Task<T?> ExecuteSingleAsync<T>(
            string storedProcedure,
            object? parameters = null)
        {
            using var connection = CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<T>(
                storedProcedure,
                parameters,
                commandType: CommandType.StoredProcedure,
                commandTimeout: GetCommandTimeout()
            );
        }

        public async Task<List<T>> ExecuteQueryAsync<T>(
            string sql,
            object? parameters = null)
        {
            using var connection = CreateConnection();

            var result = await connection.QueryAsync<T>(
                sql,
                parameters,
                commandType: CommandType.Text,
                commandTimeout: GetCommandTimeout());

            return result.ToList();
        }

        public async Task<T?> ExecuteQuerySingleAsync<T>(
            string sql,
            object? parameters = null)
        {
            using var connection = CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<T>(
                sql,
                parameters,
                commandType: CommandType.Text,
                commandTimeout: GetCommandTimeout());
        }

        //public async Task<T> ExecuteQueryScalarAsync<T>(
        //    string sql,
        //    object? parameters = null)
        //{
        //    using var connection = CreateConnection();

        //    return await connection.ExecuteScalarAsync<T>(
        //        sql: sql,
        //        param: parameters,
        //        commandType: CommandType.Text,
        //        commandTimeout: GetCommandTimeout());
        //}

    //    public async Task<T> ExecuteMultipleAsync<T>(
    //string storedProcedure,
    //object? parameters,
    //Func<SqlMapper.GridReader, Task<T>> read)
    //    {
    //        using var connection = CreateConnection();

    //        using var multi = await connection.QueryMultipleAsync(
    //            storedProcedure,
    //            parameters,
    //            commandType: CommandType.StoredProcedure,
    //            commandTimeout: GetCommandTimeout());

    //        return await read(multi);
    //    }

    }
}
