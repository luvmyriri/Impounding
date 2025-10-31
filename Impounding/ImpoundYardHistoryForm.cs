// ImpoundYardHistoryForm.cs
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Impounding.Data;
using Impounding.UI;

namespace Impounding
{
    public partial class ImpoundYardHistoryForm : Form
    {
        public ImpoundYardHistoryForm()
        {
            InitializeComponent();
            ThemeHelper.ApplyFormTheme(this, fullScreen: false);
            InitializeForm();
            WireEvents();
        }

        private void InitializeForm()
        {
            if (!SessionManager.ValidateSession())
            {
                MessageBox.Show("Session expired.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            lblHeader.Text = "Impound Yard History";
            dtFrom.Value = DateTime.Today.AddMonths(-1);
            dtTo.Value = DateTime.Today;
            LoadYards();
            LoadHistory();
        }

        private void WireEvents()
        {
            btnBack.Click += (s, e) => Close();
            btnRefresh.Click += (s, e) => LoadHistory();
            btnExport.Click += (s, e) => ExportCsv();
            cmbYard.SelectedIndexChanged += (s, e) => LoadHistory();
            cmbStatus.SelectedIndexChanged += (s, e) => LoadHistory();
            dtFrom.ValueChanged += (s, e) => LoadHistory();
            dtTo.ValueChanged += (s, e) => LoadHistory();
        }

        private void LoadYards()
        {
            try
            {
                var dt = DatabaseHelper.Instance.ExecuteQuery(
                    "SELECT 0 AS ImpoundYardID, 'All Yards' AS YardName UNION ALL SELECT ImpoundYardID, YardName FROM ImpoundYards ORDER BY YardName");
                cmbYard.DataSource = dt;
                cmbYard.ValueMember = "ImpoundYardID";
                cmbYard.DisplayMember = "YardName";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading yards: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadHistory()
        {
            try
            {
                int yardId = Convert.ToInt32((cmbYard.SelectedValue ?? 0));
                string status = (cmbStatus.SelectedItem?.ToString() ?? "All");
                var p = new Dictionary<string, object>
                {
                    {"@From", dtFrom.Value.Date},
                    {"@To", dtTo.Value.Date},
                    {"@YardID", yardId},
                    {"@Status", status}
                };

                string q = @"SELECT i.ImpoundmentID AS [ID], i.ImpoundNumber AS [Impound #],
                                    y.YardName AS [Yard], v.PlateNumber AS [Plate],
                                    vt.ViolationName AS [Violation],
                                    i.TowDate AS [Towed On],
                                    ISNULL(i.ActualReleaseDate, NULL) AS [Released On],
                                    i.Status AS [Status],
                                    i.TowingFee AS [Tow Fee], i.StorageFeePerDay AS [Storage/Day],
                                    DATEDIFF(DAY, i.TowDate, ISNULL(i.ActualReleaseDate, GETDATE())) AS [Days]
                             FROM Impoundments i
                             INNER JOIN ImpoundYards y ON i.ImpoundYardID = y.ImpoundYardID
                             INNER JOIN Vehicles v ON i.VehicleID = v.VehicleID
                             INNER JOIN TrafficViolationReceipts t ON i.TVRID = t.TVRID
                             INNER JOIN ViolationTypes vt ON t.ViolationTypeID = vt.ViolationTypeID
                             WHERE i.TowDate >= @From AND i.TowDate < DATEADD(DAY,1,@To)
                               AND (@YardID = 0 OR i.ImpoundYardID = @YardID)
                               AND (@Status = 'All' OR i.Status = @Status)
                             ORDER BY i.TowDate DESC";

                var dt = DatabaseHelper.Instance.ExecuteQuery(q, p);
                dgvHistory.DataSource = dt;
                if (dgvHistory.Columns["ID"] != null)
                    dgvHistory.Columns["ID"].Visible = false;

                // Stats
                int total = dt.Rows.Count;
                int active = 0, released = 0;
                double avgDays = 0;
                foreach (DataRow r in dt.Rows)
                {
                    string st = (r["Status"]?.ToString() ?? "");
                    if (st == "Active") active++; else if (st == "Released") released++;
                    avgDays += Convert.ToInt32(r["Days"]);
                }
                if (total > 0) avgDays /= total; else avgDays = 0;

                lblTotals.Text = $"Total: {total} | Active: {active} | Released: {released} | Avg Days: {avgDays:0.0}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading history: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportCsv()
        {
            var dt = dgvHistory.DataSource as DataTable;
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var sfd = new SaveFileDialog { Filter = "CSV Files (*.csv)|*.csv", FileName = "impound_yard_history.csv" })
            {
                if (sfd.ShowDialog() != DialogResult.OK) return;
                var sb = new StringBuilder();
                // headers
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    sb.Append('"').Append(dt.Columns[i].ColumnName.Replace("\"","'")) .Append('"');
                }
                sb.AppendLine();
                // rows
                foreach (DataRow row in dt.Rows)
                {
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        if (i > 0) sb.Append(',');
                        var val = row[i]?.ToString() ?? "";
                        sb.Append('"').Append(val.Replace("\"","'")) .Append('"');
                    }
                    sb.AppendLine();
                }
                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Exported successfully.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
