namespace CMCS.Models
{
    public class Coordinator
    {
        public int CoordinatorID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; } = "Coordinator";
    }
}
