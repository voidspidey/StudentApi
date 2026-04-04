namespace StudentApi.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        // FK
        public int StandardId { get; set; }
        public Standard Standard { get; set; }

        public List<Parent> Parents { get; set; } = new List<Parent>();

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
