namespace CMCS.Models
{
    public class Approver
    {
        public int ApproverID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; } = "Approver";
    }
}
