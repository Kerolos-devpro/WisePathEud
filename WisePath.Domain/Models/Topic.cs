namespace WisePath.Domain.Models
{
    public class Topic
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public virtual ICollection<Resource> Resources { get; set; } = new List<Resource>();

    }
}