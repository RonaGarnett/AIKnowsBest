using AIKnowsBest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIKnowsBest.Services
{
    public class DBMokup
    {
        private List<AppUser> _users = new List<AppUser>();
        public DBMokup()
        {
            _users.Add(new AppUser { UserEmail = "admin@mail.com", UserPassword = "admin", IsAdmin = true });
            _users.Add(new AppUser { UserEmail = "user 1@mail.com", UserPassword = "pass 1" });
            _users.Add(new AppUser { UserEmail = "user 2@mail.com", UserPassword = "pass 2" });
        }
        public bool IsExist(string uEmail, string uPass)
        {
            return _users.Any(u => u.UserEmail == uEmail && u.UserPassword == uPass);
        }

        public AppUser? GetUser(string userEmail)
        {
            return _users.FirstOrDefault(u => u.UserEmail == userEmail);
        }
        public void Insert(AppUser user)
        {
            _users.Add(user);
        }
    }
}
