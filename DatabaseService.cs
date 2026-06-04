using Npgsql;
using Newtonsoft.Json;
using SlaeSolverApp.Models;
using System;
using System.Threading.Tasks;

namespace SlaeSolverApp.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        
        public DatabaseService()
        {
            _connectionString = "Host=localhost;Port=5432;Database=SlaeSolverDB;Username=postgres;Password=1810028788";
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();
            string sql = @"
                CREATE TABLE IF NOT EXISTS Iterations (
                    Id SERIAL PRIMARY KEY,
                    MatrixA TEXT NOT NULL,
                    VectorB TEXT NOT NULL,
                    IterationNumber INTEGER NOT NULL,
                    Solution TEXT NOT NULL,
                    Residual REAL NOT NULL,
                    Timestamp TEXT NOT NULL
                )";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }

        public async Task SaveIterationAsync(IterationData data)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            await conn.OpenAsync();
            string sql = @"
                INSERT INTO Iterations (MatrixA, VectorB, IterationNumber, Solution, Residual, Timestamp)
                VALUES (@a, @b, @num, @sol, @res, @time)";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@a", data.MatrixAJson);
            cmd.Parameters.AddWithValue("@b", data.VectorBJson);
            cmd.Parameters.AddWithValue("@num", data.IterationNumber);
            cmd.Parameters.AddWithValue("@sol", data.SolutionJson);
            cmd.Parameters.AddWithValue("@res", data.Residual);
            cmd.Parameters.AddWithValue("@time", DateTime.Now.ToString("o"));
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int> GetIterationsCountAsync(string matrixAJson, string vectorBJson)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            await conn.OpenAsync();
            string sql = "SELECT COUNT(*) FROM Iterations WHERE MatrixA = @a AND VectorB = @b";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@a", matrixAJson);
            cmd.Parameters.AddWithValue("@b", vectorBJson);
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }
    }
}