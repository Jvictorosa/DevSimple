using System.Text.Json.Serialization;

namespace DevSimple.Entities
{
    public class User : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Role { get; set; } // "Developer" ou "Manager"

        [JsonIgnore]
        public byte[] PasswordHash { get; set; } = new byte[0];

        [JsonIgnore]
        public byte[] PasswordSalt { get; set; } = new byte[0];
    }
}