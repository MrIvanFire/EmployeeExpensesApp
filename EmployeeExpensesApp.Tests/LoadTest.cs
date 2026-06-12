using System;
using System.Collections.Generic;
using System.Diagnostics;
using Xunit;
using EmployeeExpensesApp;

namespace EmployeeExpensesApp.Tests
{
    public class LoadTest
    {

        [Fact]
        public void ThousandCalculations_MeasureTime()
        {
            var calc = new ExpenseCalculator();
            var random = new Random();

            List<double> times = new List<double>();
            int errors = 0;

            Stopwatch stopwatch = new Stopwatch();

            for (int i = 0; i < 1000; i++)
            {
                var req = new ExpenseCalculator.Request();
                req.days = random.Next(1, 60);
                req.daily = random.Next(300, 1500);
                req.travelThere = random.Next(0, 10000);
                req.travelBack = random.Next(0, 10000);
                req.extra = random.Next(0, 5000);

                req.live = new List<double>();
                for (int j = 0; j < req.days; j++)
                {
                    req.live.Add(random.Next(1000, 4000));
                }

                stopwatch.Start();

                try
                {
                    var result = calc.Calculate(req);
                    times.Add(stopwatch.Elapsed.TotalMilliseconds);
                }
                catch
                {
                    errors++;
                }

                stopwatch.Stop();
                stopwatch.Reset();
            }

            times.Sort();

            double min = times[0];
            double max = times[times.Count - 1];
            double avg = 0;
            foreach (var t in times)
            {
                avg += t;
            }
            avg = avg / times.Count;

            string report = $"=== НАГРУЗОЧНЫЙ ТЕСТ ===\n" +
                           $"Всего расчетов: 1000\n" +
                           $"Ошибок: {errors}\n" +
                           $"Мин. время: {min:F2} мс\n" +
                           $"Макс. время: {max:F2} мс\n" +
                           $"Среднее время: {avg:F2} мс\n";

            System.IO.File.WriteAllText("load_test_report.txt", report);

            Assert.Equal(0, errors);
        }
    }
}