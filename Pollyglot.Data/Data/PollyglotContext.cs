using Microsoft.EntityFrameworkCore;
using Pollyglot.Data.Data.Finanse;
using Pollyglot.Data.Data.Organizacja;
using Pollyglot.Data.Data.Osoby;
using Pollyglot.Data.Data.Relacje;
using Pollyglot.Data.Data.Slowniki;
using Pollyglot.Data.Data.Zajecia;

namespace Pollyglot.Data.Data;

public partial class PollyglotContext : DbContext
{
    public PollyglotContext(DbContextOptions<PollyglotContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Grupa> Grupa { get; set; }
    public virtual DbSet<GrupaUczen> GrupaUczen { get; set; }
    public virtual DbSet<Jezyk> Jezyk { get; set; }
    public virtual DbSet<Kurs> Kurs { get; set; }
    public virtual DbSet<Lektor> Lektor { get; set; }
    public virtual DbSet<LektorJezyk> LektorJezyk { get; set; }
    public virtual DbSet<Obecnosc> Obecnosc { get; set; }
    public virtual DbSet<Ocena> Ocena { get; set; }
    public virtual DbSet<Platnosc> Platnosc { get; set; }
    public virtual DbSet<Podrecznik> Podrecznik { get; set; }
    public virtual DbSet<RodzajKursu> RodzajKursu { get; set; }
    public virtual DbSet<Sala> Sala { get; set; }
    public virtual DbSet<Uczen> Uczen { get; set; }
    public virtual DbSet<UczenKurs> UczenKurs { get; set; }
    public virtual DbSet<Zajecie> Zajecia { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Grupa>(entity =>
        {
            entity.HasKey(e => e.GrupaId).HasName("PK__Grupa__510B91DB582721F9");

            entity.Property(e => e.DzienTygodnia).HasMaxLength(20);
            entity.Property(e => e.Nazwa)
                .IsRequired()
                .HasMaxLength(150);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("aktywna");
            entity.Property(e => e.Tryb).HasMaxLength(20);

            entity.HasOne(d => d.Kurs)
                .WithMany(p => p.Grupa)
                .HasForeignKey(d => d.KursId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Grupa__KursId__534D60F1");

            entity.HasOne(d => d.Lektor)
                .WithMany(p => p.Grupa)
                .HasForeignKey(d => d.LektorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Grupa__LektorId__5441852A");

            entity.HasOne(d => d.Podrecznik)
                .WithMany(p => p.Grupa)
                .HasForeignKey(d => d.PodrecznikId)
                .HasConstraintName("FK__Grupa__Podreczni__5629CD9C");

            entity.HasOne(d => d.Sala)
                .WithMany(p => p.Grupa)
                .HasForeignKey(d => d.SalaId)
                .HasConstraintName("FK__Grupa__SalaId__5535A963");
        });

        modelBuilder.Entity<GrupaUczen>(entity =>
        {
            entity.HasKey(e => new { e.GrupaId, e.UczenId })
                .HasName("PK__GrupaUcz__9E725F8C5292CD13");

            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("aktywny");

            entity.HasOne(d => d.Grupa)
                .WithMany(p => p.GrupaUczen)
                .HasForeignKey(d => d.GrupaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GrupaUcze__Grupa__59FA5E80");

            entity.HasOne(d => d.Uczen)
                .WithMany(p => p.GrupaUczen)
                .HasForeignKey(d => d.UczenId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__GrupaUcze__Uczen__5AEE82B9");
        });

        modelBuilder.Entity<Jezyk>(entity =>
        {
            entity.HasKey(e => e.JezykId).HasName("PK__Jezyk__7280810440B01849");

            entity.HasIndex(e => e.Kod, "UQ__Jezyk__C41FEDBC94492F0A").IsUnique();

            entity.Property(e => e.Kod)
                .IsRequired()
                .HasMaxLength(10);

            entity.Property(e => e.Nazwa)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Opis).HasMaxLength(200);
        });

        modelBuilder.Entity<Kurs>(entity =>
        {
            entity.HasKey(e => e.KursId).HasName("PK__Kurs__BCCFFFDB3AD38617");

            entity.Property(e => e.CenaMiesieczna).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.NazwaKursu)
                .IsRequired()
                .HasMaxLength(150);
            entity.Property(e => e.Poziom)
                .IsRequired()
                .HasMaxLength(10);

            entity.Property(e => e.Tryb).HasMaxLength(20);

            entity.HasOne(d => d.Jezyk)
                .WithMany(p => p.Kurs)
                .HasForeignKey(d => d.JezykId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Kurs__JezykId__45F365D3");

            entity.HasOne(d => d.RodzajKursu)
                .WithMany(p => p.Kurs)
                .HasForeignKey(d => d.RodzajKursuId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Kurs__RodzajKurs__46E78A0C");
        });

        modelBuilder.Entity<Lektor>(entity =>
        {
            entity.HasKey(e => e.LektorId).HasName("PK__Lektor__35CDDC7CA8F3B26E");

            entity.Property(e => e.Aktywny).HasDefaultValue(true);
            entity.Property(e => e.Email).HasMaxLength(255);

            entity.Property(e => e.FormaZatrudnienia)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(e => e.Imie)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Nazwisko)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.StawkaGodzinowa).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Telefon).HasMaxLength(50);
        });

        modelBuilder.Entity<LektorJezyk>(entity =>
        {
            entity.HasKey(e => e.LektorJezykId).HasName("PK__LektorJe__313A75E5F93E45B9");

            entity.Property(e => e.Certyfikat).HasMaxLength(100);
            entity.Property(e => e.PoziomKompetencji).HasMaxLength(50);
            entity.Property(e => e.Specjalizacja).HasMaxLength(100);
            entity.Property(e => e.Uwagi).HasMaxLength(200);


            entity.HasOne(d => d.Jezyk)
                .WithMany(p => p.LektorJezyk)
                .HasForeignKey(d => d.JezykId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LektorJez__Jezyk__18EBB532");

            entity.HasOne(d => d.Lektor)
                .WithMany(p => p.LektorJezyk)
                .HasForeignKey(d => d.LektorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LektorJez__Lekto__17F790F9");
        });

        modelBuilder.Entity<Obecnosc>(entity =>
        {
            entity.HasKey(e => e.ObecnoscId).HasName("PK__Obecnosc__4DE266AFF3FEBBE9");

            entity.Property(e => e.RecordStatus)
                .IsRequired()
                .HasMaxLength(20)
                .HasDefaultValue("aktywna")
                .HasAnnotation("Relational:DefaultConstraintName", "DF_Obecnosc_RecordStatus");

            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.Uwagi).HasMaxLength(200);

            entity.HasOne(d => d.Uczen)
                .WithMany(p => p.Obecnosc)
                .HasForeignKey(d => d.UczenId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__Obecnosc__UczenI__6383C8BA");

            entity.HasOne(d => d.Zajecia)
                .WithMany(p => p.Obecnosc)
                .HasForeignKey(d => d.ZajeciaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Obecnosc__Zajeci__628FA481");
        });

        modelBuilder.Entity<Ocena>(entity =>
        {
            entity.HasKey(e => e.OcenaId).HasName("PK__Ocena__966893ED9F30BB43");

            entity.Property(e => e.DataOceny).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Rodzaj).HasMaxLength(50);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("aktywna")
                .HasAnnotation("Relational:DefaultConstraintName", "DF_Ocena_Status");
            entity.Property(e => e.TematOceny).HasMaxLength(200);
            entity.Property(e => e.Wartosc).HasMaxLength(10);

            entity.HasOne(d => d.Uczen)
                .WithMany(p => p.Ocena)
                .HasForeignKey(d => d.UczenId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__Ocena__UczenId__68487DD7");

            entity.HasOne(d => d.Zajecia)
                .WithMany(p => p.Ocena)
                .HasForeignKey(d => d.ZajeciaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Ocena__ZajeciaId__6754599E");
        });

        modelBuilder.Entity<Platnosc>(entity =>
        {
            entity.HasKey(e => e.PlatnoscId).HasName("PK__Platnosc__AB9E384A9E52D854");

            entity.Property(e => e.Kwota).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Metoda).HasMaxLength(20);
            entity.Property(e => e.Okres)
                .IsRequired()
                .HasMaxLength(7)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.Uwagi).HasMaxLength(200);

            entity.HasOne(d => d.Kurs)
                .WithMany(p => p.Platnosc)
                .HasForeignKey(d => d.KursId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Platnosc__KursId__6D0D32F4");

            entity.HasOne(d => d.Uczen)
                .WithMany(p => p.Platnosc)
                .HasForeignKey(d => d.UczenId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__Platnosc__UczenI__6C190EBB");
        });

        modelBuilder.Entity<Podrecznik>(entity =>
        {
            entity.HasKey(e => e.PodrecznikId).HasName("PK__Podreczn__62DFEE611265B23C");

            entity.Property(e => e.Autor).HasMaxLength(150);
            entity.Property(e => e.Opis).HasMaxLength(300);
            entity.Property(e => e.Poziom).HasMaxLength(10);
            entity.Property(e => e.Tytul)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(e => e.Wydawnictwo).HasMaxLength(150);

            entity.HasOne(d => d.Jezyk)
                .WithMany(p => p.Podrecznik)
                .HasForeignKey(d => d.JezykId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Podreczni__Jezyk__4E88ABD4");
        });

        modelBuilder.Entity<RodzajKursu>(entity =>
        {
            entity.HasKey(e => e.RodzajKursuId).HasName("PK__RodzajKu__6B55D4B5F22FE7A7");

            entity.Property(e => e.Nazwa)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.Opis).HasMaxLength(300);
        });

        modelBuilder.Entity<Sala>(entity =>
        {
            entity.HasKey(e => e.SalaId).HasName("PK__Sala__0428487A95C38C51");

            entity.HasIndex(e => e.Nazwa, "UQ__Sala__602223FF773B17E5").IsUnique();

            entity.Property(e => e.Lokalizacja).HasMaxLength(200);
            entity.Property(e => e.Nazwa)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Pojemnosc).HasDefaultValue(1);
            entity.Property(e => e.Typ)
                .HasMaxLength(20)
                .HasDefaultValue("fizyczna");
            entity.Property(e => e.Wyposazenie).HasMaxLength(300);
        });

        modelBuilder.Entity<Uczen>(entity =>
        {
            entity.HasKey(e => e.UczenId).HasName("PK__Uczen__F79CE57D970C4E1B");

            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.Imie)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.Nazwisko)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.Pesel)
                .HasMaxLength(20)
                .HasColumnName("PESEL");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("aktywny");
            entity.Property(e => e.Telefon).HasMaxLength(50);
        });

        modelBuilder.Entity<UczenKurs>(entity =>
        {
            entity.HasKey(e => e.UczenKursId).HasName("PK__UczenKur__C50E83F11A99332E");

            entity.HasIndex(e => e.UczenId, "UX_UczenKurs_Uczen_Aktywny")
                .IsUnique()
                .HasFilter("([Status]='aktywne')");

            entity.Property(e => e.Status)
                .IsRequired()
                .HasMaxLength(20)
                .HasDefaultValue("aktywne")
                .HasAnnotation("Relational:DefaultConstraintName", "DF_UczenKurs_Status");

            entity.HasOne(d => d.Jezyk)
                .WithMany(p => p.UczenKurs)
                .HasForeignKey(d => d.JezykId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UczenKurs_Jezyk");

            entity.HasOne(d => d.Kurs)
                .WithMany(p => p.UczenKurs)
                .HasForeignKey(d => d.KursId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UczenKurs_Kurs");

            entity.HasOne(d => d.Lektor)
                .WithMany(p => p.UczenKurs)
                .HasForeignKey(d => d.LektorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UczenKurs_Lektor");

            entity.HasOne(d => d.Podrecznik)
                .WithMany(p => p.UczenKurs)
                .HasForeignKey(d => d.PodrecznikId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UczenKurs_Podrecznik");

            entity.HasOne(d => d.RodzajKursu)
                .WithMany(p => p.UczenKurs)
                .HasForeignKey(d => d.RodzajKursuId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UczenKurs_RodzajKursu");

            entity.HasOne(d => d.Uczen)
                .WithOne(p => p.UczenKurs)
                .HasForeignKey<UczenKurs>(d => d.UczenId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_UczenKurs_Uczen");
        });

        modelBuilder.Entity<Zajecie>(entity =>
        {
            entity.HasKey(e => e.ZajeciaId).HasName("PK__Zajecia__D20A249B197EA3E8");

            entity.Property(e => e.DzienTygodnia).HasMaxLength(20);
            entity.Property(e => e.RodzajZajec)
                .IsRequired()
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("grupowe");
            entity.Property(e => e.Status).HasMaxLength(30);
            entity.Property(e => e.Temat).HasMaxLength(200);
            entity.Property(e => e.Tryb)
                .IsRequired()
                .HasMaxLength(20);
            entity.Property(e => e.Uwagi).HasMaxLength(300);

            entity.HasOne(d => d.Grupa)
                .WithMany(p => p.Zajecia)
                .HasForeignKey(d => d.GrupaId)
                .HasConstraintName("FK__Zajecia__GrupaId__5DCAEF64");

            entity.HasOne(d => d.Lektor)
                .WithMany(p => p.Zajecia)
                .HasForeignKey(d => d.LektorId)
                .HasConstraintName("FK__Zajecia__LektorI__5EBF139D");

            entity.HasOne(d => d.Sala)
                .WithMany(p => p.Zajecia)
                .HasForeignKey(d => d.SalaId)
                .HasConstraintName("FK_Zajecia_Sala");

            entity.HasOne(d => d.Uczen)
                .WithMany(p => p.Zajecia)
                .HasForeignKey(d => d.UczenId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Zajecia_Uczen");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
