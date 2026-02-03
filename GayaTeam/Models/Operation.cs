namespace GayaTeam.Models
{
    public class Operation
    {
        public int Id { get; set; }
        public string Code { get; set; }   // ADD, SUB, CONCAT
        public string DisplayName { get; set; }
        public string Expression { get; set; }
        // לדוגמה: "{A} + {B}"

    }
}
