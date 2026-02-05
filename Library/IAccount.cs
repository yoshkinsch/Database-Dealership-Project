using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    /// <summary>
    /// Account interface
    /// </summary>
    public interface IAccount
    {
        /// <summary>
        /// User's username
        /// </summary>
        string Username { get; }
    }
}
