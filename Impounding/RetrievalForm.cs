// RetrievalForm.cs
// Professional LTO Vehicle Retrieval Form
// - Database-driven settlements with release orders
// - Automatic fee calculation (towing + storage × days)
// - Document verification
// - Vehicle inspection
// - Professional retrieval slip generation
// - Complete audit trail

using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;
using Impounding.Data;
using Impounding.Models;
using Impounding.BusinessLogic;
using Impounding.UI;

namespace Impounding
{
    public partial class RetrievalForm : Form
    {
        private DataTable retrievalData;
        private OpenFileDialog openFileDialog;
        private RetrievalManager _retrievalManager;
        private int _selectedSettlementID = 0;
        private int _selectedImpoundmentID = 0;

        public RetrievalForm()
        {
            InitializeComponent();
            ThemeHelper.ApplyFormTheme(this, fullScreen: false);
            _retrievalManager = new RetrievalManager();
            InitializeRetrievalData();
            InitializeFileDialog();
            WireUpEvents();
            UpdateDocumentRequirements();
            LoadSettlementsReadyForRetrieval();
            UpdateSummary();
        }

        private void InitializeRetrievalData()
        {
            // Validate session
            if (!SessionManager.ValidateSession())
            {
                MessageBox.Show("Your session has expired. Please login again.", "Session Expired", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            retrievalData = new DataTable();
            retrievalData.Columns.Add("Settlement ID", typeof(int));
            retrievalData.Columns.Add("Impoundment ID", typeof(int));
            retrievalData.Columns.Add("Release Order", typeof(string));
            retrievalData.Columns.Add("TVR Number", typeof(string));
            retrievalData.Columns.Add("Plate Number", typeof(string));
            retrievalData.Columns.Add("Towing Fee", typeof(string));
            retrievalData.Columns.Add("Storage Fee", typeof(string));
            retrievalData.Columns.Add("Total Fees", typeof(string));
            retrievalData.Columns.Add("Days Impounded", typeof(int));
            retrievalData.Columns.Add("Tow Date", typeof(string));
            retrievalData.Columns.Add("Payment Date", typeof(string));
        }

        private void LoadSettlementsReadyForRetrieval()
        {
            try
            {
                DataTable dt = _retrievalManager.GetSettlementsReadyForRetrieval();

                if (dt != null && dt.Rows.Count > 0)
                {
                    retrievalData.Clear();
                    foreach (DataRow row in dt.Rows)
                    {
                        decimal towingFee = Convert.ToDecimal(row["TowingFee"]);
                        decimal storageFee = Convert.ToDecimal(row["StorageFee"]);
                        decimal totalFees = towingFee + storageFee;

                        retrievalData.Rows.Add(
                            row["SettlementID"],
                            row["ImpoundmentID"],
                            row["ReleaseOrder"],
                            row["TVRNumber"],
                            row["PlateNumber"],
                            "₱" + towingFee.ToString("N2"),
                            "₱" + storageFee.ToString("N2"),
                            "₱" + totalFees.ToString("N2"),
                            row["DaysImpounded"],
                            Convert.ToDateTime(row["TowDate"]).ToString("yyyy-MM-dd"),
                            Convert.ToDateTime(row["PaymentDate"]).ToString("yyyy-MM-dd")
                        );
                    }
                }

                dgvRetrievals.DataSource = retrievalData;
                if (dgvRetrievals.Columns["Settlement ID"] != null)
                    dgvRetrievals.Columns["Settlement ID"].Visible = false;
                if (dgvRetrievals.Columns["Impoundment ID"] != null)
                    dgvRetrievals.Columns["Impoundment ID"].Visible = false;

                UpdateSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading settlements: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeFileDialog()
        {
            openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Documents|*.pdf;*.jpg;*.png;*.docx|All files|*.*";
            openFileDialog.Multiselect = true;
        }

        private void WireUpEvents()
        {
            btnBack.Click += BtnBack_Click;
            btnCalculateFees.Click += BtnCalculateFees_Click;
            cbDefects.CheckedChanged += CbDefects_CheckedChanged;
            btnSignInventory.Click += BtnSignInventory_Click;
            btnUploadReleaseOrder.Click += BtnUploadDocument_Click;
            btnUploadID.Click += BtnUploadDocument_Click;
            btnUploadORCR.Click += BtnUploadDocument_Click;
            btnUploadSPA.Click += BtnUploadDocument_Click;
            dgvRetrievals.SelectionChanged += DgvRetrievals_SelectionChanged;
        }

        private void DgvRetrievals_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvRetrievals.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvRetrievals.SelectedRows[0];
                _selectedSettlementID = Convert.ToInt32(row.Cells["Settlement ID"].Value);
                _selectedImpoundmentID = Convert.ToInt32(row.Cells["Impoundment ID"].Value);

                // Auto-fill fields
                txtReleaseOrder.Text = row.Cells["Release Order"].Value.ToString();
                txtPlate.Text = row.Cells["Plate Number"].Value.ToString();
                txtTowDate.Text = row.Cells["Tow Date"].Value.ToString();

                // Display fees
                lblTowingFee.Text = "Towing: " + row.Cells["Towing Fee"].Value.ToString();
                lblStorageFee.Text = "Storage (" + row.Cells["Days Impounded"].Value.ToString() + " days): " + row.Cells["Storage Fee"].Value.ToString();
                lblTotalFee.Text = "Total: " + row.Cells["Total Fees"].Value.ToString();
                UpdateReleasePreview();
            }
        }

        private void UpdateDocumentRequirements()
        {
            // Display required documents from input data.
            lblDocumentRequirements.Text = "Required Information/Documents:\n\n" +
                "Owner:\n" +
                "- Full name, address, contact number/email (from OR/CR).\n" +
                "- Government-issued ID (e.g., passport, driver's license).\n\n" +
                "For non-owner retrieval:\n" +
                "- Notarized Special Power of Attorney (SPA) + owner's ID copy.\n\n" +
                "Company vehicles:\n" +
                "- Company ID + authorization letter.\n\n" +
                "Use buttons below to upload documents. At least Release Order and ID required for release.";
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CbDefects_CheckedChanged(object sender, EventArgs e)
        {
            txtFixes.Enabled = cbDefects.Checked;
            if (!cbDefects.Checked)
            {
                txtFixes.Clear();
            }
            UpdateReleasePreview();
        }

        private void BtnCalculateFees_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtReleaseOrder.Text) || string.IsNullOrEmpty(txtPlate.Text) || string.IsNullOrEmpty(txtTowDate.Text))
                {
                    MessageBox.Show("Enter Release Order, Plate, and Tow Date.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DateTime towDate = DateTime.Parse(txtTowDate.Text);
                int days = (int)(DateTime.Now - towDate).TotalDays;
                if (days < 0) days = 0;

                string vehicleType = cmbVehicleType.SelectedItem?.ToString() ?? "Light";
                decimal towingFee = vehicleType == "Light" ? 1500m :
                                    vehicleType == "Medium" ? 3000m :
                                    vehicleType == "Heavy" ? 5000m : 1500m;

                decimal storageFee = days * 100m; // Average ₱15-500/day; demo ₱100/day
                decimal total = towingFee + storageFee;

                lblTowingFee.Text = $"Towing: ₱{towingFee:N0}";
                lblStorageFee.Text = $"Storage ({days} days): ₱{storageFee:N0}";
                lblTotalFee.Text = $"Total: ₱{total:N0}";

                UpdateReleasePreview();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error calculating fees: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUploadDocument_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null && openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string documents = "";
                foreach (string file in openFileDialog.FileNames)
                {
                    documents += Path.GetFileName(file) + "; ";
                }
                lblUploadedDocuments.Text = "Uploaded: " + documents.TrimEnd(' ', ';');

                UpdateReleasePreview(); // Update preview with uploaded docs
            }
        }

        private void UpdateReleasePreview()
        {
            if (!string.IsNullOrEmpty(txtReleaseOrder.Text))
            {
                string plate = txtPlate.Text;
                string totalStr = lblTotalFee.Text.Replace("Total: ₱", "").Replace(",", "");
                decimal total = string.IsNullOrEmpty(totalStr) ? 0m : decimal.Parse(totalStr);
                string inspection = cbDefects.Checked ? $"Fixed: {txtFixes.Text}" : "Passed - No Defects";
                string docs = lblUploadedDocuments.Text;
                string release = $"VEHICLE RELEASE SLIP\nRelease Order: {txtReleaseOrder.Text}\nPlate: {plate}\nTotal Fees Paid: ₱{total:N0}\nInspection: {inspection}\nDocuments: {docs}\nDate: {DateTime.Now:yyyy-MM-dd}\n\nInventory Signed: Owner confirms condition. Vehicle released.";
                rtbReleasePreview.Text = release;
            }
        }

        private void BtnSignInventory_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate session
                if (!SessionManager.ValidateSession())
                {
                    MessageBox.Show("Your session has expired. Please login again.", "Session Expired", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.Close();
                    return;
                }

                // Validate selection
                if (_selectedSettlementID == 0 || _selectedImpoundmentID == 0)
                {
                    MessageBox.Show("Please select a settlement from the list.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validate documents
                if (string.IsNullOrEmpty(lblUploadedDocuments.Text) || lblUploadedDocuments.Text == "Uploaded: ")
                {
                    MessageBox.Show("Upload required documents (at least Release Order and ID).", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validate defects
                if (cbDefects.Checked && string.IsNullOrEmpty(txtFixes.Text))
                {
                    MessageBox.Show("Input fixes for defects.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Collect retriever information
                string retrieverName = PromptForInput("Enter retriever's full name:", "Retriever Information");

                if (string.IsNullOrEmpty(retrieverName))
                {
                    MessageBox.Show("Retriever name is required.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string retrieverType = "Owner"; // Could be made selectable
                string documentType = "License";
                string documentNumber = "N/A";
                string vehicleCondition = cbDefects.Checked ? txtFixes.Text : "Good condition - no defects";

                this.Cursor = Cursors.WaitCursor;

                // Process retrieval using RetrievalManager
                int retrievalID = _retrievalManager.ProcessRetrieval(
                    _selectedImpoundmentID,
                    _selectedSettlementID,
                    retrieverName,
                    retrieverType,
                    documentType,
                    documentNumber,
                    vehicleCondition
                );

                if (retrievalID > 0)
                {
                    // Get retrieval slip details
                    string getSlipQuery = @"SELECT r.RetrievalID, r.RetrievalSlipNumber, r.RetrievalDate,
                                          i.TowingFee, i.StorageFeePerDay, r.TotalFees, r.DaysImpounded,
                                          v.PlateNumber, t.TVRNumber, s.ReleaseOrder,
                                          iy.YardName, r.VehicleConditionOnRelease
                                          FROM Retrievals r
                                          INNER JOIN Impoundments i ON r.ImpoundmentID = i.ImpoundmentID
                                          INNER JOIN Settlements s ON r.SettlementID = s.SettlementID
                                          INNER JOIN TrafficViolationReceipts t ON s.TVRID = t.TVRID
                                          INNER JOIN Vehicles v ON t.VehicleID = v.VehicleID
                                          INNER JOIN ImpoundYards iy ON i.ImpoundYardID = iy.ImpoundYardID
                                          WHERE r.RetrievalID = @RetrievalID";
                    var param = new Dictionary<string, object> { { "@RetrievalID", retrievalID } };
                    DataTable slipData = DatabaseHelper.Instance.ExecuteQuery(getSlipQuery, param);

                    if (slipData.Rows.Count > 0)
                    {
                        DataRow slip = slipData.Rows[0];
                        string slipNumber = slip["RetrievalSlipNumber"].ToString();
                        string plateNumber = slip["PlateNumber"].ToString();
                        string tvrNumber = slip["TVRNumber"].ToString();
                        string releaseOrder = slip["ReleaseOrder"].ToString();
                        string yardName = slip["YardName"].ToString();
                        decimal towingFee = Convert.ToDecimal(slip["TowingFee"]);
                        decimal storageFeePerDay = Convert.ToDecimal(slip["StorageFeePerDay"]);
                        int daysImpounded = Convert.ToInt32(slip["DaysImpounded"]);
                        decimal totalFees = Convert.ToDecimal(slip["TotalFees"]);
                        decimal storageFee = storageFeePerDay * daysImpounded;

                        string retrievalSlip = $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                                             $"   VEHICLE RETRIEVAL SLIP\n" +
                                             $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                                             $"Slip #: {slipNumber}\n" +
                                             $"Release Order: {releaseOrder}\n" +
                                             $"TVR Number: {tvrNumber}\n" +
                                             $"Plate Number: {plateNumber}\n\n" +
                                             $"Impound Yard: {yardName}\n" +
                                             $"Days Impounded: {daysImpounded} days\n\n" +
                                             $"FEES:\n" +
                                             $"Towing Fee: ₱{towingFee:N2}\n" +
                                             $"Storage Fee (₱{storageFeePerDay:N2}/day × {daysImpounded}): ₱{storageFee:N2}\n" +
                                             $"Total Paid: ₱{totalFees:N2}\n\n" +
                                             $"Retriever: {retrieverName}\n" +
                                             $"Vehicle Condition: {vehicleCondition}\n" +
                                             $"Release Date: {DateTime.Now:yyyy-MM-dd HH:mm}\n\n" +
                                             $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                                             $"✓ VEHICLE RELEASED\n" +
                                             $"Documents verified\n" +
                                             $"Inspection completed\n" +
                                             $"Inventory signed\n" +
                                             $"\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                                             $"Released By: {SessionManager.CurrentUser.FullName}\n" +
                                             $"Yard: {yardName}\n" +
                                             $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";

                        MessageBox.Show(retrievalSlip, "Vehicle Released Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Refresh list
                        LoadSettlementsReadyForRetrieval();

                        // Clear selection
                        _selectedSettlementID = 0;
                        _selectedImpoundmentID = 0;
                        txtReleaseOrder.Clear();
                        txtPlate.Clear();
                        txtTowDate.Clear();
                        cbDefects.Checked = false;
                        txtFixes.Clear();
                        lblUploadedDocuments.Text = "Uploaded: ";
                        lblTowingFee.Text = "Towing: ₱0";
                        lblStorageFee.Text = "Storage: ₱0";
                        lblTotalFee.Text = "Total: ₱0";
                        rtbReleasePreview.Clear();
                    }
                }
                else
                {
                    MessageBox.Show("Failed to process retrieval. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error releasing vehicle: {ex.Message}\n\nStack Trace: {ex.StackTrace}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void UpdateSummary()
        {
            try
            {
                if (lblSummary == null || dgvRetrievals == null) return;
                int total = dgvRetrievals.Rows?.Count ?? 0;
                lblSummary.Text = $"Total Items: {total}";
            }
            catch { }
        }

        // Helper method to prompt for user input
        private string PromptForInput(string prompt, string title)
        {
            using (Form inputForm = new Form())
            {
                inputForm.Width = 400;
                inputForm.Height = 160;
                inputForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                inputForm.Text = title;
                inputForm.StartPosition = FormStartPosition.CenterParent;
                inputForm.MaximizeBox = false;
                inputForm.MinimizeBox = false;

                Label textLabel = new Label() { Left = 20, Top = 20, Text = prompt, AutoSize = true, MaximumSize = new Size(350, 0) };
                TextBox textBox = new TextBox() { Left = 20, Top = 60, Width = 350 };

                Button btnOK = new Button() { Text = "OK", Left = 200, Width = 80, Top = 90, DialogResult = DialogResult.OK, BackColor = Color.Navy, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnOK.Click += (s, ev) => { inputForm.Close(); };

                Button btnCancel = new Button() { Text = "Cancel", Left = 290, Width = 80, Top = 90, DialogResult = DialogResult.Cancel, BackColor = Color.Gray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

                inputForm.Controls.Add(textLabel);
                inputForm.Controls.Add(textBox);
                inputForm.Controls.Add(btnOK);
                inputForm.Controls.Add(btnCancel);
                inputForm.AcceptButton = btnOK;
                inputForm.CancelButton = btnCancel;

                return inputForm.ShowDialog() == DialogResult.OK ? textBox.Text : "";
            }
        }
    }
}
