using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library;

namespace Client
{
    /// <summary>
    /// Account proxy to communicate between the IAccount interface and MainClientController
    /// </summary>
    public class AccountProxy : IAccount
    {
        /// <summary>
        /// Backing field for a user's username
        /// </summary>
        private string _Username;

        /// <summary>
        /// Backing field for a user's password
        /// </summary>
        private string _Password;

        /// <summary>
        /// Username property
        /// </summary>
        public string Username
        {
            get
            {
                return _Username;
            }
        }

        /// <summary>
        /// Password property
        /// </summary>
        public string Password
        {
            get
            {
                return _Password;
            }
        }

        /// <summary>
        /// Account proxy setup
        /// </summary>
        /// <param name="username">User's username</param>
        /// <param name="password">User's password</param>
        public AccountProxy(string username, string password)
        {
            _Username = username;
            _Password = password;
        }
    }
}
