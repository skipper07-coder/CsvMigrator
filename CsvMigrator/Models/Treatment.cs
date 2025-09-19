using System;


namespace CsvMigrator.Models
{
    public class Treatment
    {
        public string CsvId { get; set; }
        public string PatientCsvId { get; set; } 
        public DateTime? TreatmentDate { get; set; }
        public string Description { get; set; }
        public decimal? Cost { get; set; }
       
    }
}