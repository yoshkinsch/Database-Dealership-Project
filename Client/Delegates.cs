using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client
{
    // Client form calls the below to place bid
    public delegate void HandlePlaceBid(IProduct product, double bid);

    // Comm Control calls this in order to update the list in the database
    public delegate void UpdateDatabase(List<IProduct> products, IAccount account = null);

    // Comm Control calls below to update the form's list
    public delegate void UpdateProductList(List<IProduct> products);

    // Comm Controller calls this when it recieves a successful login message
    public delegate void HandleSuccessfulLogin();

    // Main Client Controller way to open and close forms
    public delegate void CloseForm();
    public delegate void OpenForm();

    // Requests a message from the server
    public delegate void RequestFromServer();

    // Sets a user's username
    public delegate void SetUsername(string username);
}
