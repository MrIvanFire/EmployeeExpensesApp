using System;
using System.Collections.Generic;
using System.Windows;

namespace EmployeeExpensesApp
{
    public partial class MainWindow : Window
    {

        private List<double> liveList = new List<double>();
        private ExpenseCalculator calc = new ExpenseCalculator();
        private HistoryRepos repo = new HistoryRepos();



        public MainWindow()
        {
            InitializeComponent();
        }



        private void AddLive_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLive.Text))
            {
                MessageBox.Show("Введите сумму проживания");
                return;
            }

            if (!double.TryParse(txtLive.Text, out double value) || value < 0)
            {
                MessageBox.Show("Введите корректную сумму");
                return;
            }

            liveList.Add(value);
            listLive.Items.Add(value + " руб.");
            txtLive.Text = "";
        }



        private void RemoveLive_Click(object sender, RoutedEventArgs e)
        {
            if (listLive.SelectedIndex >= 0)
            {
                int index = listLive.SelectedIndex;
                liveList.RemoveAt(index);
                listLive.Items.RemoveAt(index);
            }
            else
            {
                MessageBox.Show("Выберите элемент для удаления");
            }
        }



        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            // дни
            if (string.IsNullOrWhiteSpace(txtDays.Text))
            {
                MessageBox.Show("Введите количество дней");
                return;
            }

            if (!int.TryParse(txtDays.Text, out int days) || days <= 0)
            {
                MessageBox.Show("Количество дней должно быть больше 0");
                return;
            }

            // суточные
            if (string.IsNullOrWhiteSpace(txtDaily.Text))
            {
                MessageBox.Show("Введите суточные");
                return;
            }

            if (!double.TryParse(txtDaily.Text, out double daily) || daily < 0)
            {
                MessageBox.Show("Введите корректные суточные");
                return;
            }

            // проезд туда
            if (string.IsNullOrWhiteSpace(txtThere.Text))
            {
                MessageBox.Show("Введите стоимость проезда туда");
                return;
            }

            if (!double.TryParse(txtThere.Text, out double there) || there < 0)
            {
                MessageBox.Show("Введите корректную сумму");
                return;
            }

            // проезд обратно
            if (string.IsNullOrWhiteSpace(txtBack.Text))
            {
                MessageBox.Show("Введите стоимость проезда обратно");
                return;
            }

            if (!double.TryParse(txtBack.Text, out double back) || back < 0)
            {
                MessageBox.Show("Введите корректную сумму");
                return;
            }

            // доп расходы
            if (string.IsNullOrWhiteSpace(txtExtra.Text))
            {
                MessageBox.Show("Введите дополнительные расходы");
                return;
            }

            if (!double.TryParse(txtExtra.Text, out double extra) || extra < 0)
            {
                MessageBox.Show("Введите корректные доп расходы");
                return;
            }

            // проверка проживания
            if (liveList.Count != days)
            {
                MessageBox.Show($"Введите расходы на проживание для каждого из {days} дней");
                return;
            }

            // создаем запрос
            ExpenseCalculator.Request req = new ExpenseCalculator.Request();
            req.days = days;
            req.daily = daily;
            req.travelThere = there;
            req.travelBack = back;
            req.extra = extra;
            req.live = new List<double>(liveList);

            // валидация
            if (!calc.Validate(req))
            {
                MessageBox.Show("Ошибка валидации данных");
                return;
            }

            // расчет
            ExpenseCalculator.Result res = calc.Calculate(req);

            // сохранение через Repos
            string history = $"Дата: {DateTime.Now}\n" +
                           $"Дней: {days}\n" +
                           $"Суточные: {daily} руб/день\n" +
                           $"{res.details}\n" +
                           $"----------------------------------------\n";

            repo.SaveToFile(history);

            ResultWindow win = new ResultWindow(res.details, res.grandTotal);
            win.Show();
            this.Close();
        }
    }
}