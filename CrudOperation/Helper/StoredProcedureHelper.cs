using CrudOperation.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

public class StoredProcedureHelper
{
    private readonly ApplicationDbContext _context;

    public StoredProcedureHelper(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task ExecuteStoredProcedureAsync(string spName, object? model = null)
    {
        SqlParameter[] parameters = Array.Empty<SqlParameter>();

        if (model != null)
        {
            // 1. Get the actual parameter names from SQL Server for this SP
            var validSpParameters = await GetSpParameterNames(spName);

            // 2. Map only properties that exist in the SP
            parameters = model.GetType()
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => validSpParameters.Contains("@" + p.Name.ToLower())) // Case-insensitive match
                .Select(p => new SqlParameter("@" + p.Name, p.GetValue(model) ?? DBNull.Value))
                .ToArray();
        }

        string sql = spName;
        if (parameters.Length > 0)
        {
            sql += " " + string.Join(", ", parameters.Select(p => p.ParameterName));
        }

        await _context.Database.ExecuteSqlRawAsync(sql, parameters);
    }
    private async Task<List<string>> GetSpParameterNames(string spName)
    {
        var paramNames = new List<string>();
        var cleanSpName = spName.Split('.').Last().Replace("[", "").Replace("]", "");

        using (var command = _context.Database.GetDbConnection().CreateCommand())
        {
            command.CommandText = @"
            SELECT name FROM sys.parameters 
            WHERE object_id = OBJECT_ID(@spName)";

            var param = command.CreateParameter();
            param.ParameterName = "@spName";
            param.Value = cleanSpName;
            command.Parameters.Add(param);

            if (command.Connection.State != System.Data.ConnectionState.Open)
                await command.Connection.OpenAsync();

            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    paramNames.Add(reader.GetString(0).ToLower());
                }
            }
        }
        return paramNames;
    }

    public async Task<List<T>> QueryStoredProcedureAsync<T>(
    string spName,
    object? model = null) where T : class
    {
        SqlParameter[] parameters = Array.Empty<SqlParameter>();
        string sql = spName;

        if (model != null)
        {
            parameters = model.GetType()
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Select(p =>
                    new SqlParameter("@" + p.Name, p.GetValue(model) ?? DBNull.Value))
                .ToArray();

            if (parameters.Length > 0)
                sql += " " + string.Join(", ", parameters.Select(p => p.ParameterName));
        }

        return await _context.Set<T>()
            .FromSqlRaw(sql, parameters)
            .ToListAsync();
    }


}
