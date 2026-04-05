using System.Collections.Generic;

namespace MySQL_testin_purposes.Models
{
    public class Faculty
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        
        // Navigation property for Users // @ManytoOne relation
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
