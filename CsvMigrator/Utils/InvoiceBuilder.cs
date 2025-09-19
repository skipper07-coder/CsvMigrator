using System;
using System.Collections.Generic;
using System.Linq;
using CsvMigrator.Models;


namespace CsvMigrator.Utils
{
    public static class InvoiceBuilder
    {
        
        public class InvoiceCandidate
        {
            public string PatientCsvId { get; set; }
            public DateTime Date { get; set; }
            public List<Treatment> Treatments { get; set; } = new List<Treatment>();
        }


        public static List<InvoiceCandidate> BuildInvoices(List<Treatment> treatments)
        {
            var groups = treatments
            .Where(t => t.PatientCsvId != null && t.TreatmentDate != null)
            .GroupBy(t => new { t.PatientCsvId, Date = t.TreatmentDate.Value.Date })
            .Select(g => new InvoiceCandidate { PatientCsvId = g.Key.PatientCsvId, Date = g.Key.Date, Treatments = g.ToList() })
            .ToList();
            return groups;
        }


        public static decimal TotalFor(InvoiceCandidate ic)
        {
            return ic.Treatments.Sum(t => t.Cost ?? 0m);
        }
    }
}