using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Impounding.Data;
using Impounding.Models;
using Impounding.UI;

namespace Impounding
{
    public partial class LoginForm : Form
    {
        private int _loginAttempts = 0;
        private const int MAX_LOGIN_ATTEMPTS = 3;

        public LoginForm()
        {
            InitializeComponent();
            InitializeLoginForm();
        }

        private void InitializeLoginForm()
        {
            // Test database connection on load
            this.Load += LoginForm_Load;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Test database connection
                string errorMessage;
                bool isConnected = DatabaseHelper.Instance.TestConnection(out errorMessage);

                if (!isConnected)
                {
                    MessageBox.Show(
                        $"Database connection warning:\n\n{errorMessage}\n\nYou can still try to login. If login fails, check your connection string in App.config and ensure SQL Server is running.",
                        "Database Connection Warning",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    lblStatus.Text = "DB connection warning - Try login anyway";
                    lblStatus.ForeColor = Color.Orange;
                    btnLogin.Enabled = true; // Allow user to try anyway
                }
                else
                {
                    lblStatus.Text = "Ready to login";
                    lblStatus.ForeColor = Color.Green;
                    btnLogin.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error initializing login form:\n\n{ex.Message}",
                    "Initialization Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate inputs
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text;

                if (string.IsNullOrEmpty(username))
                {
                    MessageBox.Show("Please enter your username.", "Required Field", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUsername.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Please enter your password.", "Required Field", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                    return;
                }

                // Check max login attempts
                if (_loginAttempts >= MAX_LOGIN_ATTEMPTS)
                {
                    MessageBox.Show(
                        $"Maximum login attempts ({MAX_LOGIN_ATTEMPTS}) exceeded.\nPlease contact your administrator.",
                        "Access Denied",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                // Show loading
                lblStatus.Text = "Authenticating...";
                lblStatus.ForeColor = Color.Blue;
                btnLogin.Enabled = false;
                this.Cursor = Cursors.WaitCursor;

                // Query database for user
                string query = "SELECT * FROM Users WHERE Username = @Username AND IsActive = 1";
                var parameters = new Dictionary<string, object>
                {
                    { "@Username", username }
                };

                DataTable dt = DatabaseHelper.Instance.ExecuteQuery(query, parameters);

                if (dt.Rows.Count == 0)
                {
                    // User not found
                    _loginAttempts++;
                    lblStatus.Text = "Invalid credentials";
                    lblStatus.ForeColor = Color.Red;
                    MessageBox.Show(
                        "Invalid username or password.\nPlease try again.",
                        "Login Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                DataRow userRow = dt.Rows[0];
                string storedPasswordHash = userRow["PasswordHash"].ToString();

                // Verify password
                // NOTE: This is a simple comparison for demo. In production, use BCrypt!
                // bool isValidPassword = BCrypt.Net.BCrypt.Verify(password, storedPasswordHash);
                bool isValidPassword = (password == storedPasswordHash);

                if (!isValidPassword)
                {
                    _loginAttempts++;
                    lblStatus.Text = "Invalid credentials";
                    lblStatus.ForeColor = Color.Red;
                    MessageBox.Show(
                        $"Invalid username or password.\nAttempts remaining: {MAX_LOGIN_ATTEMPTS - _loginAttempts}",
                        "Login Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                // Login successful - Update last login date
                DatabaseHelper.Instance.ExecuteNonQuery(
                    "UPDATE Users SET LastLoginDate = GETDATE() WHERE UserID = @UserID",
                    new Dictionary<string, object> { { "@UserID", userRow["UserID"] } }
                );

                // Store user in session
                SessionManager.CurrentUser = new User
                {
                    UserID = Convert.ToInt32(userRow["UserID"]),
                    Username = userRow["Username"].ToString(),
                    FullName = userRow["FullName"].ToString(),
                    Email = userRow["Email"].ToString(),
                    ContactNumber = userRow["ContactNumber"].ToString(),
                    EntityType = userRow["EntityType"].ToString(),
                    LocationAssignment = userRow["LocationAssignment"].ToString(),
                    IsActive = Convert.ToBoolean(userRow["IsActive"]),
                    CreatedDate = Convert.ToDateTime(userRow["CreatedDate"]),
                    LastLoginDate = DateTime.Now
                };

                // Log audit
                DatabaseHelper.Instance.LogAudit(
                    "Users",
                    SessionManager.CurrentUser.UserID,
                    "LOGIN",
                    SessionManager.CurrentUser.UserID,
                    SessionManager.CurrentUser.EntityType,
                    null,
                    $"User {SessionManager.CurrentUser.Username} logged in",
                    null,
                    Environment.MachineName
                );

                lblStatus.Text = "Login successful!";
                lblStatus.ForeColor = Color.Green;

                // Show success message
                MessageBox.Show(
                    $"Welcome, {SessionManager.CurrentUser.FullName}!\n\nEntity: {SessionManager.CurrentUser.EntityType}",
                    "Login Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Open main dashboard
                this.Hide();
                MainDashboardForm dashboard = new MainDashboardForm();
                dashboard.FormClosed += (s, args) => this.Close();
                dashboard.ShowDialog();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Login error";
                lblStatus.ForeColor = Color.Red;
                MessageBox.Show(
                    $"An error occurred during login:\n\n{ex.Message}\n\nPlease contact your administrator.",
                    "Login Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
                this.Cursor = Cursors.Default;
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "Are you sure you want to exit?",
                "Exit Application",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void TxtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow Enter key to trigger login
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                BtnLogin_Click(sender, e);
            }
        }

        private void LnkForgotPassword_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "To reset your password, please contact your system administrator.\n\nAdmin Email: admin@lto.gov.ph\nPhone: (02) 8555-1234",
                "Password Reset",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void LoginForm_Load_1(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click_1(object sender, EventArgs e)
        {

        }
    }
}
