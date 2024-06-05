using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class FileDetailConfiguration : IEntityTypeConfiguration<FileDetail>
{
    public void Configure(EntityTypeBuilder<FileDetail> builder)
    {
        builder.ToTable("FileDetails").HasKey(fd => fd.Id);

        builder.Property(fd => fd.Id).HasColumnName("Id").IsRequired();
        builder.Property(fd => fd.FileName).HasColumnName("FileName");
        builder.Property(fd => fd.FileURL).HasColumnName("FileURL");
        builder.Property(fd => fd.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(fd => fd.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(fd => fd.DeletedDate).HasColumnName("DeletedDate");

        builder.HasQueryFilter(fd => !fd.DeletedDate.HasValue);
    }
}
