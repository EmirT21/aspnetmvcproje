namespace hizmetkapınızda.Models
{
    public class ErrorViewModel
    {
        /// <summary>
        /// İstek ID'si (Trace veya hata takibi için kullanılır)
        /// </summary>
        public string? RequestId { get; set; }

        /// <summary>
        /// RequestId dolu ise true döner
        /// </summary>
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

        /// <summary>
        /// Hata mesajı
        /// </summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// Hatanın oluştuğu controller/action bilgisi
        /// </summary>
        public string? Path { get; set; }

        /// <summary>
        /// Hata tarihi
        /// </summary>
        public DateTime ErrorDate { get; set; } = DateTime.Now;
    }
}
