using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject.Data.Entities
{
   public class Student
    {



        [Key]
        public  int? StudID {get ; set; }

        [StringLength(200)]
       
        public  string   Name { get; set; } = default!;

        [StringLength(300)]
        public string Adress { get; set; } = default!;

        [Phone]
        [StringLength(50)]
        public string Phone { get; set; } = default!;


  
        public int? DID { get; set ; }



        [ForeignKey("DID")]
       
        public virtual Department department { get; set; } = default!;


    }
}
