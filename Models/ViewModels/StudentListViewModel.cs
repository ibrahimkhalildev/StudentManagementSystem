namespace StudentManagementSystem.Models.ViewModels
{
    public class StudentListViewModel
    {
        public required IEnumerable<Student> Students { get; set; }
        public int TotalCount { get; set; }
        public int AdultCount { get; set; }
        public required string Search { get; set; }
    }
}
