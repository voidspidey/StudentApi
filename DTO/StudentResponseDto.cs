namespace StudentApi.DTO
{
    public class StudentResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        public StandardDto Standard { get; set; }
        public List<ParentResponseDto> Parents { get; set; }
    }
}
