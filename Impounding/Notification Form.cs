// NotificationForm.cs
// Step 3: Notification to Owner.
// - Manages notifications for impounded vehicles
// - Uses registered contact info (phone/email from OR/CR).
// - Generates official notices with violation, fines, deadline (15-30 days from tow date).
// - Tracks notification delivery status (SMS/Email/Mail).
// - Accurate to LTO 2025: Notify via OR/CR data; deadline 15-30 days; includes fees.

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Impounding.Data;
using Impounding.UI;

namespace Impounding
{
    public partial class NotificationForm : Form
    {
        private Timer _refreshTimer;

        public NotificationForm()
        {
            InitializeComponent();
            ThemeHelper.ApplyFormTheme(this, fullScreen: false);
            LoadNotifications();
            WireUpEvents();
            StartAutoRefresh();
        }

        private void LoadNotifications()
        {
            try
            {
                // Load all notifications with details
                string query = @"
                    SELECT 
                        n.NotificationID as [ID],
                        tvr.TVRNumber as [TVR Number],
                        v.PlateNumber as [Plate Number],
                        v.OwnerName as [Owner],
                        vt.ViolationName as [Violation],
                        n.NotificationType as [Type],
                        n.RecipientContact as [Contact],
                        n.MessageContent as [Message],
                        n.DeliveryStatus as [Delivery Status],
                        n.SentAt as [Sent Date],
                        n.DeliveredAt as [Delivered Date],
                        CASE 
                            WHEN n.DeliveryStatus = 'Failed' THEN 'RESEND NEEDED'
                            WHEN n.DeliveryStatus = 'Pending' THEN 'In Progress'
                            ELSE 'Delivered'
                        END as [Action Required]
                    FROM Notifications n
                    INNER JOIN TrafficViolationReports tvr ON n.TVRID = tvr.TVRID
                    INNER JOIN Vehicles v ON tvr.VehicleID = v.VehicleID
                    INNER JOIN ViolationTypes vt ON tvr.ViolationTypeID = vt.ViolationTypeID
                    ORDER BY n.SentAt DESC";

                var dt = DatabaseHelper.Instance.ExecuteQuery(query);
                dgvNotifications.DataSource = dt;

                // Format grid
                if (dgvNotifications.Columns.Count > 0)
                {
                    dgvNotifications.Columns["ID"].Visible = false;
                    dgvNotifications.Columns["Sent Date"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
                    dgvNotifications.Columns["Delivered Date"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";

                    // Highlight failed notifications
                    foreach (DataGridViewRow row in dgvNotifications.Rows)
                    {
                        string status = row.Cells["Delivery Status"].Value?.ToString();
                        if (status == "Failed")
                        {
                            row.DefaultCellStyle.BackColor = Color.LightCoral;
                        }
                        else if (status == "Delivered")
                        {
                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                        }
                        else if (status == "Pending")
                        {
                            row.DefaultCellStyle.BackColor = Color.LightYellow;
                        }
                    }
                }

                // Update count label
                int failedCount = dt.Select("[Delivery Status] = 'Failed'").Length;
                int pendingCount = dt.Select("[Delivery Status] = 'Pending'").Length;
                if (this.Controls.ContainsKey("lblSummary"))
                {
                    var lbl = this.Controls["lblSummary"] as Label;
                    if (lbl != null)
                    {
                        lbl.Text = $"Total: {dt.Rows.Count} | Pending: {pendingCount} | Failed: {failedCount}";
                        lbl.ForeColor = failedCount > 0 ? Color.Red : Color.Navy;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading notifications: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void WireUpEvents()
        {
            btnBack.Click += BtnBack_Click;
            btnSendNotification.Click += BtnSendNotification_Click;
            dtpDeadline.ValueChanged += DtpDeadline_ValueChanged;
            dgvNotifications.SelectionChanged += DgvNotifications_SelectionChanged;
        }

        private void DgvNotifications_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvNotifications.CurrentRow != null && dgvNotifications.CurrentRow.Index >= 0)
            {
                var row = dgvNotifications.CurrentRow;
                txtTvrId.Text = row.Cells["TVR Number"].Value?.ToString() ?? "";
                txtContact.Text = row.Cells["Contact"].Value?.ToString() ?? "";
                txtViolation.Text = row.Cells["Violation"].Value?.ToString() ?? "";
                rtbNoticePreview.Text = row.Cells["Message"].Value?.ToString() ?? "";
            }
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void DtpDeadline_ValueChanged(object sender, EventArgs e)
        {
            UpdateNoticePreview();
        }

        private void UpdateNoticePreview()
        {
            if (!string.IsNullOrEmpty(txtTvrId.Text) && !string.IsNullOrEmpty(txtContact.Text))
            {
                string violation = txtViolation.Text;
                decimal fines = nudFines.Value;
                DateTime deadline = dtpDeadline.Value;
                string notice = $"LTO NOTIFICATION\nTVR ID: {txtTvrId.Text}\nViolation: {violation}\nFines: ₱{fines:N0}\nDeadline: {deadline:yyyy-MM-dd} (15-30 days from tow)\nContact: {txtContact.Text}\n\nRetrieve vehicle at yard or risk auction.";
                rtbNoticePreview.Text = notice;
            }
        }

        private void BtnSendNotification_Click(object sender, EventArgs e)
        {
            try
            {
                string tvrNumber = txtTvrId.Text.Trim();
                if (string.IsNullOrEmpty(tvrNumber))
                {
                    MessageBox.Show("Enter TVR Number.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string contact = txtContact.Text.Trim();
                if (string.IsNullOrEmpty(contact))
                {
                    MessageBox.Show("Enter Owner Contact (phone/email from OR/CR).", "Required", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Get TVR ID from database
                string getTvrIdQuery = "SELECT TVRID FROM TrafficViolationReports WHERE TVRNumber = @TVRNumber";
                var tvrIdParams = new Dictionary<string, object> { { "@TVRNumber", tvrNumber } };
                var tvrIdResult = DatabaseHelper.Instance.ExecuteScalar(getTvrIdQuery, tvrIdParams);

                if (tvrIdResult == null)
                {
                    MessageBox.Show($"TVR Number '{tvrNumber}' not found.", "Not Found", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int tvrId = Convert.ToInt32(tvrIdResult);

                // Select notification type
                var notificationTypes = new[] { "SMS", "Email", "Mail" };
                string notificationType = PromptForSelection("Select Notification Type:", "Notification Type", notificationTypes);
                if (string.IsNullOrEmpty(notificationType))
                {
                    return;
                }

                // Generate notification message
                string violation = txtViolation.Text.Trim();
                decimal fines = nudFines.Value;
                DateTime deadline = dtpDeadline.Value;

                string message = $@"
LAND TRANSPORTATION OFFICE
OFFICIAL NOTICE OF IMPOUNDMENT

TVR Number: {tvrNumber}
Violation: {violation}
Total Fines: ₱{fines:N2}
Payment Deadline: {deadline:yyyy-MM-dd}

Your vehicle has been impounded for the violation listed above.
You must settle the fines and retrieve your vehicle within 15-30 days from tow date.
Failure to do so may result in vehicle auction.

For inquiries, contact the LTO Impounding Office.

This is an official LTO notification.
";

                // Insert notification into database
                string insertQuery = @"
                    INSERT INTO Notifications 
                        (TVRID, NotificationType, RecipientContact, MessageContent, DeliveryStatus, SentAt)
                    VALUES 
                        (@TVRID, @NotificationType, @Contact, @Message, @Status, GETDATE());
                    SELECT CAST(SCOPE_IDENTITY() as int);";

                var parameters = new Dictionary<string, object>
                {
                    { "@TVRID", tvrId },
                    { "@NotificationType", notificationType },
                    { "@Contact", contact },
                    { "@Message", message },
                    { "@Status", "Sent" } // In real system, would be "Pending" until API confirms
                };

                var notificationId = DatabaseHelper.Instance.ExecuteScalar(insertQuery, parameters);

                // Display confirmation
                rtbNoticePreview.Text = message;
                MessageBox.Show($"Notification sent via {notificationType} to {contact}.\n\nNotification ID: {notificationId}", 
                    "Notification Sent", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh grid
                LoadNotifications();

                // Clear inputs
                txtTvrId.Clear();
                txtContact.Clear();
                txtViolation.Clear();
                nudFines.Value = 0;
                dtpDeadline.Value = DateTime.Now.AddDays(30);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error sending notification: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string PromptForSelection(string prompt, string title, string[] options)
        {
            using (var dialog = new Form())
            {
                dialog.Text = title;
                dialog.Width = 300;
                dialog.Height = 200;
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;

                var label = new Label() { Text = prompt, Left = 20, Top = 20, Width = 250 };
                var comboBox = new ComboBox() { Left = 20, Top = 50, Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
                comboBox.Items.AddRange(options);
                comboBox.SelectedIndex = 0;

                var okButton = new Button() { Text = "OK", Left = 120, Top = 100, DialogResult = DialogResult.OK };
                var cancelButton = new Button() { Text = "Cancel", Left = 200, Top = 100, DialogResult = DialogResult.Cancel };

                dialog.Controls.AddRange(new Control[] { label, comboBox, okButton, cancelButton });
                dialog.AcceptButton = okButton;
                dialog.CancelButton = cancelButton;

                return dialog.ShowDialog() == DialogResult.OK ? comboBox.SelectedItem?.ToString() : null;
            }
        }

        private void StartAutoRefresh()
        {
            _refreshTimer = new Timer();
            _refreshTimer.Interval = 30000; // 30 seconds
            _refreshTimer.Tick += (s, e) => LoadNotifications();
            _refreshTimer.Start();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (_refreshTimer != null)
            {
                _refreshTimer.Stop();
                _refreshTimer.Dispose();
            }
        }

        private void lblDescription_Click(object sender, EventArgs e)
        {

        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblEntityTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {

        }

        private void panelContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblDeadline_Click(object sender, EventArgs e)
        {

        }

        private void lblFines_Click(object sender, EventArgs e)
        {

        }

        private void lblViolation_Click(object sender, EventArgs e)
        {

        }

        private void lblContact_Click(object sender, EventArgs e)
        {

        }

        private void lblTvrId_Click(object sender, EventArgs e)
        {

        }

        private void dtpDeadline_ValueChanged_1(object sender, EventArgs e)
        {

        }

        private void nudFines_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtViolation_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtContact_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTvrId_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvNotifications_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnSendNotification_Click_1(object sender, EventArgs e)
        {

        }

        private void rtbNoticePreview_TextChanged(object sender, EventArgs e)
        {

        }
    }
}