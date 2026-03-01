using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject.Data.Entities
{
    public class DepatmentSubject
    {

        [Key]
        public int? DepSubID { get; set;  }

        public int? DID { get; set;  }

        public int? SubID { get; set; }

        [ForeignKey("DID")]
        public virtual Department department { get; set; } = default!;

        [ForeignKey("SubID")]
        public virtual Subject Subject { get; set; } = default!;




    }
}

