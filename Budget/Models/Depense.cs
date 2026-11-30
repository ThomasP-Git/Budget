using System;
using System.Collections.Generic;
using SQLite;


namespace Budget.Models
{
    public class Depense
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public decimal Montant { get; set; }
        public string Categorie { get; set; } = "";
        public string Note { get; set; } = "";
        public DateTime Date { get; set; } = DateTime.Now;
    }
}
