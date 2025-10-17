namespace MoviesAggrement.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // Store role id and navigation property
        public int RoleId { get; set; }
        public virtual Role Role { get; set; }

        public virtual ICollection<Agreement> Agreements { get; set; }
    }
}
