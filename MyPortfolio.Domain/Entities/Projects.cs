using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyPortfolio.Domain.Entities
{
    public class Projects
    {
        public int Id {  get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string TechStack { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string GithubLink {  get; set; } = string.Empty;
        public string LiveDemoLink {  get; set; } = string.Empty;
    }
}
