using MiniProjectMVC.Models.Base;

namespace MiniProjectMVC.Models
{
    public class Slide:BaseEntity
    {
        public string Title { get; set; }
        public string SubTitle { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
    }
}
