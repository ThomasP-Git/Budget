using System;
using System.Collections.Generic;
using SQLite;
using Budget.Models;

namespace Budget.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _db;

        private async Task Init()
        {
            if (_db != null) return;

            var chemin = Path.Combine(FileSystem.AppDataDirectory, "budget.db3");
            _db = new SQLiteAsyncConnection (chemin);
            await _db.CreateTableAsync<Depense> ();
        }

        public async Task<List<Depense>> GetAll()
        {
            await Init();
            return await _db!.Table<Depense>()
                .OrderByDescending(d => d.Date)
                .ToListAsync();
        }

        public async Task Save(Depense d)
        {
            await Init();
            if (d.Id != 0) await _db!.UpdateAsync(d);
            else await _db!.InsertAsync(d);
        }

        public async Task Delete(Depense d)
        {
            await Init();
            await _db!.DeleteAsync(d);
        }
    }
}
