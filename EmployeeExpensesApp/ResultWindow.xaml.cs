using System;
using System.Windows;

namespace EmployeeExpensesApp
{
    public partial class ResultWindow : Window
    {

        public ResultWindow(string details, double total)
        {
            InitializeComponent();
            txtResult.Text = details;
        }



        private void NewCalc_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }



        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}