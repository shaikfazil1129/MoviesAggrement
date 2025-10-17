namespace MoviesAggrement.Models
{
    public class Agreement
    {
        public int Id { get; set; }
        public string AgrNumber { get; set; }

        // Use enum for status
        public AgreementStatus Status { get; set; }

        public int AssignedTo { get; set; }
        public virtual User AssignedUser { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime? EndDate { get; set; }

        public string Comments { get; set; }
    }
}
