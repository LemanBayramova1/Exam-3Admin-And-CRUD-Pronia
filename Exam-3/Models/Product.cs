using System.ComponentModel.DataAnnotations.Schema;
using Exam_3.Models.Base;

namespace Exam_3.Models
{
    public class Product:BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string SKU { get; set; }
        public decimal Price { get; set; }
        public List<Category>? Categories { get; set; }
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
        public string? Image { get; set; }
        public List<Tag>? Tags { get; set; }
        public List<Review>? Reviews { get; set; }


    }
}
