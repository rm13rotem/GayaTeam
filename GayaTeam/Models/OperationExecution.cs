namespace GayaTeam.Models
{
    public class OperationExecution
    {
        public int Id { get; set; }
        public int OperationId { get; set; }
        public Operation Operation { get; set; }

        public string FieldA { get; set; }
        public string FieldB { get; set; }
        public string Result { get; set; }

        public DateTime ExecutedAt { get; set; }
    }
}
