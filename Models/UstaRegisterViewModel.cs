using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HizmetKapinizda.Models
{
    public class UstaRegisterViewModel
    {
        // Step 1
        [Required(ErrorMessage = "Ad Soyad zorunludur.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon zorunludur.")]
        [RegularExpression(@"^5\d{9}$", ErrorMessage = "Geçerli bir telefon giriniz.")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email zorunludur.")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "KVKK onayı zorunludur.")]
        public bool KVKKApproved { get; set; }

        // Step 2
        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Compare("Password", ErrorMessage = "Şifreler eşleşmiyor.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        // Step 3
        [Required]
        public string Adres { get; set; } = string.Empty;

        [Required]
        public string Il { get; set; } = string.Empty;

        [Required]
        public string Ilce { get; set; } = string.Empty;

        // Step 4
        [Required]
        public List<string> Categories { get; set; } = new List<string>();

        // Step 5
        [Required]
        public string OtpCode { get; set; } = string.Empty;
    }
}
