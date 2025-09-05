using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WisePath.Domain.Models
{
    public class Favorite
    {

        public int Id { get; set; }

        public string ApplicationUserId { get; set; }
        public virtual ApplicationUser User { get; set; }

        public int ResourceId { get; set; }
        public virtual Resource Resource { get; set; }

        //public DateTime CreatedAt { get; set; }
    }
}
