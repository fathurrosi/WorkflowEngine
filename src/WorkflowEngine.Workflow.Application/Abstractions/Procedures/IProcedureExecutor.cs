using System;
using System.Collections.Generic;
using System.Text;

namespace WorkflowEngine.Workflow.Application.Abstractions.Procedures
{
    public interface IProcedureExecutor
    {
        //Task<int> ExecuteNonQueryAsync(string storedProcedure, params object[] parameters);
        //Task<object?> ExecuteScalarAsync(string storedProcedure, params object[] parameters);

        Task<int> ExecuteNonQueryAsync(string storedProcedure, object? parameters = null);

        Task<T?> ExecuteScalarAsync<T>(string storedProcedure, object? parameters = null);

        Task<List<T>> ExecuteListAsync<T>(string storedProcedure, object? parameters = null);

        Task<T?> ExecuteSingleAsync<T>(string storedProcedure, object? parameters = null);

        Task<List<T>> ExecuteQueryAsync<T>(string sql, object? parameters = null);

        Task<T?> ExecuteQuerySingleAsync<T>(string sql, object? parameters = null);

        // Task<T> ExecuteQueryScalarAsync<T>(string sql, object? parameters = null);
    }
}
