namespace hizmetkapınızda   .Models
{
    public class Role
    {
        public int RoleId { get; set; }           // Admin, Moderator, Müşteri, Usta ID
        public string RoleName { get; set; } = string.Empty;  // Rol adı

        // Bu rolün sahip olduğu kullanıcılar (bire çok ilişki)
        public ICollection<User>? Users { get; set; }
    }
}
