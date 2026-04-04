namespace StudentApi.Models
{
    public class Parent
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Relation { get; set; }

        // FK
        public int StudentId { get; set; }
        public Student Student { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

}
