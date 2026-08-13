using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBookingSystem.Core.Models
{
    public class Admin : User
    {
        protected Admin()
        {
        }
        public Admin(int id, string name, string email, string username) : base(id, name, email, username)
        {
        }

        public override bool CanManage()
        {
            return true;
        }
    }
}
