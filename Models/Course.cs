namespace AspNetCore_CRUD_Migration.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string WorkTime { get; set; } = string.Empty;
        public string Student { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
