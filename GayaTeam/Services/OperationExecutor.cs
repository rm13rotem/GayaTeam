using GayaTeam.Services.Interfaces;
using System.Data;
using System.Text;

namespace GayaTeam.Services
{

    public class OperationExecutor : IOperationExecutor
    {
        public string Execute(string expression, string a, string b)
        {
            try
            {
                // "{A} + {B}", "3", "4" translates to "3 + 4"
                // the DataTable.Compute method can evaluate simple expressions

                if (expression.ToUpper().Contains("CONCAT"))
                {
                    return a + b;
                }

                var mathExpression = expression
                    .Replace("{A}", a)
                    .Replace("{B}", b);

                var dt = new DataTable();
                return dt.Compute(mathExpression, null).ToString(); // e.g. "7" for "3 + 4"
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message); // Log the exception as needed
                return string.Empty;
            }

        }
    }
}

