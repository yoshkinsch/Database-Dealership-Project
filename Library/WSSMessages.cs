using System;
using System.Collections.Generic;
using System.Drawing.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    public enum WSSRequestType
    {
        None,
        UpdateClientList
    }

    public class WSSLoginAttemptMessage
    {
        public string Username;
        public string Password;

        public WSSLoginAttemptMessage()
        {
            Username = Password = "";
        }
        public WSSLoginAttemptMessage(string u, string p)
        {
            Username = u;
            Password = p;
        }
    }
    public class WSSClientPlaceItemBid<T>
    {
        public T item;
        public double bidAmmount;

        public WSSClientPlaceItemBid()
        {
            
        }
        public WSSClientPlaceItemBid(T i, double d)
        {   
            item = i;
            bidAmmount = d;
        }
    }

    public class WSSLoginResultMessage
    {
        public string Username;
        public bool IsSuccessful;

        public WSSLoginResultMessage()
        {
            Username = "";
            IsSuccessful = false;
        }
        public WSSLoginResultMessage(string u, bool s)
        {
            Username = u;
            IsSuccessful = s;
        }
    }

    public class WSSUpdateClientListMessage<T>
    {
        public List<T> products;

        public WSSUpdateClientListMessage()
        {
            products = new List<T>();
        }
        public WSSUpdateClientListMessage(List<T> p)
        {
            products = p;
        }
    }

}
