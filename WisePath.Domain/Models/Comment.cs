using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WisePath.Domain.Models
{
    public class Comment
    {

        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        //public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string ApplicationUserId { get; set; }
        public virtual ApplicationUser User { get; set; }

        public int PostId { get; set; }
        public virtual Post Post { get; set; }
    }
}
