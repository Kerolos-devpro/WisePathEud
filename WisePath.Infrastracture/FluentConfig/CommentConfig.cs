//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;
//using WisePath.Domain.Models;

//namespace WisePath.Infrastracture.FluentConfig
//{
//    public class CommentConfig : IEntityTypeConfiguration<Comment>
//    {
//        public void Configure(EntityTypeBuilder<Comment> builder)
//        {
//            builder.HasOne(c => c.Post)
//              .WithMany(p => p.Comments)
//              .HasForeignKey(c => c.PostId)
//              .OnDelete(DeleteBehavior.Restrict);
//        }
//    }
//}
