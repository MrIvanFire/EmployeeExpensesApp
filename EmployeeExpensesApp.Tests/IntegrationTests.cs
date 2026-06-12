using System;
using System.Collections.Generic;
using System.IO;
using Xunit;
using EmployeeExpensesApp;

namespace EmployeeExpensesApp.Tests
{
    public class IntegrationTests
    {

        private readonly ExpenseCalculator _calc;
        private readonly HistoryRepos _repo;



        public IntegrationTests()
        {
            _calc = new ExpenseCalculator();
            _repo = new HistoryRepos();

            _repo.ClearHistory();
        }



        [Fact]
        public void Calculator_Plus_Repository_SaveToFile()
        {
            var req = new ExpenseCalculator.Request();
            req.days = 5;
            req.daily = 700;
            req.travelThere = 1500;
            req.travelBack = 1500;
            req.extra = 800;
            req.live = new List<double> { 2300, 2600, 2200, 2400, 2500 };

            var result = _calc.Calculate(req);
            _repo.SaveToFile($"Тест: {result.grandTotal}\n");

            string content = _repo.ReadFromFile();
            Assert.Contains("19200", content);
        }



        [Fact]
        public void Repository_ReadWrite_WorkCorrectly()
        {
            _repo.SaveToFile("Тестовая строка\n");
            string content = _repo.ReadFromFile();
            Assert.Contains("Тестовая строка", content);
        }



        [Fact]
        public void FullScenario_Input_Calculation_Save_Read()
        {
            var req = new ExpenseCalculator.Request();
            req.days = 3;
            req.daily = 500;
            req.travelThere = 1000;
            req.travelBack = 1000;
            req.extra = 300;
            req.live = new List<double> { 2000, 2000, 2000 };

            var result = _calc.Calculate(req);
            string record = $"Дней: {req.days}, Итого: {result.grandTotal}\n";
            _repo.SaveToFile(record);
            string content = _repo.ReadFromFile();
             
            Assert.Contains("Дней: 3", content);
            Assert.Contains("9800", content);
        }
    }
}