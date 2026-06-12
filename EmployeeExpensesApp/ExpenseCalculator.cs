using System;
using System.Collections.Generic;

namespace EmployeeExpensesApp
{
    public class ExpenseCalculator
    {

        public class Request
        {
            public int days;
            public double daily;
            public double travelThere;
            public double travelBack;
            public double extra;
            public List<double> live;
        }



        public class Result
        {
            public double totalDays;
            public double totalTravel;
            public double totalLive;
            public double totalExtra;
            public double grandTotal;
            public string details;
        }



        public Result Calculate(Request req)
        {
            if (req == null)
            {
                throw new Exception("Ошибка: данные не переданы");
            }

            if (req.days <= 0)
            {
                throw new Exception("Количество дней должно быть больше 0");
            }

            if (req.daily < 0)
            {
                throw new Exception("Суточные не могут быть отрицательными");
            }

            if (req.travelThere < 0 || req.travelBack < 0)
            {
                throw new Exception("Стоимость проезда не может быть отрицательной");
            }

            if (req.extra < 0)
            {
                throw new Exception("Дополнительные расходы не могут быть отрицательными");
            }

            if (req.live == null || req.live.Count != req.days)
            {
                throw new Exception("Количество дней и расходов на проживание не совпадает");
            }

            // суточные
            double totalDays;
            if (req.days > 30)
            {
                totalDays = (30 * req.daily) + ((req.days - 30) * req.daily * 0.8);
            }
            else
            {
                totalDays = req.days * req.daily;
            }

            // проезд
            double totalTravel = req.travelThere + req.travelBack;

            // проживание (не больше 2500 за день)
            double totalLive = 0;
            foreach (var cost in req.live)
            {
                if (cost > 2500)
                {
                    totalLive += 2500;
                }
                else
                {
                    totalLive += cost;
                }
            }

            double grandTotal = totalDays + totalTravel + totalLive + req.extra;

            string details = $"Суточные ({req.days} дн.): {totalDays} руб.\n" +
                           $"Проезд: {totalTravel} руб.\n" +
                           $"Проживание (до 2500/день): {totalLive} руб.\n" +
                           $"Доп. расходы: {req.extra} руб.\n" +
                           $"ИТОГО: {grandTotal} руб.";

            return new Result
            {
                totalDays = totalDays,
                totalTravel = totalTravel,
                totalLive = totalLive,
                totalExtra = req.extra,
                grandTotal = grandTotal,
                details = details
            };
        }



        public bool Validate(Request req)
        {
            if (req == null) return false;
            if (req.days <= 0) return false;
            if (req.daily < 0) return false;
            if (req.travelThere < 0 || req.travelBack < 0) return false;
            if (req.extra < 0) return false;
            if (req.live == null || req.live.Count != req.days) return false;

            return true;
        }
    }
}