using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data.Mappings
{
    public class AnimalMap : IEntityTypeConfiguration<Animal>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Animal> builder)
        {
            builder.ToTable("animals", "public");

            builder.HasKey(a => a.Id);
            builder.Property(u => u.Id).HasColumnType("long").HasConversion<long>().HasColumnName("id").ValueGeneratedOnAdd();
            builder.Property(a => a.Nickname).HasColumnName("nickname").HasMaxLength(255);
            builder.Property(a => a.BinomialName).HasColumnName("binomial_name").IsRequired().HasMaxLength(255);
            builder.Property(a => a.CommonName).HasColumnName("common_name").IsRequired().HasMaxLength(255);
            builder.Property(a => a.Location).HasColumnName("location").HasMaxLength(255);
            builder.Property(a => a.WikiLink).HasColumnName("wiki_link");
            builder.Property(a => a.LastRecord).HasColumnName("last_record").HasMaxLength(200);
            builder.Property(a => a.ImageSrc).HasColumnName("image_src");
            builder.Property(a => a.ShortDesc).HasColumnName("short_desc");
        }
    }
}
