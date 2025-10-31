// MainDashboardForm.cs
// Central hub connecting all entity forms and process flow.
// - Buttons to launch each specific form (LGU, LTO, PNP, MMDA, LTFRB, Towing).
// - Additional button for Process Flow simulation.
// - New: Button for Violation Detection & Ticketing simulation.
// - Forms open as modal dialogs (ShowDialog) for focused interaction.
// - Consistent styling with Navy header.
// - In production, add user auth, logging, or shared DB context.

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using Impounding.Data;
using Impounding.UI;
using Impounding.Views;

namespace Impounding
{
    public partial class MainDashboardForm : Form
    {
        private Timer _refreshTimer;

        public MainDashboardForm()
        {
            InitializeComponent();
            InitializeDashboard();
            WireUpEvents();
            LoadDashboardStatistics();
            StartAutoRefresh();
            // Ensure default view loads
            try { ShowInContent(new DashboardView()); } catch { }
        }

        private void InitializeDashboard()
        {
            // Validate session
            if (!SessionManager.ValidateSession())
            {
                MessageBox.Show("Your session has expired. Please login again.", "Session Expired", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            // Display logged-in user info
            this.Text = $"LTO Impounding System - {SessionManager.GetCurrentUserDisplay()}";

            // Add status bar if it exists
            if (this.Controls.ContainsKey("statusStrip"))
            {
                var statusStrip = this.Controls["statusStrip"] as StatusStrip;
                if (statusStrip != null)
                {
                    var lblUser = new ToolStripStatusLabel($"User: {SessionManager.CurrentUser.FullName}");
                    var lblEntity = new ToolStripStatusLabel($"Entity: {SessionManager.CurrentUser.EntityType}");
                    var lblTime = new ToolStripStatusLabel($"Login: {SessionManager.LoginTime:yyyy-MM-dd HH:mm}");
                    
                    statusStrip.Items.Add(lblUser);
                    statusStrip.Items.Add(new ToolStripSeparator());
                    statusStrip.Items.Add(lblEntity);
                    statusStrip.Items.Add(new ToolStripSeparator());
                    statusStrip.Items.Add(lblTime);
                }
            }
        }

        private void LoadDashboardStatistics()
        {
            try
            {
                // Call stored procedure to get dashboard statistics
                var outputParams = new List<string> { "@TotalTVRsToday", "@TotalImpoundmentsActive", "@TotalPendingPayments", "@TotalRevenueToday" };
                var results = DatabaseHelper.Instance.ExecuteStoredProcedureWithOutput("sp_GetDashboardStatistics", null, outputParams);

                int totalTVRsToday = results.ContainsKey("@TotalTVRsToday") ? Convert.ToInt32(results["@TotalTVRsToday"]) : 0;
                int totalImpoundments = results.ContainsKey("@TotalImpoundmentsActive") ? Convert.ToInt32(results["@TotalImpoundmentsActive"]) : 0;
                int pendingPayments = results.ContainsKey("@TotalPendingPayments") ? Convert.ToInt32(results["@TotalPendingPayments"]) : 0;
                decimal revenueToday = results.ContainsKey("@TotalRevenueToday") ? Convert.ToDecimal(results["@TotalRevenueToday"]) : 0m;

                // Update labels if they exist (legacy)
                UpdateStatLabel("lblTVRsToday", $"TVRs Today: {totalTVRsToday}");
                UpdateStatLabel("lblActiveImpoundments", $"Active Impoundments: {totalImpoundments}");
                UpdateStatLabel("lblPendingPayments", $"Pending Payments: {pendingPayments}");
                UpdateStatLabel("lblRevenueToday", $"Revenue Today: ₱{revenueToday:N2}");

                // Update title with live stats
                this.Text = $"LTO Impounding System - {SessionManager.GetCurrentUserDisplay()} | TVRs: {totalTVRsToday} | Impounded: {totalImpoundments}";
            }
            catch (Exception ex)
            {
                // Silently fail - statistics are nice-to-have
                System.Diagnostics.Debug.WriteLine($"Error loading statistics: {ex.Message}");
            }
        }

        private void UpdateStatLabel(string labelName, string text)
        {
            if (this.Controls.ContainsKey(labelName))
            {
                var label = this.Controls[labelName] as Label;
                if (label != null)
                {
                    label.Text = text;
                    label.ForeColor = Color.Navy;
                    label.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                }
            }
        }

        private void StartAutoRefresh()
        {
            // Refresh statistics every 30 seconds
            _refreshTimer = new Timer();
            _refreshTimer.Interval = 30000; // 30 seconds
            _refreshTimer.Tick += (s, e) => LoadDashboardStatistics();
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

        private void WireUpEvents()
        {
            var sb = this.sidebar; // may be named differently if re-added
            if (sb == null)
            {
                // Try to find a SidebarControl in the sidebar panel
                foreach (Control c in panelSidebar.Controls)
                {
                    if (c is Impounding.UI.SidebarControl found)
                    {
                        sb = found; break;
                    }
                }
            }

            if (sb != null)
            {
                sb.DashboardClicked -= btnDashboard_Click;
                sb.ViolationClicked -= btnViolationDetection_Click;
                sb.TowingClicked -= btnTowing_Click_1;
                sb.SettlementClicked -= btnSettlement_Click;
                sb.RetrievalClicked -= btnRetrieval_Click;
                sb.PostRetrievalClicked -= btnPostRetrieval_Click;
                sb.HistoryClicked -= btnImpoundYardHistory_Click;

                sb.DashboardClicked += btnDashboard_Click;
                sb.ViolationClicked += btnViolationDetection_Click;
                sb.TowingClicked += btnTowing_Click_1;
                sb.SettlementClicked += btnSettlement_Click;
                sb.RetrievalClicked += btnRetrieval_Click;
                sb.PostRetrievalClicked += btnPostRetrieval_Click;
                sb.HistoryClicked += btnImpoundYardHistory_Click;
            }
        }

        // sidebar load handler already exists in Designer wiring; avoid duplicates

        private void HandleLogout(object sender, EventArgs e)
        {
            try
            {
                SessionManager.Logout();
            }
            catch {}
            this.Hide();
            using (var login = new LoginForm())
            {
                login.ShowDialog();
            }
            this.Close();
        }

        // Host views (UserControls) inside panelContent to emulate website-like navigation
        private void ShowInContent(Control view)
        {
            if (view == null) return;
            view.Dock = DockStyle.Fill;
            panelContent.Controls.Clear();
            panelContent.Controls.Add(view);
            view.Show();
        }

        private void btnRetrieval_Click(object sender, EventArgs e)
        {
            ShowInContent(new RetrievalView());
        }

        private void btnPostRetrieval_Click(object sender, EventArgs e)
        {
            ShowInContent(new PostRetrievalView());
        }

        private void btnSettlement_Click(object sender, EventArgs e)
        {
            ShowInContent(new SettlementView());
        }

        private void btnTowing_Click_1(object sender, EventArgs e)
        {
            ShowInContent(new TowingToImpoundView());
        }

        private void btnViolationDetection_Click(object sender, EventArgs e)
        {
            ShowInContent(new ViolationDetectionView());
        }

        private void btnProcessFlow_Click(object sender, EventArgs e)
        {

        }

        private void btnYardHistory_Click(object sender, EventArgs e)
        {
            ShowInContent(new ImpoundYardHistoryView());
        }

        private void btnImpoundYardHistory_Click(object sender, EventArgs e)
        {
            ShowInContent(new ImpoundYardHistoryView());
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowInContent(new DashboardView());
        }

        private void sidebar_Load(object sender, EventArgs e)
        {

        }
    }
}
