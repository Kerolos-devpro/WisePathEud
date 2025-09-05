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
    public class TagConfig : IEntityTypeConfiguration<Tag>
    {
        public void Configure(EntityTypeBuilder<Tag> builder)
        {
            // Configure the Tag entity here
            builder.HasKey(t => t.Id);

            // Relationships

        }
    }
    
}
