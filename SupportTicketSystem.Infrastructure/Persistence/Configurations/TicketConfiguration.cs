using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupportTicketSystem.Domain.Entities;

namespace SupportTicketSystem.Infrastructure.Persistence.Configurations;

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.ToTable("Tickets");

        builder.Property(t => t.Title).IsRequired().HasMaxLength(200);
        builder.Property(t => t.Description).IsRequired();

        builder.HasOne(t => t.Category).WithMany().HasForeignKey(t => t.CategoryId);
        builder.HasOne(t => t.Customer).WithMany().HasForeignKey(t => t.CustomerId);
        builder.HasOne(t => t.CurrentAgent).WithMany().HasForeignKey(t => t.CurrentAgentId);

        builder.HasMany(t => t.Assignments).WithOne(a => a.Ticket).HasForeignKey(a => a.TicketId);
        builder.HasMany(t => t.Replies).WithOne(r => r.Ticket).HasForeignKey(r => r.TicketId);
        builder.HasMany(t => t.Attachments).WithOne(a => a.Ticket).HasForeignKey(a => a.TicketId);
        builder.HasMany(t => t.StatusHistories).WithOne(h => h.Ticket).HasForeignKey(h => h.TicketId);
        builder.HasOne(t => t.Rating).WithOne(r => r.Ticket).HasForeignKey<TicketRating>(r => r.TicketId);

        // The entity keeps its lists in private fields (_assignments ...), so EF must use the fields.
        builder.Navigation(t => t.Assignments).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(t => t.Replies).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(t => t.Attachments).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(t => t.StatusHistories).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}