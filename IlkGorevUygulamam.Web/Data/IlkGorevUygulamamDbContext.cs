using IlkGorevUygulamam.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace IlkGorevUygulamam.Web.Data;

public class IlkGorevUygulamamDbContext : DbContext
{
    public IlkGorevUygulamamDbContext(DbContextOptions<IlkGorevUygulamamDbContext> options)
        : base(options)
    {
    }

    public DbSet<Duyuru> Duyurular => Set<Duyuru>();
    public DbSet<Gorev> Gorevler => Set<Gorev>();
    public DbSet<Stajyer> Stajyerler => Set<Stajyer>();
    public DbSet<Not> Notlar => Set<Not>();
    public DbSet<Kategori> Kategoriler => Set<Kategori>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasCollation("tr_TR", locale: "tr-TR-x-icu");

        modelBuilder.Entity<Duyuru>(entity =>
        {
            entity.ToTable("Duyurular");

            entity.HasKey(duyuru => duyuru.Id);

            entity.Property(duyuru => duyuru.Baslik)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(duyuru => duyuru.Aciklama)
                .HasMaxLength(500)
                .IsRequired();

            entity.HasData(
                new Duyuru
                {
                    Id = 1,
                    Baslik = "Veritabanı bağlantısı",
                    Aciklama = "Bu kayıt Duyurular tablosundan okunur."
                },
                new Duyuru
                {
                    Id = 2,
                    Baslik = "Ana sayfa metni",
                    Aciklama = "Views/Home/Index.cshtml dosyasındaki açıklama metnini değiştir."
                },
                new Duyuru
                {
                    Id = 3,
                    Baslik = "Sonraki bölümler",
                    Aciklama = "Görev, Stajyer ve Notlar ekranları rehberde sırasıyla hazırlanır."
                });
        });

        modelBuilder.Entity<Gorev>(entity =>
        {
            entity.ToTable("Gorevler");

            entity.HasKey(gorev => gorev.Id);

            entity.Property(gorev => gorev.Baslik)
                .HasMaxLength(100)
                .IsRequired()
                .UseCollation("tr_TR");

            entity.Property(gorev => gorev.Aciklama)
                .HasMaxLength(500);
            entity.HasOne(gorev => gorev.Stajyer)
            .WithMany()
            .HasForeignKey(gorev => gorev.StajyerId)
            .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(gorev => gorev.Kategori)
            .WithMany()
            .HasForeignKey(gorev =>  gorev.KategoriId)
            .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Stajyer>(entity =>
        {
            entity.ToTable("Stajyerler");
            entity.HasKey(stajyer => stajyer.Id);
            entity.Property(stajyer => stajyer.AdSoyad)
            .HasMaxLength(100)
            .IsRequired()
            .UseCollation("tr_TR");
            entity.Property(stajyer => stajyer.Bolum)
            .HasMaxLength(100)
            .UseCollation("tr_TR");
        });
        modelBuilder.Entity<Not>(entity =>
        {
            entity.ToTable("Notlar");
            entity.HasKey(not => not.Id);
            entity.Property(not => not.Baslik)
            .HasMaxLength(120)
            .IsRequired()
            .UseCollation("tr_TR");
            entity.Property(not => not.Icerik)
            .HasMaxLength(1000);
        });
        modelBuilder.Entity<Kategori>(entity =>
        {
           entity.ToTable("Kategoriler");
           entity.HasKey(kategori =>kategori.Id);
           entity.Property(kategori => kategori.Ad)
            .HasMaxLength(100)
            .IsRequired()
            .UseCollation("tr_TR");
           
        });

    }
}
