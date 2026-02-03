namespace GayaTeam.Models.ViewModels
{
    public class CalculatorViewModel
    {
        public string FieldA { get; set; }
        public string FieldB { get; set; }
        public int SelectedOperationId { get; set; }

        public string Result { get; set; }

        public List<Operation> Operations { get; set; }

        public List<OperationExecution> LastThree { get; set; }
        public int MonthlyCount { get; set; }
    }
}
