using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_S1.Models
{
    public enum Grade
    {
              A=1
            , B=2
            , C=3
            , D=4,
              E=5
    }
    public class Employee
    {
    
        public int Id { get; set; } // => primary key 
        [Column (TypeName = "varchar")]
        [MaxLength(10)]
        [MinLength (5)]
        [Length(5,10)]
        public string? Name { get; set; } // => nvarchar(MAX) , to contain a null you should put => (?)
        [Required] //can't be null
        [DataType(DataType.Currency)]

        public decimal Salary { get; set; }
        [Range(18,60)]
        [AllowedValues (22,25)]
        [DeniedValues (29,19)]  
        public int Age { get; set; }
        [EmailAddress]
        public string? EmailAddress { get; set; }
        [NotMapped]
        public int test {  get; set; }  



    }
}
