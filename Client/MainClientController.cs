using Library;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library;

namespace Client
{
    /// <summary>
    /// Main client logic that communicates with the client delegates and proxies
    /// </summary>
    public class MainClientController 
    {
        // Delegates/proxies
        private LoginDelegate LoginDel;
        private RequestFromServer updateClientListFromServer;
        private SetUsername setUsername;
        private HandlePlaceBid PlaceBidDel;
        private CloseForm closeLoginForm;
        private OpenForm openClientForm;
        private IDB Interface; 

        /// <summary>
        /// MainClientController constructor
        /// </summary>
        /// <param name="database"></param>
        public MainClientController(IDB database){ Interface = database; }
        
        /// <summary>
        /// Handles login
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public bool Login(string username, string password)
        {
            LoginDel(username, password);
            setUsername(username);

            return true;
        }

        /// <summary>
        /// Handles successful login case
        /// </summary>
        public void HandleSuccessfulLogin()
        {
            closeLoginForm();
            openClientForm();

            updateClientListFromServer();
        }

        /// <summary>
        /// Handles a client placing a bid
        /// </summary>
        /// <param name="product"></param>
        /// <param name="bid"></param>
        public void HandlePlaceBid(IProduct product, double bid){ PlaceBidDel(product, bid); }

        /// <summary>
        /// Updates the product list avaiable to the client to bid on
        /// </summary>
        /// <param name="products"></param>
        /// <param name="account"></param>
        public void UpdateDatabase(List<IProduct> products, IAccount account = null){ Interface.Product = products; }

        /// <summary>
        /// Login delegate
        /// </summary>
        /// <param name="login"></param>
        public void SetLoginDel(LoginDelegate login){ LoginDel = login; }

        /// <summary>
        /// Place bid delegate
        /// </summary>
        /// <param name="handleBid"></param>
        public void SetPlaceBidDel(HandlePlaceBid handleBid){ PlaceBidDel = handleBid; }

        /// <summary>
        /// CloseLoginForm delegate
        /// </summary>
        /// <param name="closeForm"></param>
        public void SetCloseLoginFormDel(CloseForm closeForm){ closeLoginForm = closeForm; }

        /// <summary>
        /// OpenClientForm delegate
        /// </summary>
        /// <param name="openForm"></param>
        public void SetOpenClientFormDel(OpenForm openForm){ openClientForm = openForm; }

        /// <summary>
        /// Updates the client list from server
        /// </summary>
        /// <param name="requestFromServer"></param>
        public void SetUpdateClientListFromServer(RequestFromServer requestFromServer){ updateClientListFromServer = requestFromServer; }

        /// <summary>
        /// Sets a client's username
        /// </summary>
        /// <param name="setUsername"></param>
        public void SetFormUsername(SetUsername setUsername){ this.setUsername = setUsername; }
    }
}
