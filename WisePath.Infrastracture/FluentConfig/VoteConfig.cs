using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using WisePath.Domain.Models;

namespace WisePath.Infrastracture.FluentConfig
{
    public class VoteConfig : IEntityTypeConfiguration<Vote>
    {
        public void Configure(EntityTypeBuilder<Vote> builder)
        {
            builder.HasOne(v => v.Post)
                           .WithMany(p => p.Votes)
                           .HasForeignKey(v => v.PostId)
                           .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
