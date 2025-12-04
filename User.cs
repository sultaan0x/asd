using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace asd
{
    public class User
    {
        public Guid Id{ get; set; } = Guid.NewGuid();
        public string Name{ get; set; }
        public bool IsDeleted{ get; set; } 
          public bool IsActive{ get; set; } 
        public DateTime DateCreated{ get; set; } = DateTime.Now;
    }
}