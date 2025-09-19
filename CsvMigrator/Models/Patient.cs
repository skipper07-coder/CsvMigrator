using System;


namespace CsvMigrator.Models
{
    public class Patient
    {
        public string CsvId { get; set; } 
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
       
    }
}