using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVCBasicApp.Models
{
    public class Insercls
    {
       [Required(ErrorMessage ="enter the name")]
        public string sname { get; set; }
        [Range(18,50,ErrorMessage ="enter age")]
        public int sage { get; set; }
        [Required(ErrorMessage = "enter the address")]
        public string saddr { get; set; }
        public string msg { get; set; }
    }
}