using System.Security.Cryptography.X509Certificates;

namespace Exam_3.Areas.Admin.ViewModels.Product
{
    public class CreateProductVm
    {
        public string Title { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string SKU { get; set; }
        public IFormFile ImageFile { get; set; }
        public List<int> CategoryIds { get; set; }
        public List<int> TagIds { get; set; }


    }
}
