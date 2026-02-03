using GayaTeam.Models;

namespace GayaTeam.Data
{
    public static class SeedData
    {
        public static void Seed(GayaDbContext context)
        {
            if (context.Operations.Any()) return;

            context.Operations.AddRange(
                new Operation
                {
                    Code = "ADD",
                    DisplayName = "Addition",
                    Expression = "{A} + {B}"
                },
                new Operation
                {
                    Code = "SUB",
                    DisplayName = "Subtraction",
                    Expression = "{A} - {B}"
                },
                new Operation
                {
                    Code = "MUL",
                    DisplayName = "Multiplication",
                    Expression = "{A} * {B}"
                },
                new Operation
                {
                    Code = "CONCAT",
                    DisplayName = "Concatenate Strings",
                    Expression = "CONCAT({A},{B})"
                },
                new Operation
                {
                    Code = "LEN_SUM",
                    DisplayName = "Sum of Lengths",
                    Expression = "LEN({A}) + LEN({B})"
                }
            );

            context.SaveChanges();
        }
    }
}
