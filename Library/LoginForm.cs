using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library
{
    /// <summary>
    /// Delegates for opening/closing the LoginForm
    /// </summary>
    public delegate void OpenForm();
    public delegate void CloseForm();

    /// <summary>
    /// Login form
    /// </summary>
    public partial class LoginForm : Form
    {
        // Login delegate
        private LoginDelegate LoginDel;

        /// <summary>
        /// LoginForm constructor
        /// </summary>
        /// <param name="loginDel"></param>
        public LoginForm(LoginDelegate loginDel)
        {
            InitializeComponent();
            LoginDel = loginDel;
        }

        /// <summary>
        /// Form OnClosed handler
        /// </summary>
        /// <param name="e"></param>
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            Application.Exit();
        }

        /// <summary>
        /// Form Close handler
        /// </summary>
        public void CloseLoginForm(){ Invoke(new Action(() => Hide())); }

        /// <summary>
        /// Event handler for clicking the Login button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void EventHandlerLoginButton(object sender, EventArgs e)
        {
            string username = UxUsername.Text;
            string password = UxPassword.Text;
            if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
            {
                LoginDel(username, password);
            }
        }

        /// <summary>
        /// Handles when the username and password textboxes are changed
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HandleTextBoxTextChanged(object sender, EventArgs e)
        {
            // Check if both username and password textboxes have stuff in them
            bool areCredentialsEntered = !string.IsNullOrEmpty(UxUsername.Text) && !string.IsNullOrEmpty(UxPassword.Text);

            // Enable based on whether both credentials are entered
            UxLoginButton.Enabled = areCredentialsEntered;
        }
    }
}
