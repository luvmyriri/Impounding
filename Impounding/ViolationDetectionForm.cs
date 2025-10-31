// ViolationDetectionForm.cs
// Professional LTO Violation Detection and Ticketing Form
// - Issues TVR with graduated fines
// - Opens Towing Form with pre-filled data if impoundable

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
    public partial class ViolationDetectionForm : Form
    {
        private DataTable tvrData;
        private TVRManager _tvrManager;
        private Dictionary<string, string> _violationCodeMap;

        // Store last issued TVR
        private int _lastIssuedTvrId = 0;
        private string _lastTvrNumber = "";
        private string _lastPlateNumber = "";
        private string _lastDriverName = "";
        private string _lastViolation = "";
        private decimal _lastFineAmount = 0;
        private bool _lastIsImpoundable = false;

        public ViolationDetectionForm()
        {
            InitializeComponent();
            ThemeHelper.ApplyFormTheme(this, fullScreen: false);
            _tvrManager = new TVRManager();
            _violationCodeMap = new Dictionary<string, string>();
            InitializeTvrData();
            SetupUI();
            WireUpEvents();
            LoadExistingTVRs();
        }

        private void InitializeTvrData()
        {
            if (!SessionManager.ValidateSession())
            {
                MessageBox.Show("Your session has expired. Please login again.", "Session Expired", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            tvrData = new DataTable();
            tvrData.Columns.Add("TVR ID", typeof(int));
            tvrData.Columns.Add("TVR Number", typeof(string));
            tvrData.Columns.Add("Enforcer Entity", typeof(string));
            tvrData.Columns.Add("Violation", typeof(string));
            tvrData.Columns.Add("Vehicle Plate", typeof(string));
            tvrData.Columns.Add("Driver Name", typeof(string));
            tvrData.Columns.Add("Fine Amount", typeof(string));
            tvrData.Columns.Add("Offense #", typeof(int));
            tvrData.Columns.Add("Date Issued", typeof(string));
            tvrData.Columns.Add("Status", typeof(string));
            tvrData.Columns.Add("Impoundable", typeof(string));
            tvrData.Columns.Add("Location", typeof(string));
        }

        private void LoadExistingTVRs()
        {
            try
            {
                string query = @"SELECT TOP 50 t.TVRID, t.TVRNumber, t.EnforcerEntity, 
                                vt.ViolationCode + ' - ' + vt.ViolationName AS Violation,
                                v.PlateNumber, t.DriverName, t.FineAmount, t.OffenseNumber,
                                t.ViolationDate, t.Status, 
                                CASE WHEN t.IsImpoundable = 1 THEN 'Yes' ELSE 'No' END AS Impoundable,
                                t.ViolationLocation
                                FROM TrafficViolationReceipts t
                                INNER JOIN Vehicles v ON t.VehicleID = v.VehicleID
                                INNER JOIN ViolationTypes vt ON t.ViolationTypeID = vt.ViolationTypeID
                                ORDER BY t.CreatedDate DESC";

                DataTable dt = DatabaseHelper.Instance.ExecuteQuery(query);

                tvrData.Clear();
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        tvrData.Rows.Add(
                            row["TVRID"],
                            row["TVRNumber"],
                            row["EnforcerEntity"],
                            row["Violation"],
                            row["PlateNumber"],
                            row["DriverName"],
                            "₱" + Convert.ToDecimal(row["FineAmount"]).ToString("N2"),
                            row["OffenseNumber"],
                            Convert.ToDateTime(row["ViolationDate"]).ToString("yyyy-MM-dd"),
                            row["Status"],
                            row["Impoundable"],
                            row["ViolationLocation"]
                        );
                    }
                }

                dgvTvrs.DataSource = tvrData;
                if (dgvTvrs.Columns["TVR ID"] != null)
                    dgvTvrs.Columns["TVR ID"].Visible = false;

                UpdateSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading TVRs: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupUI()
        {
            // Controls now come from Designer. Only load violation types.
            if (cmbEnforcer != null && cmbEnforcer.Items.Count == 0)
            {
                cmbEnforcer.Items.AddRange(new object[] { "LTO", "PNP", "LGU", "MMDA", "LTFRB" });
                cmbEnforcer.SelectedIndex = 0;
            }
            LoadViolationTypes();
        }

        private void LoadViolationTypes()
        {
            try
            {
                DataTable dt = _tvrManager.GetViolationTypes();
                _violationCodeMap.Clear();
                cmbViolation.Items.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    string code = row["ViolationCode"].ToString();
                    string name = row["ViolationName"].ToString();
                    decimal fine = Convert.ToDecimal(row["Fine1stOffense"]);
                    string display = $"{code} - {name} (₱{fine:N0})";
                    cmbViolation.Items.Add(display);
                    _violationCodeMap[display] = code;
                }

                if (cmbViolation.Items.Count > 0) cmbViolation.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading violations: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void WireUpEvents()
        {
            btnBack.Click += (s, e) => this.Close();
            btnIssueTVR.Click += BtnIssueTVR_Click;
            btnTowVehicle.Click += BtnTowVehicle_Click;
            // Allow double-clicking a TVR row to tow directly
            dgvTvrs.CellDoubleClick += DgvTvrs_CellDoubleClick;
        }

        private void BtnIssueTVR_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbViolation.SelectedItem == null) return;

                string selected = cmbViolation.SelectedItem.ToString();
                if (!_violationCodeMap.ContainsKey(selected)) return;

                string violationCode = _violationCodeMap[selected];
                string enforcer = cmbEnforcer.SelectedItem != null ? cmbEnforcer.SelectedItem.ToString() : "LTO";

                string driverName = txtDriverName != null ? txtDriverName.Text.Trim() : string.Empty;
                string plateNumber = txtPlateNumber != null ? txtPlateNumber.Text.Trim() : string.Empty;
                string license = txtLicenseNumber != null ? txtLicenseNumber.Text.Trim() : string.Empty;
                string location = cmbViolationLocation != null && cmbViolationLocation.SelectedItem != null ? cmbViolationLocation.SelectedItem.ToString() : string.Empty;

                if (string.IsNullOrWhiteSpace(driverName) || string.IsNullOrWhiteSpace(plateNumber))
                {
                    MessageBox.Show("Enter Driver Name and Plate Number.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(location))
                {
                    MessageBox.Show("Select a Barangay location.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                this.Cursor = Cursors.WaitCursor;

                // Ensure owner info is saved/updated first
                int vehicleIdForOwner = _tvrManager.GetOrCreateVehicle(plateNumber);
                SaveOrUpdateOwner(vehicleIdForOwner);

                int tvrId = _tvrManager.CreateTVR(plateNumber, violationCode, driverName, location, license);

                if (tvrId > 0)
                {
                    var details = DatabaseHelper.Instance.ExecuteQuery(
                        @"SELECT t.TVRNumber, t.FineAmount, t.OffenseNumber, 
                                 CASE WHEN t.IsImpoundable = 1 THEN 'YES' ELSE 'NO' END AS Impoundable,
                                 vt.ViolationName
                          FROM TrafficViolationReceipts t
                          INNER JOIN ViolationTypes vt ON t.ViolationTypeID = vt.ViolationTypeID
                          WHERE t.TVRID = @ID",
                        new Dictionary<string, object> { { "@ID", tvrId } });

                    if (details.Rows.Count > 0)
                    {
                        var r = details.Rows[0];
                        string tvrNum = r["TVRNumber"].ToString();
                        decimal fine = Convert.ToDecimal(r["FineAmount"]);
                        int offense = Convert.ToInt32(r["OffenseNumber"]);
                        string imp = r["Impoundable"].ToString();
                        string vName = r["ViolationName"].ToString();

                        // Store for towing
                        _lastIssuedTvrId = tvrId;
                        _lastTvrNumber = tvrNum;
                        _lastPlateNumber = plateNumber;
                        _lastDriverName = driverName;
                        _lastViolation = vName;
                        _lastFineAmount = fine;
                        _lastIsImpoundable = imp == "YES";

                        // Force-mark as impoundable if needed (per requirement)
                        if (!_lastIsImpoundable)
                        {
                            try { _tvrManager.SetImpoundable(tvrId, true, "IMPOUND REQUIRED by enforcer override"); _lastIsImpoundable = true; imp = "YES"; }
                            catch { /* ignore; will still proceed */ }
                        }

                        string receipt = BuildReceipt(tvrNum, vName, offense, fine, driverName, plateNumber, license, location, imp, enforcer);

                        // Prompt to tow now
                        var result = MessageBox.Show(
                            receipt + "\n\nTow vehicle now?",
                            "TVR Issued – Impoundable",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                        if (result == DialogResult.Yes)
                            BtnTowVehicle_Click(null, null);
                        else
                            MessageBox.Show(receipt, "TVR Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        btnTowVehicle.Visible = _lastIsImpoundable;
                        LoadExistingTVRs();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void BtnTowVehicle_Click(object sender, EventArgs e)
        {
            if (!_lastIsImpoundable) return;

            OpenTowingForm(_lastIssuedTvrId, _lastTvrNumber, _lastPlateNumber, _lastDriverName, _lastViolation, _lastFineAmount);
        }

        private string BuildReceipt(string tvrNum, string vName, int offense, decimal fine, string driver, string plate,
                                   string license, string loc, string imp, string enforcer)
        {
            return $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                   $"   TRAFFIC VIOLATION RECEIPT\n" +
                   $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                   $"TVR: {tvrNum}\n" +
                   $"Violation: {vName}\n" +
                   $"Offense #: {offense}{(offense > 1 ? " (REPEAT)" : "")}\n" +
                   $"Fine: ₱{fine:N2}{(offense > 1 ? " (GRADUATED)" : "")}\n\n" +
                   $"Driver: {driver}\n" +
                   $"Plate: {plate}\n" +
                   $"License: {(string.IsNullOrEmpty(license) ? "N/A" : license)}\n" +
                   $"Location: {loc}\n" +
                   $"Date: {DateTime.Now:yyyy-MM-dd HH:mm}\n\n" +
                   $"IMPOUNDABLE: {imp}\n" +
                   (imp == "YES" ? "\nVEHICLE SUBJECT TO IMPOUNDMENT\n" : "") +
                   $"\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                   $"Enforcer: {SessionManager.CurrentUser.FullName}\n" +
                   $"Entity: {enforcer}\n" +
                   $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━";
        }

        private string GetUserInput(string prompt, string title)
        {
            using (var f = new Form())
            {
                f.Width = 420; f.Height = 180; f.Text = title; f.StartPosition = FormStartPosition.CenterParent;
                f.FormBorderStyle = FormBorderStyle.FixedDialog; f.MaximizeBox = f.MinimizeBox = false;

                var lbl = new Label { Left = 20, Top = 20, Width = 360, Text = prompt, AutoSize = true };
                var txt = new TextBox { Left = 20, Top = 60, Width = 360 };
                var ok = new Button { Text = "OK", Left = 150, Top = 100, Width = 100, DialogResult = DialogResult.OK };
                ok.Click += (s, e) => f.Close();

                f.Controls.AddRange(new Control[] { lbl, txt, ok });
                f.AcceptButton = ok;

                return f.ShowDialog() == DialogResult.OK ? txt.Text : "";
            }
        }

        // Enable fetching row data directly from the TVR grid
        private void DgvTvrs_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvTvrs.Rows[e.RowIndex];
            try
            {
                int tvrId = Convert.ToInt32(row.Cells["TVR ID"].Value);
                string tvrNumber = row.Cells["TVR Number"].Value?.ToString() ?? string.Empty;
                string plate = row.Cells["Vehicle Plate"].Value?.ToString() ?? string.Empty;
                string driver = row.Cells["Driver Name"].Value?.ToString() ?? string.Empty;
                string violation = row.Cells["Violation"].Value?.ToString() ?? string.Empty;
                decimal fine = ParsePeso(row.Cells["Fine Amount"].Value?.ToString());

                // Ask confirmation only if row is not impoundable
                bool isImpoundable = (row.Cells["Impoundable"]?.Value?.ToString() ?? "No").Equals("Yes", StringComparison.OrdinalIgnoreCase);
                if (!isImpoundable)
                {
                    MessageBox.Show("Selected TVR is not marked impoundable.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                OpenTowingForm(tvrId, tvrNumber, plate, driver, violation, fine);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to open towing form: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenTowingForm(int tvrId, string tvrNumber, string plate, string driver, string violation, decimal fine)
        {
            var towForm = new TowingToImpoundForm(tvrId, tvrNumber, plate, driver, violation, fine);
            towForm.ShowDialog(this);
            LoadExistingTVRs();
            btnTowVehicle.Visible = false;
        }

        private void UpdateSummary()
        {
            try
            {
                if (lblSummary == null || dgvTvrs == null) return;
                int total = dgvTvrs.Rows?.Count ?? 0;
                lblSummary.Text = $"Total Items: {total}";
            }
            catch { }
        }

        private decimal ParsePeso(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return 0m;
            value = value.Replace("₱", "").Replace(",", "").Trim();
            decimal.TryParse(value, out var amount);
            return amount;
        }

        private void SaveOrUpdateOwner(int vehicleId)
        {
            try
            {
                string name = (txtOwnerName != null ? txtOwnerName.Text.Trim() : "");
                string street = (txtOwnerStreet != null ? txtOwnerStreet.Text.Trim() : "");
                string city = (txtOwnerCity != null ? txtOwnerCity.Text.Trim() : "");
                string contact = (txtOwnerContact != null ? txtOwnerContact.Text.Trim() : "");
                string email = (txtOwnerEmail != null ? txtOwnerEmail.Text.Trim() : "");
                string idType = (cmbOwnerIDType != null && cmbOwnerIDType.SelectedItem != null) ? cmbOwnerIDType.SelectedItem.ToString() : null;
                string idNumber = (txtOwnerIDNumber != null ? txtOwnerIDNumber.Text.Trim() : "");

                // If no name, skip silently
                if (string.IsNullOrWhiteSpace(name)) return;

                string address = street;
                if (!string.IsNullOrEmpty(city)) address = (address.Length > 0 ? address + ", " : "") + city;

                // Check if primary owner exists
                var exists = DatabaseHelper.Instance.ExecuteQuery(
                    "SELECT TOP 1 OwnerID FROM Owners WHERE VehicleID = @V AND IsPrimaryOwner = 1",
                    new System.Collections.Generic.Dictionary<string, object> { { "@V", vehicleId } });

                if (exists.Rows.Count > 0)
                {
                    DatabaseHelper.Instance.ExecuteNonQuery(
                        "UPDATE Owners SET FullName=@N, Address=@A, ContactNumber=@C, Email=@E, GovernmentIDType=@GT, GovernmentIDNumber=@GN WHERE OwnerID=@OID",
                        new System.Collections.Generic.Dictionary<string, object>
                        {
                            {"@N", name},{"@A", address},{"@C", contact},{"@E", (object)(string.IsNullOrEmpty(email)?DBNull.Value:(object)email)},
                            {"@GT", (object)(string.IsNullOrEmpty(idType)?DBNull.Value:(object)idType)},{"@GN", (object)(string.IsNullOrEmpty(idNumber)?DBNull.Value:(object)idNumber)},
                            {"@OID", exists.Rows[0][0]}
                        });
                }
                else
                {
                    DatabaseHelper.Instance.ExecuteNonQuery(
                        "INSERT INTO Owners(VehicleID, FullName, Address, ContactNumber, Email, GovernmentIDType, GovernmentIDNumber, IsPrimaryOwner, CreatedDate) VALUES (@V,@N,@A,@C,@E,@GT,@GN,1,GETDATE())",
                        new System.Collections.Generic.Dictionary<string, object>
                        {
                            {"@V", vehicleId},{"@N", name},{"@A", address},{"@C", contact},
                            {"@E", (object)(string.IsNullOrEmpty(email)?DBNull.Value:(object)email)},
                            {"@GT", (object)(string.IsNullOrEmpty(idType)?DBNull.Value:(object)idType)},{"@GN", (object)(string.IsNullOrEmpty(idNumber)?DBNull.Value:(object)idNumber)}
                        });
                }
            }
            catch { /* ignore owner save errors to not block TVR */ }
        }

        private void lblEntityTitle_Click(object sender, EventArgs e)
        {

        }
    }
}