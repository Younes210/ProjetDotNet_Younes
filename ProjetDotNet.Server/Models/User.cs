using ProjetDotNet.Server.Models;

namespace ProjetDotNet.Server.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        // Rôle de l'utilisateur (Client, Organisateur, Admin)
        public UserRole Role { get; set; } = UserRole.Client;
    }
}
