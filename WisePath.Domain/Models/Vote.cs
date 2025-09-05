using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WisePath.Domain.Models
{
    public class Vote
    {

        public int Id { get; set; }
        public int  Points { get; set; }
        //public bool IsDeleted { get; set; }



        public string ApplicationUserId { get; set; }
        public int PostId { get; set; }
        public virtual ApplicationUser User { get; set; }
        public virtual Post Post { get; set; }
    }
}
