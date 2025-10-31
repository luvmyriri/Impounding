// SettlementForm.cs
// Professional LTO Settlement/Payment Processing Form
// - Database-driven pending payments display
// - Full/partial payment support
// - Automatic receipt generation
// - Release order issuance for full payments
// - Payment method selection (Cash, Card, GCash, etc.)
// - Complete audit trail

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using Impounding.Data;
using Impounding.Models;
using Impounding.BusinessLogic;
using Impounding.UI;

namespace Impounding
{
    public partial class SettlementForm : Form
    {
        private DataTable settlementData;
        private SettlementManager _settlementManager;
        private int _selectedTVRID = 0;
        private decimal _selectedFineAmount = 0;

        public SettlementForm()
        {
            InitializeComponent();
            ThemeHelper.ApplyFormTheme(this, fullScreen: false);
            _settlementManager = new SettlementManager();
            InitializeSettlementData();
            WireUpEvents();
            LoadPendingPayments();
        }

        private void InitializeSettlementData()
        {
            // Validate session
            if (!SessionManager.ValidateSession())
            {
                MessageBox.Show("Your session has expired. Please login again.", "Session Expired", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            settlementData = new DataTable();
            settlementData.Columns.Add("TVR ID", typeof(int));
            settlementData.Columns.Add("TVR Number", typeof(string));
            settlementData.Columns.Add("Plate Number", typeof(string));
            settlementData.Columns.Add("Violation", typeof(string));
            settlementData.Columns.Add("Fine Amount", typeof(string));
            settlementData.Columns.Add("Paid Amount", typeof(string));
            settlementData.Columns.Add("Balance", typeof(string));
            settlementData.Columns.Add("Status", typeof(string));
            settlementData.Columns.Add("Violation Date", typeof(string));
        }

        private void LoadPendingPayments()
        {
            try
            {
                DataTable dt = _settlementManager.GetPendingPayments();

                if (dt != null && dt.Rows.Count > 0)
                {
                    settlementData.Clear();
                    foreach (DataRow row in dt.Rows)
                    {
                        decimal fineAmount = Convert.ToDecimal(row["FineAmount"]);
                        decimal paidAmount = row["PaidAmount"] != DBNull.Value ? Convert.ToDecimal(row["PaidAmount"]) : 0m;
                        decimal balance = fineAmount - paidAmount;

                        settlementData.Rows.Add(
                            row["TVRID"],
                            row["TVRNumber"],
                            row["PlateNumber"],
                            row["Violation"],
                            "₱" + fineAmount.ToString("N2"),
                            "₱" + paidAmount.ToString("N2"),
                            "₱" + balance.ToString("N2"),
                            row["Status"],
                            Convert.ToDateTime(row["ViolationDate"]).ToString("yyyy-MM-dd")
                        );
                    }
                }

                dgvSettlements.DataSource = settlementData;
                if (dgvSettlements.Columns["TVR ID"] != null)
                    dgvSettlements.Columns["TVR ID"].Visible = false;

                UpdateSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading pending payments: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void WireUpEvents()
        {
            btnBack.Click += BtnBack_Click;
            btnProcessPayment.Click += BtnProcessPayment_Click;
            nudPayment.ValueChanged += NudPayment_ValueChanged;
            dgvSettlements.SelectionChanged += DgvSettlements_SelectionChanged;
        }

        private void DgvSettlements_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSettlements.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvSettlements.SelectedRows[0];
                _selectedTVRID = Convert.ToInt32(row.Cells["TVR ID"].Value);
                
                // Auto-fill fields
                txtTvrId.Text = row.Cells["TVR Number"].Value.ToString();
                txtViolation.Text = row.Cells["Violation"].Value.ToString();
                
                // Parse fine amount (remove ₱ and commas)
                string fineAmountStr = row.Cells["Fine Amount"].Value.ToString();
                fineAmountStr = fineAmountStr.Replace("₱", "").Replace(",", "").Trim();
                _selectedFineAmount = decimal.Parse(fineAmountStr);
                nudFines.Value = _selectedFineAmount;
                
                // Set default payment to full amount
                string balanceStr = row.Cells["Balance"].Value.ToString();
                balanceStr = balanceStr.Replace("₱", "").Replace(",", "").Trim();
                decimal balance = decimal.Parse(balanceStr);
                nudPayment.Value = balance;
                UpdateReceiptPreview();
            }
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void NudPayment_ValueChanged(object sender, EventArgs e)
        {
            UpdateReceiptPreview();
        }

        private void UpdateReceiptPreview()
        {
            if (!string.IsNullOrEmpty(txtTvrId.Text))
            {
                decimal fine = nudFines.Value;  // Fixed: nudFine → nudFines
                decimal payment = nudPayment.Value;
                bool fullPaid = payment >= fine;
                string status = fullPaid ? "Full Payment - Release Order Issued" : "Partial Payment - Balance Due";
                string receipt = $"PAYMENT RECEIPT\nTVR ID: {txtTvrId.Text}\nViolation: {txtViolation.Text}\nFine: ₱{fine:N0}\nPaid: ₱{payment:N0}\nBalance: ₱{Math.Max(0, fine - payment):N0}\nDate: {DateTime.Now:yyyy-MM-dd}\nStatus: {status}\n\nRelease Order: {(fullPaid ? "Approved - Proceed to Yard" : "Pending Full Payment")}";
                rtbReceiptPreview.Text = receipt;
            }
        }

        private void BtnProcessPayment_Click(object sender, EventArgs e)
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

                // Validate TVR selection
                if (_selectedTVRID == 0)
                {
                    MessageBox.Show("Please select a TVR from the list.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal paymentAmount = nudPayment.Value;
                if (paymentAmount <= 0)
                {
                    MessageBox.Show("Payment amount must be greater than zero.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Ask for payment method
                string[] paymentMethods = { "Cash", "Credit Card", "Debit Card", "GCash", "PayMaya", "Bank Transfer", "Check" };
                string paymentMethod = "Cash";
                using (var methodForm = new PaymentMethodDialog(paymentMethods))
                {
                    if (methodForm.ShowDialog(this) == DialogResult.OK)
                    {
                        paymentMethod = methodForm.SelectedMethod;
                    }
                    else
                    {
                        return; // User cancelled
                    }
                }

                this.Cursor = Cursors.WaitCursor;

                // Process payment using SettlementManager
                bool isFullyPaid;
                string releaseOrder;
                int settlementID = _settlementManager.ProcessPayment(
                    _selectedTVRID,
                    paymentAmount,
                    paymentMethod,
                    SessionManager.GetCurrentUserEntityType(),
                    out isFullyPaid,
                    out releaseOrder
                );

                if (settlementID > 0)
                {
                    // Get receipt details
                    string getReceiptQuery = @"SELECT s.SettlementID, s.ReceiptNumber, s.PaymentAmount, 
                                             s.PaymentDate, t.TVRNumber, t.FineAmount, v.PlateNumber,
                                             vt.ViolationName, s.PaymentMethod
                                             FROM Settlements s
                                             INNER JOIN TrafficViolationReceipts t ON s.TVRID = t.TVRID
                                             INNER JOIN Vehicles v ON t.VehicleID = v.VehicleID
                                             INNER JOIN ViolationTypes vt ON t.ViolationTypeID = vt.ViolationTypeID
                                             WHERE s.SettlementID = @SettlementID";
                    var param = new Dictionary<string, object> { { "@SettlementID", settlementID } };
                    DataTable receiptData = DatabaseHelper.Instance.ExecuteQuery(getReceiptQuery, param);

                    if (receiptData.Rows.Count > 0)
                    {
                        DataRow receipt = receiptData.Rows[0];
                        string receiptNumber = receipt["ReceiptNumber"].ToString();
                        decimal fineAmount = Convert.ToDecimal(receipt["FineAmount"]);
                        string tvrNumber = receipt["TVRNumber"].ToString();
                        string plateNumber = receipt["PlateNumber"].ToString();
                        string violationName = receipt["ViolationName"].ToString();

                        // Calculate paid and balance
                        string getPaidQuery = "SELECT ISNULL(SUM(PaymentAmount), 0) AS TotalPaid FROM Settlements WHERE TVRID = @TVRID";
                        var paidParam = new Dictionary<string, object> { { "@TVRID", _selectedTVRID } };
                        DataTable paidData = DatabaseHelper.Instance.ExecuteQuery(getPaidQuery, paidParam);
                        decimal totalPaid = Convert.ToDecimal(paidData.Rows[0]["TotalPaid"]);
                        decimal balance = fineAmount - totalPaid;

                        string receiptText = $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                                           $"   OFFICIAL PAYMENT RECEIPT\n" +
                                           $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                                           $"Receipt #: {receiptNumber}\n" +
                                           $"TVR Number: {tvrNumber}\n" +
                                           $"Plate Number: {plateNumber}\n" +
                                           $"Violation: {violationName}\n\n" +
                                           $"Fine Amount: ₱{fineAmount:N2}\n" +
                                           $"This Payment: ₱{paymentAmount:N2}\n" +
                                           $"Total Paid: ₱{totalPaid:N2}\n" +
                                           $"Balance: ₱{balance:N2}\n\n" +
                                           $"Payment Method: {paymentMethod}\n" +
                                           $"Date: {DateTime.Now:yyyy-MM-dd HH:mm}\n\n" +
                                           $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                                           $"Status: {(isFullyPaid ? "FULLY PAID" : "PARTIAL PAYMENT")}\n" +
                                           (isFullyPaid ? $"\n✓ RELEASE ORDER ISSUED\nOrder #: {releaseOrder}\nPresent this to impound yard\n" : $"\n⚠ BALANCE DUE: ₱{balance:N2}\n") +
                                           $"\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                                           $"Cashier: {SessionManager.CurrentUser.FullName}\n" +
                                           $"Office: {SessionManager.GetCurrentUserEntityType()}\n" +
                                           $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";

                        MessageBox.Show(receiptText, "Payment Processed", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Refresh list
                        LoadPendingPayments();

                        // Clear selection
                        _selectedTVRID = 0;
                        _selectedFineAmount = 0;
                        txtTvrId.Clear();
                        txtViolation.Clear();
                        nudFines.Value = 0;
                        nudPayment.Value = 0;
                        rtbReceiptPreview.Clear();
                    }
                }
                else
                {
                    MessageBox.Show("Failed to process payment. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing payment: {ex.Message}\n\nStack Trace: {ex.StackTrace}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                if (lblSummary == null || dgvSettlements == null) return;
                int total = dgvSettlements.Rows?.Count ?? 0;
                lblSummary.Text = $"Total Items: {total}";
            }
            catch { }
        }
    }

    // Simple payment method selection dialog
    public class PaymentMethodDialog : Form
    {
        public string SelectedMethod { get; private set; }
        private ComboBox cmbMethods;
        private Button btnOK;
        private Button btnCancel;

        public PaymentMethodDialog(string[] methods)
        {
            InitializeUI(methods);
        }

        private void InitializeUI(string[] methods)
        {
            this.Text = "Select Payment Method";
            this.Size = new Size(350, 180);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            Label lblPrompt = new Label
            {
                Text = "How will the customer pay?",
                Location = new Point(20, 20),
                Size = new Size(300, 20),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            this.Controls.Add(lblPrompt);

            cmbMethods = new ComboBox
            {
                Location = new Point(20, 50),
                Size = new Size(290, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbMethods.Items.AddRange(methods);
            cmbMethods.SelectedIndex = 0;
            this.Controls.Add(cmbMethods);

            btnOK = new Button
            {
                Text = "OK",
                Location = new Point(140, 100),
                Size = new Size(80, 30),
                BackColor = Color.Navy,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnOK.Click += (s, e) =>
            {
                SelectedMethod = cmbMethods.SelectedItem.ToString();
                this.DialogResult = DialogResult.OK;
                this.Close();
            };
            this.Controls.Add(btnOK);

            btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(230, 100),
                Size = new Size(80, 30),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };
            this.Controls.Add(btnCancel);
        }
    }
}
