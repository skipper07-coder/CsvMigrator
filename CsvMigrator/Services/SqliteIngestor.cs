using System;
using System.Data.SQLite; 
using System.IO;
using System.Collections.Generic;
using CsvMigrator.Models;
using System.Linq;
namespace CsvMigrator.Services
{
    public class SqliteIngestor : IDisposable
    {
        private SQLiteConnection _conn;
        private string _file;
        public SqliteIngestor(string file = "migrator.db")
        {
            _file = file;
            var needCreate = !File.Exists(file);
            _conn = new SQLiteConnection($"Data Source={file}");
            _conn.Open();
            if (needCreate) CreateSchema();
        }


        private void CreateSchema()
        {
            var cmd = _conn.CreateCommand();
            cmd.CommandText = @"
CREATE TABLE tblPatient (Id INTEGER PRIMARY KEY AUTOINCREMENT, CsvId TEXT, FirstName TEXT, LastName TEXT, DateOfBirth TEXT, Email TEXT, Mobile TEXT);
CREATE TABLE tblInvoice (Id INTEGER PRIMARY KEY AUTOINCREMENT, PatientId INTEGER, InvoiceDate TEXT, Total DECIMAL);
CREATE TABLE tblInvoiceLine (Id INTEGER PRIMARY KEY AUTOINCREMENT, InvoiceId INTEGER, Description TEXT, Amount DECIMAL);
";
            cmd.ExecuteNonQuery();
        }


        public int InsertPatient(Patient p)
        {
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = "INSERT INTO tblPatient (CsvId, FirstName, LastName, DateOfBirth, Email, Mobile) VALUES (@c,@f,@l,@d,@e,@m); SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("@c", p.CsvId ?? string.Empty);
            cmd.Parameters.AddWithValue("@f", p.FirstName ?? string.Empty);
            cmd.Parameters.AddWithValue("@l", p.LastName ?? string.Empty);
            cmd.Parameters.AddWithValue("@d", p.DateOfBirth?.ToString("o") ?? string.Empty);
            cmd.Parameters.AddWithValue("@e", p.Email ?? string.Empty);
            cmd.Parameters.AddWithValue("@m", p.Mobile ?? string.Empty);
            var id = Convert.ToInt32(cmd.ExecuteScalar());
            return id;
        }


        public int InsertInvoice(int patientId, DateTime date, decimal total)
        {
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = "INSERT INTO tblInvoice (PatientId, InvoiceDate, Total) VALUES (@p,@d,@t); SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("@p", patientId);
            cmd.Parameters.AddWithValue("@d", date.ToString("o"));
            cmd.Parameters.AddWithValue("@t", total);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }


        public void InsertInvoiceLine(int invoiceId, string desc, decimal amount)
        {
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = "INSERT INTO tblInvoiceLine (InvoiceId, Description, Amount) VALUES (@i,@d,@a);";
            cmd.Parameters.AddWithValue("@i", invoiceId);
            cmd.Parameters.AddWithValue("@d", desc ?? string.Empty);
            cmd.Parameters.AddWithValue("@a", amount);
            cmd.ExecuteNonQuery();
        }


        public void Dispose()
        {
            _conn?.Close();
            _conn?.Dispose();
        }
    }
}