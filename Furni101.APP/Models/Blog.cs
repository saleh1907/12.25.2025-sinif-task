using Furni101.APP.Models.Employes;

namespace Furni101.APP.Models
{
    public class Blog
    {
        public int Id { get; set; }


        public string Title { get; set; }
        public Employee Employee { get; set; }

        public string Text { get; set; }
        public int employeId { get; set; }

        public DateTime postDate { get; set; }

        public string imageName { get; set; }

        public string ImageUrl { get; set; }
    }
}
