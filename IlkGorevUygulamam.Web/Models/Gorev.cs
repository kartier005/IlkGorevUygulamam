using System.ComponentModel.DataAnnotations;

namespace IlkGorevUygulamam.Web.Models;

public class Gorev
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Görev başlığını yazmalısın.")]
    [StringLength(100, ErrorMessage = "Görev başlığı 100 karakterden uzun olamaz.")]
    public string Baslik { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Açıklama 500 karakterden uzun olamaz.")]
    public string? Aciklama { get; set; }

    public bool TamamlandiMi { get; set; }
    public int? StajyerId { get; set; }
    public Stajyer? Stajyer { get; set; }
    public int? KategoriId { get; set; }
    public Kategori? Kategori { get; set; }

}