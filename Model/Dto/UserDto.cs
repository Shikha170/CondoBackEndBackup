namespace CondoClaims.Model.Dto
{
    public class UserDto
    {
        public string Username { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }

        public string? Key { get; set; }
        public RoleType Role { get; set; }
    }
}
