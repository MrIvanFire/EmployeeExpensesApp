using System;
using System.IO;

namespace EmployeeExpensesApp
{
    public class HistoryRepos
    {
        public void SaveToFile(string data)
        {
            File.AppendAllText("history.txt", data);
        }

        public string ReadFromFile()
        {
            if (File.Exists("history.txt"))
            {
                return File.ReadAllText("history.txt");
            }
            return "";
        }

        public void ClearHistory()
        {
            if (File.Exists("history.txt"))
            {
                File.Delete("history.txt");
            }
        }
    }
}