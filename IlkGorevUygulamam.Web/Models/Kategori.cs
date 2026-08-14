using System.ComponentModel.DataAnnotations;

namespace IlkGorevUygulamam.Web.Models
{
    public class Kategori
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adını yazmalısın.")]
        [StringLength(100, ErrorMessage ="Kategori adı 100 karakterden uzun olamaz")]
        
        public string Ad { get; set; } = string.Empty;

        public bool AktifMi { get; set; } = true;

    }
}


