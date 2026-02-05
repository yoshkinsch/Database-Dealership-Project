using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using Library;
using WebSocketSharp;
using WebSocketSharp.Server;

namespace Server
{
    // Delegates
    public delegate void MessageEvent(Socket socket, string msg);
    public delegate void SocketEvent(Socket socket);

    public class Socket : WebSocketBehavior
    {
        public event MessageEvent OnMessageEvent;
        public event SocketEvent OnOpenEvent;
        public event SocketEvent OnCloseEvent;

        /// <summary>
        /// User's username
        /// </summary>
        public string Username;

        protected override void OnOpen()
        {
            base.OnOpen();
            OnOpenEvent?.Invoke(this);
        }

        protected override void OnClose(CloseEventArgs e)
        {
            base.OnClose(e);
            OnCloseEvent?.Invoke(this);
        }

        protected override void OnMessage(MessageEventArgs e)
        {
            // Retrieve message from client
            string msg = e.Data;
            OnMessageEvent?.Invoke(this, msg);
        }

        public void SendMessage(string msg)
        {
            Send(msg);
        }
    }
}
