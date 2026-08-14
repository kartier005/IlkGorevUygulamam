using System.ComponentModel.DataAnnotations;

namespace IlkGorevUygulamam.Web.Models
{
    public class Not
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Not başlığını yazmalısın.")]
        [StringLength(120, ErrorMessage = "Not başlığı 120 karakterden uzun olamaz.")]
        public string Baslik { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Not içeriği 1000 karakterden uzun olamaz.")]
        public string? Icerik { get; set;  }
        public bool OnemliMi { get; set;  }

    }
}
