using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject.Data.Entities
{
    public class Department
    {



      
        [Key]
        public int? DID { get; set; }

        [StringLength(100)]
        public string DName { get; set; } = default!;

        // one to many 
        public virtual ICollection<DepatmentSubject> DepatmentSubjects { get; set; } =  new HashSet<DepatmentSubject>();
        public   virtual ICollection<Student> Students { get; set; } = new HashSet<Student>();


    }
}




