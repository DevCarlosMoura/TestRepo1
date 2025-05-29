using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SQLite;
using TestChat.Models;

namespace TestChat.Helpers
{
    public class SQLiteDatabaseHelpers
    {

        readonly SQLiteAsyncConnection _connection;

        public SQLiteDatabaseHelpers(string path)
        {
            _connection = new SQLiteAsyncConnection(path);
            _connection.CreateTableAsync<animal>().Wait();
            _connection.CreateTableAsync<clientes>().Wait();
            _connection.CreateTableAsync<especies>().Wait();
        }

        public Task<int> Insert(Animal p)
        {
            return _connection.InsertAsync(p);
        }

        public Task<int> Insert(cliente p)
        {
            return _connection.InsertAsync(p);
        }

        public Task<int> Insert(especie p)
        {
            return _connection.InsertAsync(p);
        }

        public Task<int> Update(Animal p)
        {
            return _connection.UpdateAsync(p);
        }

        public Task<int>Update(cliente p)
        {
            return _connection.UpdateAsync(p);
        }

        public Task<int> Update(especie p)
        {
            return _connection.UpdateAsync(p);
        }

        public Task<int> Delete(int p)
        {
            string sql = "DELETE FROM Animal WHERE aniId=?";
            return _connection.ExecuteAsync(sql, p);
        }

        public Task<int> DeleteCliente(int p)
        {
            string sql = "DELETE FROM Cliente WHERE cliId=?";
            return _connection.ExecuteAsync(sql, p);
        }

        public Task<int> DeleteEspecie(int p)
        {
            string sql = "DELETE FROM Especie WHERE espId=?";
            return _connection.ExecuteAsync(sql, p);
        }

        public Task<List<Animal>> GetAll()
        {
            return _connection.Table<Animal>().ToListAsync();

        }

        public Task<List<cliente>> GetAllclientes()
        {
            return _connection.Table<cliente>().ToListAsync();
        }

        public Task<List<especies>> GetAllespecie()
        {
            return _connection.Table<especies>().ToListAsync();
        }

        public Task<List<Animal>> Search(string p)
        {
            string sql = "SELECT * FROM Animal WHERE aniNome LIKE ?";
            return _connection.QueryAsync<Animal>(sql, "%" + p + "%");
        }

        public Task<List<cliente>> SearchCliente(string p)
        {
            string sql = "SELECT * FROM Cliente WHERE cliNome LIKE ?";
            return _connection.QueryAsync<cliente>(sql, "%" + p + "%");
        }

        public Task<List<especie>> Searchespecie(string p)
        {
            string sql = "SELECT * FROM Especie WHERE espNome LIKE ?";
            return _connection.QueryAsync<especies>(sql, "%" + p + "%");
        }

    }
}