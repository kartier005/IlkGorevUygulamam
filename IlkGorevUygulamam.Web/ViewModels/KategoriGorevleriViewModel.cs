using IlkGorevUygulamam.Web.Models;
namespace IlkGorevUygulamam.Web.ViewModels
{
    public class KategoriGorevleriViewModel
    {
        public Kategori Kategori { get; set; } = new Kategori();
        public List<Gorev> Gorevler { get; set; } = new List<Gorev>();

        public int ToplamGorevSayisi { get; set; }
        public int TamamlananGorevSayisi { get; set; }
        public int BekleyenGorevSayisi { get; set; }
    }
}
