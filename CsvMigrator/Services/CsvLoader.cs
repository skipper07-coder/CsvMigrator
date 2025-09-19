using CsvHelper;
using CsvHelper.Configuration;
using CsvMigrator.Models;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Globalization;
using System.IO;
using System.Linq;


namespace CsvMigrator.Services
{
    public static class CsvLoader
    {
       
        public static List<dynamic> LoadCsv(string path)
        {
            using var reader = new StreamReader(path);
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                BadDataFound = null,
                MissingFieldFound = null,
                HeaderValidated = null,
                PrepareHeaderForMatch = args => args.Header.Trim(),
                IgnoreBlankLines = true
            };
            using var csv = new CsvReader(reader, config);
            var records = csv.GetRecords<dynamic>().ToList();
            return records.Cast<dynamic>().ToList();
        }


        public static List<Patient> LoadPatients(string path)
        {
            var list = new List<Patient>();
            using var reader = new StreamReader(path);
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                PrepareHeaderForMatch = args => args.Header.Trim(),
                IgnoreBlankLines = true
            };
            using var csv = new CsvReader(reader, config);
            csv.Read();
            csv.ReadHeader();
            while (csv.Read())
            {
                var p = new Patient();
                p.CsvId = csv.GetField("Id");   
                p.FirstName = csv.GetField("FirstName");
                p.LastName = csv.GetField("LastName");
                p.Email = csv.GetField("Email");
                p.Mobile = csv.GetField("MobileNumber");  
                if (DateTime.TryParse(csv.GetField("DOB"), out var dt))
                    p.DateOfBirth = dt;
                list.Add(p);
            }
            return list;
        }


        public static List<Treatment> LoadTreatments(string path)
        {
            var list = new List<Treatment>();
            using var reader = new StreamReader(path);
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                PrepareHeaderForMatch = args => args.Header.Trim(),
                IgnoreBlankLines = true
            };
            using var csv = new CsvReader(reader, config);
            csv.Read();
            csv.ReadHeader();

            // Now read rows
            while (csv.Read())
            {
                var t = new Treatment();
                t.CsvId = csv.GetField("Id");
                t.PatientCsvId = csv.GetField("PatientID");
                t.Description = csv.GetField("Description");

                if (DateTime.TryParse(csv.GetField("Date"), out var dtd))
                    t.TreatmentDate = dtd;

                if (decimal.TryParse(csv.GetField("Price"), out var price))
                    t.Cost = price;   

                list.Add(t);
            }
            return list;
        }
    }
}
