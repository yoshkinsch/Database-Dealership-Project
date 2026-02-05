using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WebSocketSharp;
using Library;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using System.Xml;
using System.Windows.Forms;

namespace Client
{
    /// <summary>
    /// Controller that handles communication with the server through a websocket
    /// </summary>
    public class ComClientController
    {  
        /// <summary>
        /// Delegates/Websocket declarations
        /// </summary>
        private WebSocket ws; 
        private UpdateDatabase UpdateDbDel;
        private HandleSuccessfulLogin successfulLogin;

        private readonly JsonSerializerOptions _jsonSerializerOptions = new JsonSerializerOptions()
        {
            IncludeFields = true,
            
        };

        /// <summary>
        /// ComClientController constructor
        /// </summary>
        /// <param name="updateDbDel"></param>
        /// <param name="successfulLoginDel"></param>
        public ComClientController(UpdateDatabase updateDbDel, HandleSuccessfulLogin successfulLoginDel)
        {
            UpdateDbDel = updateDbDel;
            successfulLogin = successfulLoginDel;

            ws = new WebSocket("ws://127.0.0.1:8001/bid");
            ws.OnMessage += (sender, e) => { OnMessage(e.Data); };
            ws.OnError += (sender, e) => { OnError(e.Exception, e.Message); };
            ws.OnClose += (sender, e) => { OnClose(e.Code, e.Reason); };

            ws.Connect();
        }

        /// <summary>
        /// Display error
        /// </summary>
        /// <param name="e"></param>
        /// <param name="message"></param>
        private void OnError(Exception e, string message)
        {
            MessageBox.Show("Bad error!\n " + message);
        }

        /// <summary>
        /// Sends a server needs to start first error message
        /// </summary>
        /// <param name="code"></param>
        /// <param name="reason"></param>
        private void OnClose(ushort code, string reason)
        {
            MessageBox.Show("You must start the server!\n " + reason);
            System.Environment.Exit(code);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="msg"></param>
        private void OnMessage(string msg)
        {
            WSSLoginResultMessage? m1 = TryDeserializeWSSLoginResultMessage(msg);
            if (m1 != null && m1.IsSuccessful)
            {
                // Login is successful
                successfulLogin();
                return;
            }

            WSSUpdateClientListMessage<ProxyProduct>? m2 = TryDeserializeWSSUpdateClientListMessage(msg);
            if (m2 != null)
            {
                // Update Client list is successful
                List<IProduct> products = m2.products.ToList<IProduct>();
                UpdateDbDel(products);
            }
        }

        /// <summary>
        /// Handles client login
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public bool Login(string username, string password)
        {
            string stuff = JsonSerializer.Serialize(new WSSLoginAttemptMessage(username, password), _jsonSerializerOptions);
            
            ws.Send(stuff);

            return true;
        }

        /// <summary>
        /// Sends a request to the server for the client list
        /// </summary>
        public void RequestClientList()
        {
            string stuff = JsonSerializer.Serialize(WSSRequestType.UpdateClientList, _jsonSerializerOptions);

            ws.Send(stuff);
        }

        /// <summary>
        /// Handles placing a bid
        /// </summary>
        /// <param name="product"></param>
        /// <param name="bid"></param>
        public void HandlePlaceBid(IProduct product, double bid)
        {
            string stuff = JsonSerializer.Serialize(new WSSClientPlaceItemBid<IProduct>(product, bid), _jsonSerializerOptions);
            ws.Send(stuff);
        }

        /// <summary>
        /// Deserializes a message
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        private WSSLoginResultMessage? TryDeserializeWSSLoginResultMessage(string msg)
        {
            try
            {
                WSSLoginResultMessage? m = JsonSerializer.Deserialize<WSSLoginResultMessage>(msg, _jsonSerializerOptions);
                return m;
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// Deserializes a proxy message
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        private WSSUpdateClientListMessage<ProxyProduct>? TryDeserializeWSSUpdateClientListMessage(string msg)
        {
            try
            {
                WSSUpdateClientListMessage<ProxyProduct>? m = JsonSerializer.Deserialize<WSSUpdateClientListMessage<ProxyProduct>>(msg, _jsonSerializerOptions);
                return m;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
