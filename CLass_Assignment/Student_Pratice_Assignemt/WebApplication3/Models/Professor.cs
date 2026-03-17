using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography.X509Certificates;

namespace WebApplication3.Models
{
    public class Professor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        [ForeignKey("Subject")]
        public int  Subjectid{ get; set; }
        public  Subject? Subject{ get; set; }
    } 
}
