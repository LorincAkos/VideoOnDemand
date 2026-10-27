using Domain.Enums;

namespace Domain.Entities
{
    public class UserEntity
    {
        public int Id { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string NormalizedEmail { get; set; } = string.Empty;
        public string PasswordHash {  get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.User;

    }
}
