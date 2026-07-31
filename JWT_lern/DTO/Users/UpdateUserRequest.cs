namespace JWT_lern.DTO.Users
{
    public class UpdateUserRequest
    {
        public string Id { get; set; }
        public string NewUserName { get; set; }
        public string NewEmail { get; set; }
        public string NewPassword { get; set; }
        public string setRole { get; set; }
    }
}
