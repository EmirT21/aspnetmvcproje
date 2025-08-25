using System;
using System.Collections.Generic;

namespace hizmetkapınızda.Models
{
    public class User
    {
        public int UserId { get; set; }

        // Role ilişkisi
        public int RoleId { get; set; }
        public Role? Role { get; set; }  // Navigation property

        // Step 1: Ad Soyad, Telefon, Email
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // Şifre hash
        public string PasswordHash { get; set; } = string.Empty;

        // Opsiyonel bilgiler
        public string TCIdentity { get; set; } = string.Empty;  // TCNo yerine controller ile uyumlu
        public DateTime? BirthDate { get; set; }
        public string Address { get; set; } = string.Empty;
        public string? City { get; set; }
        public string? District { get; set; }

        // Kullanıcı avatarı
        public string? AvatarUrl { get; set; }  // controller ile uyumlu

        // Kayıt sırasında seçilen elektrik kategorileri
        public string? Category { get; set; }  // Çoklu seçim için CSV olarak kaydedilecek

        // Kullanıcı bakiyesi
        public decimal Balance { get; set; } = 300; // Usta default

        // Email doğrulama durumu
        public bool EmailVerified { get; set; } = false;

        // Silinmiş mi, silme talebi
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeleteRequestedAt { get; set; }

        // Kayıt ve güncelleme tarihleri
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
