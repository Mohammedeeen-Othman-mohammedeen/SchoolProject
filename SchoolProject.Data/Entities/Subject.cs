using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject.Data.Entities
{
  public   class Subject
   {
       
        

        [Key]
        public int? SubID { get; set;  }

        [StringLength(500)]
        public string SubjectName { get; set; } = default!;


        public  DateTime Period { get; set;  }

        public virtual ICollection<StudentSubJect> StudentSubjects { get; set; } = new HashSet<StudentSubJect>();
        public virtual ICollection<DepatmentSubject> DepatmentSubjects { get; set; } = new HashSet<DepatmentSubject>();


    }
}
