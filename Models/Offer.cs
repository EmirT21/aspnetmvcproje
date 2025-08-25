namespace hizmetkapınızda.Models
{
    public class Offer
    {
        public int OfferId { get; set; }

        // İlan ile ilişki
        public int AdId { get; set; }

        // Teklif yapan usta
        public int UstaId { get; set; }

        // Teklif açıklaması
        public string Description { get; set; } = string.Empty;

        // Teklif fiyatı
        public decimal Price { get; set; }

        // Teklif oluşturulma tarihi
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Teklif geçerlilik süresi
        public DateTime? ExpiresAt { get; set; }

        // Kabul edilip edilmediği
        public bool IsAccepted { get; set; } = false;

        // Soft delete için
        public bool IsDeleted { get; set; } = false;

        // Navigation properties (EF Core için)
        public CustomerAd? CustomerAd { get; set; }
        public User Usta { get; set; }
    }
}
