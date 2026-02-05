
namespace Client
{
    public static class Program
    {
       
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            ClientForm cf = new ClientForm();

            DatabaseProxy dbp = new DatabaseProxy(cf.UpdateProductList);
            MainClientController mcc = new MainClientController(dbp);
            ComClientController ccc = new ComClientController(mcc.UpdateDatabase, mcc.HandleSuccessfulLogin);
            cf.SetHandlePlaceBid(ccc.HandlePlaceBid);
            mcc.SetLoginDel(ccc.Login);
            mcc.SetPlaceBidDel(ccc.HandlePlaceBid);

            LoginForm loginForm = new LoginForm(mcc.Login);

            mcc.SetCloseLoginFormDel(loginForm.CloseLoginForm);
            mcc.SetOpenClientFormDel(cf.OpenForm);
            mcc.SetUpdateClientListFromServer(ccc.RequestClientList);
            mcc.SetFormUsername(cf.SetUsername);
            cf.SetHandlePlaceBid(mcc.HandlePlaceBid);
            
            cf.Show();
            cf.Hide();
            loginForm.Show();

            Application.Run();
        }
    }
}