using System.ComponentModel.DataAnnotations;
namespace IlkGorevUygulamam.Web.Models;

public class Stajyer
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Stajyerin adını ve soyadını yazmalısın.")]
    [StringLength(100, ErrorMessage = "Ad soyad 100 karakterden uzun olamaz.")]
    public string AdSoyad { get; set; } = string.Empty;
    [StringLength(100, ErrorMessage = "Bölüm adı 100 karakterden uzun olamaz.")]
    public string? Bolum { get; set; }
    public bool AktifMi { get; set; } = true;
}