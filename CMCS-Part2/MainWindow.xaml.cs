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
using System.Windows.Navigation;
using System.Windows.Shapes;
using CMCS_Part2.Models;

namespace CMCS_Part2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ClaimRepository _repo;

        public MainWindow()
        {
            InitializeComponent();
            _repo = new ClaimRepository();
        }

        private void LecturerButton_Click(object sender, RoutedEventArgs e)
        {
            LecturerView lecturerView = new LecturerView(_repo);
            lecturerView.Show();
            this.Close();
        }

        private void ManagerButton_Click(object sender, RoutedEventArgs e)
        {
            ManagerView managerView = new ManagerView(_repo);
            managerView.Show();
            this.Close();
        }
    }
}