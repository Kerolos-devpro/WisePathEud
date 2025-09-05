using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WisePath.Domain.Models;

namespace WisePath.Infrastracture.FluentConfig
{
    public class PostConfig : IEntityTypeConfiguration<Post>
    {
        public void Configure(EntityTypeBuilder<Post> builder)
        {
            // Configure the Post entity here
            builder.HasKey(p => p.Id);
            builder.Property(p => p.CreatedAt)
                   .HasDefaultValueSql("GETDATE()");
            // Relationships
            builder.HasMany(p => p.Comments)
                   .WithOne(c => c.Post)
                   .HasForeignKey(c => c.PostId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(p => p.Votes)
                   .WithOne(v => v.Post)
                   .HasForeignKey(v => v.PostId)
                   .OnDelete(DeleteBehavior.Restrict);


        }
    }
    
    
}
