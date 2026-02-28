using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class FileDetailShareConfiguration : IEntityTypeConfiguration<FileDetailShare>
{
    public void Configure(EntityTypeBuilder<FileDetailShare> builder)
    {
        builder.ToTable("FileDetailShares").HasKey(fds => fds.Id);

        builder.Property(fds => fds.Id).HasColumnName("Id").IsRequired();
        builder.Property(fds => fds.FileDetailId).HasColumnName("FileDetailId");
        builder.Property(fds => fds.AccountId).HasColumnName("AccountId");
        builder.Property(fds => fds.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(fds => fds.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(fds => fds.DeletedDate).HasColumnName("DeletedDate");

        builder.HasQueryFilter(fds => !fds.DeletedDate.HasValue);
    }
}