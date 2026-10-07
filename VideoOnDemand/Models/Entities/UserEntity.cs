namespace VideoOnDemand.Models.Entities
{
    public class UserEntity
    {
        public int Id { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash {  get; set; } = string.Empty;
    }
}
