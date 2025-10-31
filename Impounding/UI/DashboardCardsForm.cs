using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Impounding.Data;
using Impounding.UI;

namespace Impounding
{
    public class DashboardCardsForm : Form
    {
        private Impounding.UI.StatCard _cardTVRs;
        private Impounding.UI.StatCard _cardImpoundments;
        private Impounding.UI.StatCard _cardPayments;
        private Impounding.UI.StatCard _cardRevenue;

        public DashboardCardsForm()
        {
            Text = "Dashboard";
            ThemeHelper.ApplyFormTheme(this, fullScreen: true);
            BuildLayout();
            LoadStats();
        }

        private void BuildLayout()
        {
            BackColor = AppColors.BackgroundLight;

            var header = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = AppColors.DarkBlue, Padding = new Padding(20, 18, 20, 18) };
            header.Controls.Add(new Label { Text = "Operational Dashboard", AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI", 16F, FontStyle.Bold) });
            Controls.Add(header);

            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = AppColors.BackgroundLight,
                ColumnCount = 4,
                RowCount = 2,
            };
            for (int i = 0; i < 4; i++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            for (int r = 0; r < 2; r++) grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 160));

            _cardTVRs = new Impounding.UI.StatCard { Title = "TVRs Today", Subtext = "Traffic Violation Reports", CardColor = AppColors.CardBlue };
            _cardImpoundments = new Impounding.UI.StatCard { Title = "Active Impoundments", Subtext = "Vehicles impounded", CardColor = AppColors.CardBlueDark };
            _cardPayments = new Impounding.UI.StatCard { Title = "Pending Payments", Subtext = "Awaiting settlement", CardColor = AppColors.CardGray };
            _cardRevenue = new Impounding.UI.StatCard { Title = "Revenue Today", Subtext = "Total collected", CardColor = AppColors.PrimaryBlue };

            grid.Controls.Add(_cardTVRs, 0, 0);
            grid.Controls.Add(_cardImpoundments, 1, 0);
            grid.Controls.Add(_cardPayments, 2, 0);
            grid.Controls.Add(_cardRevenue, 3, 0);

            Controls.Add(grid);
        }

        private void LoadStats()
        {
            try
            {
                var outputParams = new List<string> { "@TotalTVRsToday", "@TotalImpoundmentsActive", "@TotalPendingPayments", "@TotalRevenueToday" };
                var results = DatabaseHelper.Instance.ExecuteStoredProcedureWithOutput("sp_GetDashboardStatistics", null, outputParams);

                int totalTVRsToday = results.ContainsKey("@TotalTVRsToday") ? Convert.ToInt32(results["@TotalTVRsToday"]) : 0;
                int totalImpoundments = results.ContainsKey("@TotalImpoundmentsActive") ? Convert.ToInt32(results["@TotalImpoundmentsActive"]) : 0;
                int pendingPayments = results.ContainsKey("@TotalPendingPayments") ? Convert.ToInt32(results["@TotalPendingPayments"]) : 0;
                decimal revenueToday = results.ContainsKey("@TotalRevenueToday") ? Convert.ToDecimal(results["@TotalRevenueToday"]) : 0m;

                _cardTVRs.Value = totalTVRsToday.ToString();
                _cardImpoundments.Value = totalImpoundments.ToString();
                _cardPayments.Value = pendingPayments.ToString();
                _cardRevenue.Value = $"₱{revenueToday:N2}";
            }
            catch { /* ignore to keep UI responsive */ }
        }
    }
}
