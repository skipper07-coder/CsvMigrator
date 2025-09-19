using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using CsvMigrator.Models;


namespace CsvMigrator.Services
{
    public class ValidationResult
    {
        public bool IsValid { get; set; } = true;
        public List<string> Errors { get; } = new List<string>();
        public void AddError(string e) { IsValid = false; Errors.Add(e); }
    }


    public static class Validator
    {
        static Regex emailRx = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        static Regex mobileRx = new Regex(@"^[0-9 +()-]{5,20}$");


        public static ValidationResult ValidatePatient(Patient p)
        {
            var r = new ValidationResult();
            if (string.IsNullOrWhiteSpace(p.FirstName) && string.IsNullOrWhiteSpace(p.LastName))
                r.AddError("FirstName or LastName is required");
            if (p.DateOfBirth == null)
                r.AddError("DateOfBirth missing or invalid");
            if (!string.IsNullOrWhiteSpace(p.Email) && !emailRx.IsMatch(p.Email))
                r.AddError("Email format invalid");
            if (!string.IsNullOrWhiteSpace(p.Mobile) && !mobileRx.IsMatch(p.Mobile))
                r.AddError("Mobile format invalid");
            return r;
        }


        public static ValidationResult ValidateTreatment(Treatment t, Func<string, bool> patientExists)
        {
            var r = new ValidationResult();
            if (string.IsNullOrWhiteSpace(t.PatientCsvId)) r.AddError("PatientCsvId missing");
            else if (!patientExists(t.PatientCsvId)) r.AddError("Referenced patient not found");
            if (t.TreatmentDate == null) r.AddError("TreatmentDate missing or invalid");
            if (t.Cost == null) r.AddError("Cost missing or invalid");
            return r;
        }


       
        public static void TryAutoFixPatient(Patient p)
        {
            if (!string.IsNullOrEmpty(p.Email)) p.Email = p.Email.Trim();
            if (!string.IsNullOrEmpty(p.FirstName)) p.FirstName = p.FirstName.Trim();
            if (!string.IsNullOrEmpty(p.LastName)) p.LastName = p.LastName.Trim();
            if (!string.IsNullOrEmpty(p.Mobile)) p.Mobile = p.Mobile.Trim();
            
        }
    }
}