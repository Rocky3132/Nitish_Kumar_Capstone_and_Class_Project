using Microsoft.AspNetCore.Server.Kestrel.Core.Features;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication3.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }

        [ForeignKey("Parent")]

        public int Parentid { get; set; }
        public Parent? Parent { get; set; }
        [ForeignKey("Subject")]
        public int  Subjectid { get; set; }
        public Subject? Subject { get; set; } 
    }
}
