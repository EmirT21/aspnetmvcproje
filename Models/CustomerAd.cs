using System;

namespace hizmetkapınızda.Models
{
    public class CustomerAd
    {
        public int AdId { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Video { get; set; }
        public string Image { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsDeleted { get; set; }
    }
}
