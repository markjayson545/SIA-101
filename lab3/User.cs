using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IT4BSoapServer
{
    public class User
    {
        public Guid UserId { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string AccountType { get; set; }
        public DateTime DateCreated { get; set; }

    }
}