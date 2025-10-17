namespace MoviesAggrement.Models
{
    public class Role
    {
        public int Id { get; set; }

        // Use enum here or keep string name? 
        // I suggest keeping string for easier DB management (optional)
        public string Name { get; set; }

        public virtual ICollection<User> Users { get; set; }
    }
}