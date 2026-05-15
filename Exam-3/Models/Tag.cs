using Exam_3.Models.Base;

namespace Exam_3.Models
{
    public class Tag:BaseEntity
    {
        public string Name { get; set; }
        public List<Product> Products { get; set; }

    }
}
