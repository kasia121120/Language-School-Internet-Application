using Microsoft.EntityFrameworkCore;
using Pollyglot.Data.Data.Finanse;

namespace Pollyglot.Data.Data;

public partial class PollyglotContext
{
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Platnosc>(entity =>
        {
            entity.HasIndex(e => new { e.UczenId, e.KursId, e.Okres })
                .IsUnique()
                .HasDatabaseName("UX_Platnosc_Uczen_Kurs_Okres");
        });
    }
}
