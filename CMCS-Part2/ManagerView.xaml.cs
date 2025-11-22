using System;
using System.Collections.Generic;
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

namespace CMCS_Part2
{
    public partial class ManagerView : Window
    {
        private readonly ClaimRepository _repo;

        public ManagerView(ClaimRepository repo)
        {
            InitializeComponent();
            _repo = repo;
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            DataGridClaims.ItemsSource = null;
            DataGridClaims.ItemsSource = _repo.GetAll().ToList();
        }

        private void Approve_Click(object sender, RoutedEventArgs e)
        {
            if (DataGridClaims.SelectedItem is Claim claim)
            {
                _repo.ApproveClaim(claim.ClaimID);
                RefreshGrid();
            }
            else
            {
                MessageBox.Show("Please select a claim first.");
            }
        }

        private void Reject_Click(object sender, RoutedEventArgs e)
        {
            if (DataGridClaims.SelectedItem is Claim claim)
            {
                _repo.RejectClaim(claim.ClaimID);
                RefreshGrid();
            }
            else
            {
                MessageBox.Show("Please select a claim first.");
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e) => RefreshGrid();

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
