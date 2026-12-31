using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace REPOSITORY.Models
{
    public class t_User
    {
        public int c_userid { get; set; }
        public string? c_fullname { get; set; }
        public string? c_email { get; set; }
        public string? c_passwordhash { get; set; }
        public DateTime c_createdate { get; set; }
        public DateTime? c_updatedate { get; set; }
    }
}