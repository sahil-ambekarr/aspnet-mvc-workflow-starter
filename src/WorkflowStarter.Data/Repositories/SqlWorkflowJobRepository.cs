using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using WorkflowStarter.Domain.Entities;
using WorkflowStarter.Domain.Interfaces;

namespace WorkflowStarter.Data.Repositories
{
    public class SqlWorkflowJobRepository : IWorkflowJobRepository
    {
        private readonly string _connectionString;

        public SqlWorkflowJobRepository(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public async Task CreatePendingJobAsync(Guid jobId, string externalRef, string payloadJson)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("dbo.usp_CreateWorkflowJob", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = jobId;
                command.Parameters.Add("@ExternalRef", SqlDbType.NVarChar, 64).Value = externalRef;
                command.Parameters.Add("@PayloadJson", SqlDbType.NVarChar, -1).Value = payloadJson;

                await connection.OpenAsync().ConfigureAwait(false);
                await command.ExecuteNonQueryAsync().ConfigureAwait(false);
            }
        }

        public async Task CompleteJobWithItemsAsync(Guid jobId, string status, IEnumerable<WorkflowJobItem> items)
        {
            var table = BuildItemsTvp(items);

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("dbo.usp_CompleteWorkflowJobWithItems", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = jobId;
                command.Parameters.Add("@Status", SqlDbType.NVarChar, 32).Value = status;

                var tvpParam = command.Parameters.AddWithValue("@Items", table);
                tvpParam.SqlDbType = SqlDbType.Structured;
                tvpParam.TypeName = "dbo.WorkflowJobItemTableType";

                await connection.OpenAsync().ConfigureAwait(false);
                await command.ExecuteNonQueryAsync().ConfigureAwait(false);
            }
        }

        public async Task<WorkflowJob?> GetByIdAsync(Guid jobId)
        {
            const string sql = @"
                SELECT JobId, ExternalRef, Status, PayloadJson, CreatedAtUtc, UpdatedAtUtc
                FROM dbo.WorkflowJobs
                WHERE JobId = @JobId;";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = jobId;
                await connection.OpenAsync().ConfigureAwait(false);

                using (var reader = await command.ExecuteReaderAsync().ConfigureAwait(false))
                {
                    if (!await reader.ReadAsync().ConfigureAwait(false))
                    {
                        return null;
                    }

                    return new WorkflowJob
                    {
                        JobId = reader.GetGuid(0),
                        ExternalRef = reader.GetString(1),
                        Status = reader.GetString(2),
                        PayloadJson = reader.IsDBNull(3) ? null : reader.GetString(3),
                        CreatedAtUtc = reader.GetDateTime(4),
                        UpdatedAtUtc = reader.GetDateTime(5)
                    };
                }
            }
        }

        private static DataTable BuildItemsTvp(IEnumerable<WorkflowJobItem> items)
        {
            var table = new DataTable();
            table.Columns.Add("LineKey", typeof(string));
            table.Columns.Add("ItemCode", typeof(string));
            table.Columns.Add("Description", typeof(string));
            table.Columns.Add("Quantity", typeof(int));

            foreach (var item in items)
            {
                table.Rows.Add(item.LineKey, item.ItemCode, item.Description, item.Quantity);
            }

            return table;
        }
    }
}
