using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library;

namespace Server
{
    /// <summary>
    /// Account interface
    /// </summary>
    public class Account : IAccount
    {
        /// <summary>
        /// An account's username
        /// </summary>
        public string Username { get; }

        /// <summary>
        /// An account's password
        /// </summary>
        public string Password { get; }

        /// <summary>
        /// If an account is an admin
        /// </summary>
        public bool admin { get; }

        /// <summary>
        /// Account constructor
        /// </summary>
        /// <param name="UN"></param>
        /// <param name="PW"></param>
        /// <param name="t"></param>
        public Account(string UN, string PW, bool t)
        {
            Username = UN;
            Password = PW;
            admin = t;
        }
    }
    
}
