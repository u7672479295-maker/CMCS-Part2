using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using CMCS_Part2.Models;
using Microsoft.Win32;

namespace CMCS_Part2
{
    public partial class LecturerView : Window
    {
        private readonly ClaimRepository _repo;
        private int _nextClaimId = 1;
        private string _selectedFilePath = string.Empty;
        private readonly Lecturer _lecturer;

        public LecturerView(ClaimRepository repo)
        {
            InitializeComponent();
            _repo = repo;
            // For prototype: mock lecturer
            _lecturer = new Lecturer { LecturerID = 1, Name = "John Doe", HourlyRate = 300m };
            HourlyRateBox.Text = _lecturer.HourlyRate.ToString("F2");
            UpdateSummary();
        }

        private void UploadFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new()
            {
                Filter = "Documents (*.pdf;*.docx;*.xlsx)|*.pdf;*.docx;*.xlsx"
            };
            if (ofd.ShowDialog() == true)
            {
                _selectedFilePath = ofd.FileName;
                SelectedFileText.Text = Path.GetFileName(_selectedFilePath);
            }
        }

        private void SubmitClaim_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(HoursWorkedBox.Text))
                {
                    FeedbackText.Text = "Please enter hours worked.";
                    return;
                }

                if (!decimal.TryParse(HoursWorkedBox.Text, out decimal hours) || hours <= 0)
                {
                    FeedbackText.Text = "Please enter a valid number of hours.";
                    return;
                }

                var claim = new Claim
                {
                    ClaimID = _nextClaimId++,
                    LecturerID = _lecturer.LecturerID,
                    HoursWorked = hours,
                    HourlyRate = _lecturer.HourlyRate,
                    Notes = NotesBox.Text,
                    DocumentPath = _selectedFilePath,
                    Status = "Pending",
                    ClaimDate = DateTime.Now
                };

                _repo.AddClaim(claim);
                FeedbackText.Text = "Claim submitted successfully!";
                HoursWorkedBox.Clear();
                NotesBox.Clear();
                SelectedFileText.Text = "No file selected";
                _selectedFilePath = string.Empty;
                UpdateSummary();
            }
            catch (Exception ex)
            {
                FeedbackText.Text = "Error: " + ex.Message;
            }
        }

        private void UpdateSummary()
        {
            var all = _repo.GetAll();
            SummaryText.Text = $"Total claims: {all.Count()}\nPending: {all.Count(c => c.Status == \"Pending\")}\nApproved: {all.Count(c => c.Status == \"Approved\")}";
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
