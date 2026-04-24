using ContractFlow.Domain.Documents;
using ContractFlow.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContractFlow.Infrastructure.Persistence.Configurations;

public sealed class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.ToTable("Documents");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Title).HasMaxLength(512).IsRequired();
        builder.Property(d => d.Status).HasConversion<int>();

        // Read-only projections; persisted collections are the private fields below.
        builder.Ignore(d => d.Versions);
        builder.Ignore(d => d.ApprovalSteps);
        builder.Ignore(d => d.AuditLogs);

        builder.HasMany<DocumentVersion>("_versions")
            .WithOne(v => v.Document)
            .HasForeignKey(v => v.DocumentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany<ApprovalStep>("_approvalSteps")
            .WithOne(s => s.Document)
            .HasForeignKey(s => s.DocumentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany<AuditLog>("_auditLogs")
            .WithOne(a => a.Document)
            .HasForeignKey(a => a.DocumentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(d => new { d.OrganizationId, d.CreatedAt });

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(d => d.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
