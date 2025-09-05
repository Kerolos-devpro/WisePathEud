using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WisePath.Domain.Models
{
    public class Post
    {

        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string Description { get; set; } = string.Empty;
        //public bool IsDeleted { get; set; }

        public int TopicId { get; set; }
        public virtual Topic Topic { get; set; }

        public string ApplicationUserId { get; set; }
        public virtual ApplicationUser User { get; set; }

        public virtual List<Comment> Comments { get; set; } = new List<Comment>();
        public virtual List<Vote> Votes { get; set; } = new List<Vote>();
        public virtual List<Favorite> Favorites { get; set; } = new List<Favorite>();
        public virtual List<Tag> PostTags { get; set; } = new List<Tag>();
        public virtual List<Resource> PostResources { get; set; } = new List<Resource>();
    }

}
