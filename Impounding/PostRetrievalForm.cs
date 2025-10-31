// PostRetrievalForm.cs
// Step 6: Post-Retrieval Compliance and Appeals.
// - Tracks compliance items after vehicle retrieval
// - Monitors registration deadlines and vehicle status
// - Appeal filing: Within 15 days; generates appeal form.
// - Updates status to "Compliant" or "Non-Compliant".
// - Accurate to LTO 2025: Comply within deadlines; appeals at LTO within 15 days.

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
    public partial class PostRetrievalForm : Form
    {
        private Timer _refreshTimer;

        public PostRetrievalForm()
        {
            InitializeComponent();
            ThemeHelper.ApplyFormTheme(this, fullScreen: false);
            LoadPostRetrievalItems();
            WireUpEvents();
            StartAutoRefresh();
        }

        private void LoadPostRetrievalItems()
        {
            try
            {
                // Load all retrieved vehicles for compliance tracking
                string query = @"
                    SELECT 
                        pr.PostRetrievalID as [ID],
                        tvr.TVRNumber as [TVR Number],
                        v.PlateNumber as [Plate Number],
                        vt.ViolationName as [Original Violation],
                        pr.ComplianceItem as [Compliance Item],
                        pr.ComplianceStatus as [Status],
                        pr.DeadlineDate as [Deadline],
                        CASE 
                            WHEN pr.DeadlineDate < GETDATE() AND pr.ComplianceStatus = 'Pending' THEN 'OVERDUE'
                            ELSE 'On Time'
                        END as [Urgency],
                        pr.Notes as [Notes],
                        pr.UpdatedAt as [Last Updated]
                    FROM PostRetrieval pr
                    INNER JOIN Retrievals r ON pr.RetrievalID = r.RetrievalID
                    INNER JOIN Impoundments i ON r.ImpoundmentID = i.ImpoundmentID
                    INNER JOIN TrafficViolationReports tvr ON i.TVRID = tvr.TVRID
                    INNER JOIN Vehicles v ON tvr.VehicleID = v.VehicleID
                    INNER JOIN ViolationTypes vt ON tvr.ViolationTypeID = vt.ViolationTypeID
                    ORDER BY 
                        CASE WHEN pr.ComplianceStatus = 'Pending' THEN 0 ELSE 1 END,
                        pr.DeadlineDate ASC";

                var dt = DatabaseHelper.Instance.ExecuteQuery(query);
                dgvCompliances.DataSource = dt;

                // Format grid
                if (dgvCompliances.Columns.Count > 0)
                {
                    dgvCompliances.Columns["ID"].Visible = false;
                    dgvCompliances.Columns["Deadline"].DefaultCellStyle.Format = "yyyy-MM-dd";
                    dgvCompliances.Columns["Last Updated"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";

                    // Highlight overdue items
                    foreach (DataGridViewRow row in dgvCompliances.Rows)
                    {
                        if (row.Cells["Urgency"].Value?.ToString() == "OVERDUE")
                        {
                            row.DefaultCellStyle.BackColor = Color.LightCoral;
                        }
                        else if (row.Cells["Status"].Value?.ToString() == "Compliant")
                        {
                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                        }
                    }
                }

                // Update count label
                int pendingCount = dt.Select("Status = 'Pending'").Length;
                int overdueCount = dt.Select("Urgency = 'OVERDUE'").Length;
                if (lblSummary != null)
                {
                    lblSummary.Text = $"Total Items: {dt.Rows.Count} | Pending: {pendingCount} | Overdue: {overdueCount}";
                    lblSummary.ForeColor = overdueCount > 0 ? Color.Red : Color.Navy;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading post-retrieval items: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void WireUpEvents()
        {
            btnBack.Click += BtnBack_Click;
            btnUpdateCompliance.Click += BtnUpdateCompliance_Click;
            cbAppeal.CheckedChanged += CbAppeal_CheckedChanged;
            dgvCompliances.SelectionChanged += DgvCompliances_SelectionChanged;
        }

        private void DgvCompliances_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCompliances.CurrentRow != null && dgvCompliances.CurrentRow.Index >= 0)
            {
                var row = dgvCompliances.CurrentRow;
                txtTvrId.Text = row.Cells["TVR Number"].Value?.ToString() ?? "";
                txtFixes.Text = row.Cells["Compliance Item"].Value?.ToString() ?? "";
                
                string status = row.Cells["Status"].Value?.ToString() ?? "";
                cbCompliant.Checked = (status == "Compliant");

                if (row.Cells["Deadline"].Value != null && row.Cells["Deadline"].Value != DBNull.Value)
                {
                    dtpDeadline.Value = Convert.ToDateTime(row.Cells["Deadline"].Value);
                }
            }
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CbAppeal_CheckedChanged(object sender, EventArgs e)
        {
            txtAppealReason.Enabled = cbAppeal.Checked;
            if (!cbAppeal.Checked)
            {
                txtAppealReason.Clear();
            }
            UpdateAppealPreview();
        }

        private void UpdateAppealPreview()
        {
            if (!string.IsNullOrEmpty(txtTvrId.Text))
            {
                string reason = cbAppeal.Checked ? txtAppealReason.Text : "No Appeal Filed";
                string appeal = $"APPEAL FORM\nTVR ID: {txtTvrId.Text}\nReason: {reason}\nFiled Within 15 Days: Yes\nStatus: Submitted to LTO for Review.\n\nNote: Vehicle may remain released pending appeal outcome.";
                rtbAppealPreview.Text = appeal;
            }
        }

        private void BtnUpdateCompliance_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvCompliances.CurrentRow == null || dgvCompliances.CurrentRow.Index < 0)
                {
                    MessageBox.Show("Please select a compliance item to update.", "Required", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int postRetrievalID = Convert.ToInt32(dgvCompliances.CurrentRow.Cells["ID"].Value);
                string newStatus = cbCompliant.Checked ? "Compliant" : "Non-Compliant";
                DateTime newDeadline = dtpDeadline.Value;
                string notes = txtFixes.Text.Trim();

                // Update compliance status
                string updateQuery = @"
                    UPDATE PostRetrieval 
                    SET ComplianceStatus = @Status,
                        DeadlineDate = @Deadline,
                        Notes = @Notes,
                        UpdatedAt = GETDATE()
                    WHERE PostRetrievalID = @ID";

                var parameters = new Dictionary<string, object>
                {
                    { "@Status", newStatus },
                    { "@Deadline", newDeadline },
                    { "@Notes", string.IsNullOrEmpty(notes) ? (object)DBNull.Value : notes },
                    { "@ID", postRetrievalID }
                };

                DatabaseHelper.Instance.ExecuteNonQuery(updateQuery, parameters);

                // Handle appeal if checked
                if (cbAppeal.Checked)
                {
                    string appealReason = txtAppealReason.Text.Trim();
                    if (string.IsNullOrEmpty(appealReason))
                    {
                        MessageBox.Show("Please provide an appeal reason.", "Required", 
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Log appeal (could be expanded to separate Appeals table)
                    string appealNote = $"APPEAL FILED: {appealReason} (Filed: {DateTime.Now:yyyy-MM-dd HH:mm})";
                    string appendNoteQuery = @"
                        UPDATE PostRetrieval 
                        SET Notes = COALESCE(Notes + ' | ', '') + @AppealNote
                        WHERE PostRetrievalID = @ID";

                    DatabaseHelper.Instance.ExecuteNonQuery(appendNoteQuery, new Dictionary<string, object>
                    {
                        { "@AppealNote", appealNote },
                        { "@ID", postRetrievalID }
                    });
                }

                // Generate confirmation receipt
                string tvrNumber = dgvCompliances.CurrentRow.Cells["TVR Number"].Value?.ToString();
                string plateNumber = dgvCompliances.CurrentRow.Cells["Plate Number"].Value?.ToString();
                string complianceItem = dgvCompliances.CurrentRow.Cells["Compliance Item"].Value?.ToString();

                string receipt = $@"
═══════════════════════════════════════════════════
        POST-RETRIEVAL COMPLIANCE UPDATE
        Land Transportation Office (LTO)
═══════════════════════════════════════════════════

Update Date: {DateTime.Now:yyyy-MM-dd HH:mm:ss}
TVR Number: {tvrNumber}
Plate Number: {plateNumber}

COMPLIANCE DETAILS:
Item: {complianceItem}
Status: {newStatus}
Deadline: {newDeadline:yyyy-MM-dd}
{(cbAppeal.Checked ? $"\nAPPEAL FILED:\n{txtAppealReason.Text}\n(Must be reviewed within 15 days)" : "")}

NOTES:
{notes}

{(newStatus == "Compliant" ? "✓ Vehicle owner has complied with requirements." : "⚠ Vehicle owner must comply by deadline to avoid re-impoundment.")}

Processed By: {SessionManager.CurrentUser.FullName}
Entity: {SessionManager.CurrentUser.EntityType}

═══════════════════════════════════════════════════
  This is an official LTO compliance update record.
═══════════════════════════════════════════════════
";

                rtbAppealPreview.Text = receipt;

                MessageBox.Show("Compliance status updated successfully!", "Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh grid
                LoadPostRetrievalItems();

                // Clear appeal fields
                cbAppeal.Checked = false;
                txtAppealReason.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating compliance: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StartAutoRefresh()
        {
            _refreshTimer = new Timer();
            _refreshTimer.Interval = 60000; // 1 minute
            _refreshTimer.Tick += (s, e) => LoadPostRetrievalItems();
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
    }
}