using System.ComponentModel.DataAnnotations;

namespace Emp_Web_App.Models
{
    public class CodeMaster
    {
        [Key]
        public int Code_PK { get; set; }
        public string Code_Type_PK { get; set; }
        public string Code_Desc { get; set; }
    }
}
