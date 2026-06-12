using System;
using System.Diagnostics;
using System.Windows;
using System.IO;
namespace EmployeeExpensesApp
{
    public partial class MenuWindow : Window
    {
        public MenuWindow()
        {
            InitializeComponent();
        }



        private void NewCalc_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }



        private void History_Click(object sender, RoutedEventArgs e)
        {
            string path = Path.Combine(Environment.CurrentDirectory, "history.txt");

            if (File.Exists(path))
            {
                Process.Start("notepad.exe", path);
            }
            else
            {
                MessageBox.Show("История пуста");
            }
        }



        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}