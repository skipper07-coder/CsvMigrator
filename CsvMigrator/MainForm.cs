using CsvMigrator.Helpers;
using CsvMigrator.Models;
using CsvMigrator.Services;
using CsvMigrator.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;


namespace CsvMigrator
{
    public partial class MainForm : Form
    {
        private List<Patient> _patients = new List<Patient>();
        private List<Treatment> _treatments = new List<Treatment>();
        private Dictionary<string, ValidationResult> _patientValidation = new Dictionary<string, ValidationResult>();
        private Dictionary<string, ValidationResult> _treatmentValidation = new Dictionary<string, ValidationResult>();


        public MainForm()
        {
            InitializeComponent();
            
        }


        private void btnLoadPatients_Click(object sender, EventArgs e)
        {
            var ofd = new OpenFileDialog { Filter = "CSV files|*.csv" };
            if (ofd.ShowDialog() != DialogResult.OK) return;
            _patients = CsvLoader.LoadPatients(ofd.FileName);
            dgvPatients.DataSource = _patients.Select(p => new { p.CsvId, p.FirstName, p.LastName, DateOfBirth = p.DateOfBirth?.ToString("yyyy-MM-dd"), p.Email, p.Mobile }).ToList();
        }


        private void btnLoadTreatments_Click(object sender, EventArgs e)
        {
            var ofd = new OpenFileDialog { Filter = "CSV files|*.csv" };
            if (ofd.ShowDialog() != DialogResult.OK) return;
            _treatments = CsvLoader.LoadTreatments(ofd.FileName);
            dgvTreatments.DataSource = _treatments.Select(t => new { t.CsvId, t.PatientCsvId, TreatmentDate = t.TreatmentDate?.ToString("yyyy-MM-dd"), t.Description, t.Cost }).ToList();
        }


        private void btnValidate_Click(object sender, EventArgs e)
        {
            _patientValidation.Clear();
            _treatmentValidation.Clear();
            var patientIdSet = _patients.Select(p => p.CsvId).ToHashSet();
            foreach (var p in _patients)
            {
                Validator.TryAutoFixPatient(p);
                var vr = Validator.ValidatePatient(p);
                _patientValidation[p.CsvId ?? Guid.NewGuid().ToString()] = vr;
            }
            foreach (var t in _treatments)
            {
                var vr = Validator.ValidateTreatment(t, id => patientIdSet.Contains(id));
                _treatmentValidation[t.CsvId ?? Guid.NewGuid().ToString()] = vr;
            }
            // Show counts
            var invalidPatients = _patientValidation.Values.Count(v => !v.IsValid);
            var invalidTreat = _treatmentValidation.Values.Count(v => !v.IsValid);
            UiHelpers.ShowInfo($"Validation complete. Invalid patients: {invalidPatients}, invalid treatments: {invalidTreat}");


            
        }


        private void btnExportInvalid_Click(object sender, EventArgs e)
        {
            // Export invalid patients and treatments to CSV for external correction
            var invalidPatients = _patients.Where(p => _patientValidation.TryGetValue(p.CsvId, out var vr) && !vr.IsValid).ToList();
            var invalidTreatments = _treatments.Where(t => _treatmentValidation.TryGetValue(t.CsvId, out var vr) && !vr.IsValid).ToList();
            var sfd = new SaveFileDialog { Filter = "CSV files|*.csv", FileName = "invalid_rows_export.csv" };
            if (sfd.ShowDialog() != DialogResult.OK) return;
            using var sw = new System.IO.StreamWriter(sfd.FileName);
            sw.WriteLine("Type, CsvId, Errors, RawData");
            foreach (var p in invalidPatients)
            {
                var errs = string.Join(";", _patientValidation[p.CsvId].Errors);
                sw.WriteLine($"Patient,{p.CsvId},\"{errs}\",\"{p.FirstName} {p.LastName}\"");
            }
            foreach (var t in invalidTreatments)
            {
                var errs = string.Join(";", _treatmentValidation[t.CsvId].Errors);
                sw.WriteLine($"Treatment,{t.CsvId},\"{errs}\",\"{t.Description}\"");
            }
            UiHelpers.ShowInfo("Invalid rows exported.");
        }


        private void btnIngest_Click(object sender, EventArgs e)
        {
            
            var validPatients = _patients.Where(p => _patientValidation.TryGetValue(p.CsvId, out var vr) && vr.IsValid).ToList();
            var validTreatments = _treatments.Where(t => _treatmentValidation.TryGetValue(t.CsvId, out var vr) && vr.IsValid).ToList();


            using var ingestor = new SqliteIngestor();
          
            var map = new Dictionary<string, int>();
            foreach (var p in validPatients)
            {
                var newId = ingestor.InsertPatient(p);
                map[p.CsvId] = newId;
            }


            // Build invoices
            var invoiceCandidates = InvoiceBuilder.BuildInvoices(validTreatments);
            int invoicesCreated = 0, linesCreated = 0;
            foreach (var ic in invoiceCandidates)
            {
                if (!map.TryGetValue(ic.PatientCsvId, out var patientId)) continue; // skip if patient not ingested
                var total = InvoiceBuilder.TotalFor(ic);
                var invId = ingestor.InsertInvoice(patientId, ic.Date, total);
                invoicesCreated++;
                foreach (var t in ic.Treatments)
                {
                    ingestor.InsertInvoiceLine(invId, t.Description, t.Cost ?? 0m);
                    linesCreated++;
                }
            }


            UiHelpers.ShowInfo($"Ingestion complete. Patients inserted: {map.Count}, Invoices: {invoicesCreated}, Lines: {linesCreated}");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}