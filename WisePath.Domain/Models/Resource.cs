using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WisePath.Domain.Models
{
    public class Resource
    {
        public int Id { get; set; }
        public ResourceType Type { get; set; }
        public string? PDFUrl { get; set; }
        public string URL { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        //public int UserId { get; set; }
        //public User User { get; set; }
    }
    public enum ResourceType
    {
        MP4,
        MP3,
        Text,
        Pdf,
        Image,      // generic image
        JPG,        // specific image formats
        PNG,
        GIF,
        DOC,        // Word documents
        DOCX,
        XLS,        // Excel files
        XLSX,
        PPT,        // PowerPoint files
        PPTX,
        HTML,       // web page content
        JSON,       // structured data
        XML,
        CSV,
        ZIP,        // compressed files
        RAR,
        Other       // any other type
    }
}
