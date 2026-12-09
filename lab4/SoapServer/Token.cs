using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IT4BSoapServer
{
    public class Token
    {
        public Guid TokenId { get; set; }
        public Guid UserId { get; set; }
        public string Status { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateUpdated { get; set; }

    }
}