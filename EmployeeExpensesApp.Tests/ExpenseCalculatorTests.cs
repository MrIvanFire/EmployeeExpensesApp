using System;
using System.Collections.Generic;
using Xunit;
using EmployeeExpensesApp;

namespace EmployeeExpensesApp.Tests
{
    public class ExpenseCalculatorTests
    {

        private readonly ExpenseCalculator _calc;



        public ExpenseCalculatorTests()
        {
            _calc = new ExpenseCalculator();
        }



        [Fact]
        public void Calculate_ValidRequest_ReturnsCorrectTotal()
        {
            var req = new ExpenseCalculator.Request();
            req.days = 5;
            req.daily = 700;
            req.travelThere = 1500;
            req.travelBack = 1500;
            req.extra = 800;
            req.live = new List<double> { 2300, 2600, 2200, 2400, 2500 };

            var result = _calc.Calculate(req);

            Assert.Equal(19200, result.grandTotal);
        }



        [Fact]
        public void Calculate_AccommodationExceedsLimit_LimitsTo2500()
        {
            var req = new ExpenseCalculator.Request();
            req.days = 1;
            req.daily = 700;
            req.travelThere = 0;
            req.travelBack = 0;
            req.extra = 0;
            req.live = new List<double> { 3400 };

            var result = _calc.Calculate(req);

            Assert.Equal(2500, result.totalLive);
        }



        [Fact]
        public void Calculate_TripLongerThan30Days_Applies20PercentDiscount()
        {
            var req = new ExpenseCalculator.Request();
            req.days = 31;
            req.daily = 1000;
            req.travelThere = 0;
            req.travelBack = 0;
            req.extra = 0;
            req.live = new List<double>(new double[31]);

            var result = _calc.Calculate(req);

            Assert.Equal(30800, result.totalDays);
        }



        [Fact]
        public void Calculate_NullRequest_ThrowsException()
        {
            Exception ex = Assert.Throws<Exception>(() => _calc.Calculate(null));
            Assert.Equal("Ошибка: данные не переданы", ex.Message);
        }



        [Fact]
        public void ValidateRequest_DaysZero_ReturnsFalse()
        {
            var req = new ExpenseCalculator.Request();
            req.days = 0;
            req.daily = 700;
            req.travelThere = 1500;
            req.travelBack = 1500;
            req.extra = 800;
            req.live = new List<double>();

            bool result = _calc.Validate(req);

            Assert.False(result);
        }



        [Fact]
        public void ValidateRequest_DaysNegative_ReturnsFalse()
        {
            var req = new ExpenseCalculator.Request();
            req.days = -5;
            req.daily = 700;
            req.travelThere = 1500;
            req.travelBack = 1500;
            req.extra = 800;
            req.live = new List<double>();

            bool result = _calc.Validate(req);

            Assert.False(result);
        }



        [Fact]
        public void ValidateRequest_NegativeDailyAllowance_ReturnsFalse()
        {
            var req = new ExpenseCalculator.Request();
            req.days = 5;
            req.daily = -100;
            req.travelThere = 1500;
            req.travelBack = 1500;
            req.extra = 800;
            req.live = new List<double>();

            bool result = _calc.Validate(req);

            Assert.False(result);
        }



        [Fact]
        public void ValidateRequest_MismatchedAccommodationCount_ReturnsFalse()
        {
            var req = new ExpenseCalculator.Request();
            req.days = 5;
            req.daily = 700;
            req.travelThere = 1500;
            req.travelBack = 1500;
            req.extra = 800;
            req.live = new List<double> { 2300, 2600, 2200 };

            bool result = _calc.Validate(req);

            Assert.False(result);
        }
    }
}