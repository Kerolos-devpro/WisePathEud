using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace WisePath.Domain.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public byte[]? ProfilePicture { get; set; }
        public DateTime createdAt { get; set; } = DateTime.Now;
        public string bio { get; set; } = "Hello world!";
        public virtual List<Post> posts { get; set; } = new List<Post>();
        public virtual List<Comment> comments { get; set; } = new List<Comment>();
        public virtual List<Vote> votes { get; set; } = new List<Vote>();
        public virtual List<Favorite> favorites { get; set; } = new List<Favorite>();
        
    
    }
}
