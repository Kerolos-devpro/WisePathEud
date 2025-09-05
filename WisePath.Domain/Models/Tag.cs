namespace WisePath.Domain.Models
{
    public class Tag
    {
        // #tag
        public int Id { get; set; }
        public string TagName { get; set; } = string.Empty; // .NET , dot net
        //public bool IsCreatedByUser { get; set; } 
        public virtual List<Topic> Topics { get; set; } = new List<Topic>();
    }
}