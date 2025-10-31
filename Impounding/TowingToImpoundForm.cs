// TowingToImpoundForm.cs
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Impounding.Data;
using Impounding.Models;
using Impounding.BusinessLogic;
using Impounding.UI;

namespace Impounding
{
    public partial class TowingToImpoundForm : Form
    {
        private readonly ImpoundmentManager _impoundmentManager = new ImpoundmentManager();
        private readonly TVRManager _tvrManager = new TVRManager();
        private int _selectedTVRID = 0;
        private int _preselectedTvrId = 0;

        #region Constructors

        public TowingToImpoundForm(int tvrId, string tvrNumber, string plate,
                                   string driver, string violation, decimal fine)
        {
            InitializeComponent();
            ThemeHelper.ApplyFormTheme(this, fullScreen: false);
            _preselectedTvrId = tvrId;

            txtTvrId.Text = tvrNumber;
            txtPlate.Text = plate;
            rtbTowPreview.Text = $"TVR: {tvrNumber}\r\nPlate: {plate}\r\nDriver: {driver}\r\nViolation: {violation}\r\nFine: ₱{fine:N2}";
            this.Text = $"Towing TVR: {tvrNumber} - {plate}";

            InitializeForm();
            WireUpEvents();

            this.Load += (s, e) => SelectTvrInGrid(tvrId);
        }

        public TowingToImpoundForm() : this(0, "", "", "", "", 0) { }

        #endregion

        #region Form Init

        private void InitializeForm()
        {
            if (!SessionManager.ValidateSession())
            {
                MessageBox.Show("Session expired.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            lblEntityTitle.Text = $"Towing - {SessionManager.CurrentUser.EntityType}";
            cmbVehicleType.SelectedIndex = 0;
            LoadImpoundableTVRs(_preselectedTvrId);
        }

        private void WireUpEvents()
        {
            btnBack.Click += (s, e) => this.Close();
            btnInitiateTow.Click += BtnInitiateTow_Click;
            dgvTows.SelectionChanged += DgvTows_SelectionChanged;
            cmbVehicleType.SelectedIndexChanged += (s, e) => UpdateTowingFeeLabel();
        }

        #endregion

        #region Grid Handling

        private void LoadImpoundableTVRs(int preselectId = 0)
        {
            try
            {
                DataTable dt = _tvrManager.GetImpoundableTVRs();

                var display = new DataTable();
                display.Columns.Add("TVR ID", typeof(int));
                display.Columns.Add("TVR Number", typeof(string));
                display.Columns.Add("Plate Number", typeof(string));
                display.Columns.Add("Driver Name", typeof(string));
                display.Columns.Add("Vehicle Type", typeof(string));
                display.Columns.Add("Violation", typeof(string));
                display.Columns.Add("Fine Amount", typeof(string));
                display.Columns.Add("Offense No.", typeof(int));
                display.Columns.Add("Violation Date", typeof(string));
                display.Columns.Add("Location", typeof(string));

                foreach (DataRow r in dt.Rows)
                {
                    string vehType = (r["VehicleType"] == DBNull.Value ? "Light" : r["VehicleType"].ToString());
                    display.Rows.Add(
                        r["TVRID"],
                        r["TVRNumber"],
                        r["PlateNumber"],
                        r["DriverName"],
                        vehType,
                        r["ViolationName"],
                        "₱" + Convert.ToDecimal(r["FineAmount"]).ToString("N2"),
                        1, // placeholder – pull real offense # if needed
                        Convert.ToDateTime(r["ViolationDate"]).ToString("yyyy-MM-dd"),
                        r["ViolationLocation"]
                    );
                }

                // If a preselected TVR isn't included, try to fetch it directly and append
                if (preselectId > 0 && display.Select($"[TVR ID] = {preselectId}").Length == 0)
                {
                    var single = DatabaseHelper.Instance.ExecuteQuery(@"
                        SELECT t.TVRID, t.TVRNumber, v.PlateNumber, v.VehicleType, vt.ViolationName,
                               t.DriverName, t.ViolationLocation, t.FineAmount, t.ViolationDate
                        FROM TrafficViolationReceipts t
                        INNER JOIN Vehicles v ON t.VehicleID = v.VehicleID
                        INNER JOIN ViolationTypes vt ON t.ViolationTypeID = vt.ViolationTypeID
                        WHERE t.TVRID = @ID", new System.Collections.Generic.Dictionary<string, object> { { "@ID", preselectId } });

                    if (single.Rows.Count > 0)
                    {
                        var r = single.Rows[0];
                        string vehType2 = (r["VehicleType"] == DBNull.Value ? "Light" : r["VehicleType"].ToString());
                        display.Rows.Add(
                            r["TVRID"], r["TVRNumber"], r["PlateNumber"], r["DriverName"], vehType2,
                            r["ViolationName"], "₱" + Convert.ToDecimal(r["FineAmount"]).ToString("N2"), 1,
                            Convert.ToDateTime(r["ViolationDate"]).ToString("yyyy-MM-dd"), r["ViolationLocation"]
                        );
                    }
                }

                dgvTows.DataSource = display;
                dgvTows.Columns["TVR ID"].Visible = false;
                UpdateTowingFeeLabel();
                UpdateSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading TVRs: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SelectTvrInGrid(int tvrId)
        {
            if (tvrId <= 0 || !(dgvTows.DataSource is DataTable dt)) return;

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (Convert.ToInt32(dt.Rows[i]["TVR ID"]) == tvrId)
                {
                    dgvTows.ClearSelection();
                    dgvTows.Rows[i].Selected = true;
                    dgvTows.CurrentCell = dgvTows.Rows[i].Cells[1];
                    dgvTows.FirstDisplayedScrollingRowIndex = i;
                    break;
                }
            }
        }

        private void DgvTows_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvTows.SelectedRows.Count == 0) return;

            var row = dgvTows.SelectedRows[0];
            _selectedTVRID = Convert.ToInt32(row.Cells["TVR ID"].Value);
            txtTvrId.Text = row.Cells["TVR Number"].Value.ToString();
            txtPlate.Text = row.Cells["Plate Number"].Value.ToString();
            // Display case info preview
            rtbTowPreview.Text = $"TVR: {txtTvrId.Text}\r\nPlate: {txtPlate.Text}\r\nDriver: {row.Cells["Driver Name"].Value}\r\nViolation: {row.Cells["Violation"].Value}\r\nFine: {row.Cells["Fine Amount"].Value}\r\n\r\nEst. Tow Fee: {lblTowingFee.Text.Replace("Estimated Towing Fee: ", "")}";

            string type = row.Cells["Vehicle Type"].Value?.ToString() ?? "";
            if (type.IndexOf("Heavy", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                cmbVehicleType.SelectedIndex = 2;
            }
            else if (type.IndexOf("Medium", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                cmbVehicleType.SelectedIndex = 1;
            }
            else
            {
                cmbVehicleType.SelectedIndex = 0;
            }

            UpdateTowingFeeLabel();
        }

        #endregion

        #region Button Events

        private void BtnInitiateTow_Click(object sender, EventArgs e)
        {
            // ---- 1. Validate selection ----
            if (_selectedTVRID <= 0)
            {
                MessageBox.Show("Please select a TVR from the list.", "Selection Required",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ---- 2. Get vehicle details ----
            int vehicleId = GetVehicleIdFromTVR(_selectedTVRID);
            if (vehicleId <= 0)
            {
                MessageBox.Show("Invalid vehicle associated with TVR.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Get available yards
            DataTable yards = _impoundmentManager.GetAvailableYards();
            if (yards.Rows.Count == 0)
            {
                MessageBox.Show("No available impound yards with capacity.", "No Capacity",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Show yard selection
            using (var yardForm = new YardSelectionForm(yards))
            {
                if (yardForm.ShowDialog() != DialogResult.OK) return;

                int yardId = yardForm.SelectedYardID;
                string yardName = yardForm.SelectedYardName;

                // ---- 3. Build Impoundment object ----
                var imp = new Impoundment
                {
                    TVRID = _selectedTVRID,
                    VehicleID = vehicleId,
                    ImpoundYardID = yardId,
                    TowDate = DateTime.Now,
                    TowLocation = "Apprehension site",
                    TowingFee = CalculateTowingFee(),
                    StorageFeePerDay = GetDailyStorageFee(),
                    Status = "Active",
                    CreatedDate = DateTime.Now
                };

                // ---- 4. Persist ---- (use manager signature: tvrId, yardId, towLocation, towingFee, storageFeePerDay, vehicleCondition, towingCompanyUserId?)
                int impId = _impoundmentManager.CreateImpoundment(
                    _selectedTVRID,
                    yardId,
                    imp.TowLocation,
                    imp.TowingFee,
                    imp.StorageFeePerDay,
                    null,
                    null);

                if (impId > 0)
                {
                    // Keep TVR on a safe allowed status to satisfy CHECK constraint
                    _tvrManager.UpdateTVRStatus(_selectedTVRID, "Issued");

                    string slip = $@"
Impound Slip
TVR #: {txtTvrId.Text}
Plate: {txtPlate.Text}
Yard: {yardName}
Tow Fee: ₱{imp.TowingFee:N2}
Daily Storage: ₱{imp.StorageFeePerDay:N2}
Towed On: {DateTime.Now:yyyy-MM-dd HH:mm}";

                    MessageBox.Show(slip, "Impoundment Successful",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadImpoundableTVRs();
                    ClearSelection();
                }
                else
                {
                    MessageBox.Show("Failed to create impoundment.", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private int GetVehicleIdFromTVR(int tvrId)
        {
            var dt = DatabaseHelper.Instance.ExecuteQuery(
                $"SELECT VehicleID FROM TrafficViolationReceipts WHERE TVRID = {tvrId}");
            return dt.Rows.Count > 0 ? Convert.ToInt32(dt.Rows[0]["VehicleID"]) : 0;
        }

        private void ClearSelection()
        {
            _selectedTVRID = 0;
            txtTvrId.Clear();
            txtPlate.Clear();
            cmbVehicleType.SelectedIndex = 0;
        }

        #endregion

        #region Fee Helpers

        private decimal CalculateTowingFee()
        {
            switch (cmbVehicleType.SelectedIndex)
            {
                case 0: return 1200m;   // Light
                case 1: return 2500m;   // Medium
                default: return 3600m;  // Heavy
            }
        }

        private decimal GetDailyStorageFee()
        {
            switch (cmbVehicleType.SelectedIndex)
            {
                case 0: return 150m;
                case 1: return 300m;
                default: return 450m;
            }
        }

        private void UpdateTowingFeeLabel()
        {
            lblTowingFee.Text = $"Estimated Towing Fee: ₱{CalculateTowingFee():N2}";
        }

        private void UpdateSummary()
        {
            try
            {
                if (lblSummary == null || dgvTows == null) return;
                int total = dgvTows.Rows?.Count ?? 0;
                lblSummary.Text = $"Total Items: {total}";
            }
            catch { }
        }

        #endregion

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }

    #region Yard Selection Dialog

    public class YardSelectionForm : Form
    {
        public int SelectedYardID { get; private set; }
        public string SelectedYardName { get; private set; }

        private DataGridView dgv;
        private Button btnSelect, btnCancel;

        public YardSelectionForm(DataTable data)
        {
            InitializeUI();
            LoadData(data);
        }

        private void InitializeUI()
        {
            this.Text = "Select Impound Yard";
            this.Size = new Size(720, 420);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = this.MinimizeBox = false;

            var title = new Label
            {
                Text = "Available Impound Yards",
                Dock = DockStyle.Top,
                Height = 50,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                BackColor = Color.Navy,
                ForeColor = Color.White
            };

            dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false
            };

            btnSelect = new Button { Text = "Select Yard", Dock = DockStyle.Bottom, Height = 40 };
            btnCancel = new Button { Text = "Cancel", Dock = DockStyle.Bottom, Height = 40 };

            btnSelect.Click += BtnSelect_Click;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            Controls.AddRange(new Control[] { title, dgv, btnSelect, btnCancel });
        }

        private void BtnSelect_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a yard.", "Required",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SelectedYardID = Convert.ToInt32(dgv.SelectedRows[0].Cells["YardID"].Value);
            SelectedYardName = dgv.SelectedRows[0].Cells["YardName"].Value.ToString();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void LoadData(DataTable src)
        {
            var disp = new DataTable();
            disp.Columns.Add("YardID", typeof(int));
            disp.Columns.Add("YardName", typeof(string));
            disp.Columns.Add("Location", typeof(string));
            disp.Columns.Add("Occupancy", typeof(string));
            disp.Columns.Add("Available", typeof(int));
            disp.Columns.Add("Managed By", typeof(string));

            foreach (DataRow r in src.Rows)
            {
                int occ = Convert.ToInt32(r["CurrentOccupancy"]);
                int max = Convert.ToInt32(r["MaxCapacity"]);
                disp.Rows.Add(
                    r["YardID"],
                    r["YardName"],
                    r["YardLocation"],
                    $"{occ}/{max}",
                    max - occ,
                    r["ManagedByEntity"]
                );
            }

            dgv.DataSource = disp;
            dgv.Columns["YardID"].Visible = false;
        }
    }

    #endregion
}