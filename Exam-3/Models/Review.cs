using Exam_3.Models.Base;

namespace Exam_3.Models
{
    public class Review:BaseEntity
    {
        public string UserName { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public Product Product { get; set; }
        public int ProductId { get; set; }
    }
}
