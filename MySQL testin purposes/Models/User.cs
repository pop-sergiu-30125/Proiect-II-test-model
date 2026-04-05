namespace MySQL_testin_purposes.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;

        // Foreign Key
        public int FacultyId { get; set; }
        
        // Navigation property
        public Faculty? Faculty { get; set; }
    }
}
