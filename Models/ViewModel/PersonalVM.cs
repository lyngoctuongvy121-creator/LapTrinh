using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LapTrinh.Models.ViewModel
{
    public class PersonalVM
    {
        public bool IsLoggedIn { get; set; }
        public string UserName { get; set; }
        public int CartCount { get; set; }
    }
}