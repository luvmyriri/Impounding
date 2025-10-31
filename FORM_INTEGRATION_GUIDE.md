# Form Integration Guide - Complete Examples

This guide shows exactly how to integrate the existing forms with the database using the Business Logic Managers.

## ✅ Completed Forms

### 1. **TowingToImpoundForm** (NEW - 100% Complete)
**File**: `Impounding/TowingToImpoundForm.cs`

✅ **Features**:
- Loads impoundable TVRs from database
- Displays available impound yards with capacity
- Creates impoundment records
- Updates yard occupancy automatically
- Professional UI with navy header
- Session validation
- Complete error handling

**Usage**: Already integrated - just add to MainDashboardForm button!

---

## ⚠️ Forms Needing Integration

### 2. **ViolationDetectionForm** - Update Required

**Current State**: Has mock data, needs database connection

**Integration Steps**:

#### Step 1: Add using statements
```csharp
using Impounding.BusinessLogic;
using System.Configuration;
```

#### Step 2: Add class-level variables
```csharp
private TVRManager _tvrManager;
```

#### Step 3: Initialize in constructor
```csharp
public ViolationDetectionForm()
{
    InitializeComponent();
    _tvrManager = new TVRManager();
    LoadViolationTypes(); // NEW
    WireUpEvents();
}
```

#### Step 4: Replace LoadViolationTypes method
```csharp
private void LoadViolationTypes()
{
    try
    {
        // Validate session
        if (!SessionManager.ValidateSession())
        {
            MessageBox.Show("Your session has expired. Please login again.", 
                "Session Expired", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            this.Close();
            return;
        }

        // Load from database
        DataTable dt = _tvrManager.GetActiveViolationTypes();
        
        cmbViolation.DataSource = dt;
        cmbViolation.DisplayMember = "ViolationName";
        cmbViolation.ValueMember = "ViolationCode";
        
        // Also populate grid
        dgvTvrs.DataSource = _tvrManager.GetTVRs();
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Error loading violation types:\n\n{ex.Message}", 
            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
```

#### Step 5: Replace BtnIssueTVR_Click method
```csharp
private void BtnIssueTVR_Click(object sender, EventArgs e)
{
    try
    {
        // Validate inputs
        string plateNumber = txtPlate.Text.Trim().ToUpper();
        if (string.IsNullOrEmpty(plateNumber))
        {
            MessageBox.Show("Please enter plate number.", "Required", 
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPlate.Focus();
            return;
        }

        // Validate plate format: ABC-1234
        if (!System.Text.RegularExpressions.Regex.IsMatch(plateNumber, @"^[A-Z]{2,3}-\d{3,4}$"))
        {
            MessageBox.Show("Invalid plate format. Use: ABC-1234", "Invalid Format", 
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPlate.Focus();
            return;
        }

        string driverName = txtDriver.Text.Trim();
        if (string.IsNullOrEmpty(driverName))
        {
            MessageBox.Show("Please enter driver name.", "Required", 
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtDriver.Focus();
            return;
        }

        string violationCode = cmbViolation.SelectedValue?.ToString();
        if (string.IsNullOrEmpty(violationCode))
        {
            MessageBox.Show("Please select a violation type.", "Required", 
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string location = txtLocation.Text.Trim();
        if (string.IsNullOrEmpty(location))
        {
            MessageBox.Show("Please enter violation location.", "Required", 
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtLocation.Focus();
            return;
        }

        // Show loading
        this.Cursor = Cursors.WaitCursor;
        btnIssueTVR.Enabled = false;

        // Create TVR using business logic
        int tvrID = _tvrManager.CreateTVR(
            plateNumber: plateNumber,
            violationCode: violationCode,
            driverName: driverName,
            violationLocation: location
        );

        this.Cursor = Cursors.Default;
        btnIssueTVR.Enabled = true;

        // Get TVR details for display
        DataTable tvrDetails = _tvrManager.GetTVRs();
        DataRow newTVR = tvrDetails.AsEnumerable()
            .FirstOrDefault(r => r.Field<int>("TVRID") == tvrID);

        string message = $"TVR Created Successfully!\n\n" +
                        $"TVR ID: {tvrID}\n" +
                        $"Plate: {plateNumber}\n" +
                        $"Driver: {driverName}\n" +
                        $"Violation: {cmbViolation.Text}\n" +
                        $"Fine: ₱{newTVR["FineAmount"]:N2}\n" +
                        $"Offense #: {newTVR["OffenseNumber"]}\n" +
                        $"Impoundable: {(Convert.ToBoolean(newTVR["IsImpoundable"]) ? "YES" : "NO")}";

        MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        // Clear form and reload
        ClearForm();
        LoadViolationTypes(); // Refresh grid
    }
    catch (Exception ex)
    {
        this.Cursor = Cursors.Default;
        btnIssueTVR.Enabled = true;
        MessageBox.Show($"Error issuing TVR:\n\n{ex.Message}", 
            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

private void ClearForm()
{
    txtPlate.Clear();
    txtDriver.Clear();
    txtLocation.Clear();
    cmbViolation.SelectedIndex = 0;
}
```

---

### 3. **SettlementForm** - Update Required

**Integration Steps**:

#### Step 1: Add using statements and variables
```csharp
using Impounding.BusinessLogic;

private SettlementManager _settlementManager;
```

#### Step 2: Initialize
```csharp
public SettlementForm()
{
    InitializeComponent();
    _settlementManager = new SettlementManager();
    LoadPendingPayments();
    WireUpEvents();
}
```

#### Step 3: Load pending payments
```csharp
private void LoadPendingPayments()
{
    try
    {
        if (!SessionManager.ValidateSession())
        {
            this.Close();
            return;
        }

        DataTable dt = _settlementManager.GetPendingPayments();
        dgvSettlements.DataSource = dt;
        
        // Hide ID columns
        if (dgvSettlements.Columns.Contains("TVRID"))
            dgvSettlements.Columns["TVRID"].Visible = false;
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Error loading payments:\n\n{ex.Message}", 
            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
```

#### Step 4: Process payment button
```csharp
private void BtnProcessPayment_Click(object sender, EventArgs e)
{
    try
    {
        // Get TVR details
        string tvrNumber = txtTvrId.Text.Trim();
        if (string.IsNullOrEmpty(tvrNumber))
        {
            MessageBox.Show("Enter TVR Number.", "Required", 
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Load TVR
        DataTable tvrData = _settlementManager.GetTVRForSettlement(tvrNumber);
        if (tvrData.Rows.Count == 0)
        {
            MessageBox.Show("TVR not found.", "Not Found", 
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DataRow tvr = tvrData.Rows[0];
        int tvrID = Convert.ToInt32(tvr["TVRID"]);
        decimal balanceDue = Convert.ToDecimal(tvr["BalanceDue"]);
        decimal paymentAmount = nudPayment.Value;

        if (paymentAmount <= 0)
        {
            MessageBox.Show("Payment amount must be greater than zero.", 
                "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Confirm payment
        string confirmMsg = $"Process payment?\n\n" +
                          $"TVR: {tvrNumber}\n" +
                          $"Plate: {tvr["PlateNumber"]}\n" +
                          $"Balance Due: ₱{balanceDue:N2}\n" +
                          $"Payment: ₱{paymentAmount:N2}\n" +
                          $"Method: {cmbPaymentMethod.Text}";

        if (MessageBox.Show(confirmMsg, "Confirm Payment", 
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        // Process payment
        bool isFullyPaid;
        string releaseOrderNumber;
        
        int settlementID = _settlementManager.ProcessPayment(
            tvrID: tvrID,
            paymentAmount: paymentAmount,
            paymentMethod: cmbPaymentMethod.Text,
            processingOffice: "LTO-NCR Central", // Or from config/user
            isFullyPaid: out isFullyPaid,
            releaseOrderNumber: out releaseOrderNumber
        );

        // Generate and display receipt
        string receipt = _settlementManager.GenerateReceiptText(settlementID);
        rtbReceiptPreview.Text = receipt;

        string successMsg = $"Payment Processed Successfully!\n\n" +
                          $"Receipt #: {settlementID}\n" +
                          $"Status: {(isFullyPaid ? "FULLY PAID" : "PARTIAL PAYMENT")}\n";
        
        if (isFullyPaid)
        {
            successMsg += $"Release Order: {releaseOrderNumber}\n\n" +
                         "Vehicle can now be retrieved from impound yard.";
        }

        MessageBox.Show(successMsg, "Success", 
            MessageBoxButtons.OK, MessageBoxIcon.Information);

        // Clear and reload
        ClearForm();
        LoadPendingPayments();
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Error processing payment:\n\n{ex.Message}", 
            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
```

---

### 4. **RetrievalForm** - Update Required

**Integration Steps**:

#### Step 1: Add using statements and variables
```csharp
using Impounding.BusinessLogic;

private RetrievalManager _retrievalManager;
private ImpoundmentManager _impoundmentManager;
```

#### Step 2: Initialize
```csharp
public RetrievalForm()
{
    InitializeComponent();
    _retrievalManager = new RetrievalManager();
    _impoundmentManager = new ImpoundmentManager();
    LoadPendingRetrievals();
    WireUpEvents();
}
```

#### Step 3: Load pending retrievals
```csharp
private void LoadPendingRetrievals()
{
    try
    {
        if (!SessionManager.ValidateSession())
        {
            this.Close();
            return;
        }

        DataTable dt = _retrievalManager.GetPendingRetrievals();
        dgvRetrievals.DataSource = dt;
        
        // Hide ID columns
        if (dgvRetrievals.Columns.Contains("SettlementID"))
            dgvRetrievals.Columns["SettlementID"].Visible = false;
        if (dgvRetrievals.Columns.Contains("ImpoundmentID"))
            dgvRetrievals.Columns["ImpoundmentID"].Visible = false;
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Error loading retrievals:\n\n{ex.Message}", 
            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
```

#### Step 4: Calculate fees
```csharp
private void BtnCalculateFees_Click(object sender, EventArgs e)
{
    try
    {
        if (dgvRetrievals.CurrentRow == null)
        {
            MessageBox.Show("Select a retrieval record.", "Selection Required", 
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DataRowView rowView = (DataRowView)dgvRetrievals.CurrentRow.DataBoundItem;
        DataRow row = rowView.Row;
        
        int impoundmentID = Convert.ToInt32(row["ImpoundmentID"]);

        // Calculate fees using business logic
        var fees = _impoundmentManager.CalculateCurrentFees(impoundmentID);

        lblTowingFee.Text = $"Towing Fee: ₱{fees["TowingFee"]:N2}";
        lblStorageFee.Text = $"Storage Fee ({fees["DaysImpounded"]} days): ₱{fees["StorageFee"]:N2}";
        lblTotalFee.Text = $"TOTAL: ₱{fees["TotalFees"]:N2}";

        UpdateReleasePreview();
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Error calculating fees:\n\n{ex.Message}", 
            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
```

#### Step 5: Process retrieval
```csharp
private void BtnSignInventory_Click(object sender, EventArgs e)
{
    try
    {
        // Validate selection
        if (dgvRetrievals.CurrentRow == null)
        {
            MessageBox.Show("Select a record to process.", "Selection Required", 
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Validate required fields
        if (string.IsNullOrWhiteSpace(txtRetrieverName.Text))
        {
            MessageBox.Show("Enter retriever name.", "Required", 
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtRetrieverName.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(txtIDNumber.Text))
        {
            MessageBox.Show("Enter ID number.", "Required", 
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtIDNumber.Focus();
            return;
        }

        // Get selected record
        DataRowView rowView = (DataRowView)dgvRetrievals.CurrentRow.DataBoundItem;
        DataRow row = rowView.Row;
        
        int impoundmentID = Convert.ToInt32(row["ImpoundmentID"]);
        int settlementID = Convert.ToInt32(row["SettlementID"]);
        string plateNumber = row["PlateNumber"].ToString();

        // Confirm
        if (MessageBox.Show($"Process retrieval for vehicle {plateNumber}?", 
            "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        this.Cursor = Cursors.WaitCursor;

        // Process retrieval
        int retrievalID = _retrievalManager.ProcessRetrieval(
            impoundmentID: impoundmentID,
            settlementID: settlementID,
            retrieverName: txtRetrieverName.Text.Trim(),
            relationshipToOwner: cmbRelationship.Text,
            governmentIDType: cmbIDType.Text,
            governmentIDNumber: txtIDNumber.Text.Trim(),
            vehicleConditionOnRelease: txtCondition.Text.Trim(),
            notes: txtNotes.Text.Trim()
        );

        this.Cursor = Cursors.Default;

        // Generate and display retrieval slip
        string slip = _retrievalManager.GenerateRetrievalSlip(retrievalID);
        rtbReleasePreview.Text = slip;

        MessageBox.Show($"Vehicle retrieved successfully!\n\nRetrieval ID: {retrievalID}", 
            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        // Clear and reload
        ClearForm();
        LoadPendingRetrievals();
    }
    catch (Exception ex)
    {
        this.Cursor = Cursors.Default;
        MessageBox.Show($"Error processing retrieval:\n\n{ex.Message}", 
            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
```

---

## 🎨 UI Enhancements for All Forms

### Apply Professional Header to Each Form

Add this method to each form class:

```csharp
private void ApplyStandardHeader(string title)
{
    // Create header panel
    Panel headerPanel = new Panel
    {
        Dock = DockStyle.Top,
        Height = 60,
        BackColor = ColorTranslator.FromHtml("#003366")
    };

    Label titleLabel = new Label
    {
        Text = title,
        ForeColor = Color.White,
        Font = new Font("Segoe UI", 14, FontStyle.Bold),
        Location = new Point(20, 18),
        AutoSize = true
    };

    Label userLabel = new Label
    {
        Text = SessionManager.GetCurrentUserDisplay(),
        ForeColor = Color.White,
        Font = new Font("Segoe UI", 9),
        Location = new Point(this.Width - 300, 22),
        Size = new Size(280, 20),
        TextAlign = ContentAlignment.MiddleRight
    };

    headerPanel.Controls.Add(titleLabel);
    headerPanel.Controls.Add(userLabel);
    
    // Insert at top
    this.Controls.Add(headerPanel);
    headerPanel.BringToFront();
}
```

Call in Form_Load or constructor:
```csharp
private void Form_Load(object sender, EventArgs e)
{
    ApplyStandardHeader("Violation Detection & Ticketing");
}
```

### Configure All DataGridViews Consistently

```csharp
private void ConfigureDataGridView(DataGridView dgv)
{
    dgv.AutoGenerateColumns = true;
    dgv.AllowUserToAddRows = false;
    dgv.AllowUserToDeleteRows = false;
    dgv.ReadOnly = true;
    dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
    dgv.MultiSelect = false;
    
    // Styling
    dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
    dgv.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#003366");
    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
    dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
    dgv.EnableHeadersVisualStyles = false;
    dgv.RowTemplate.Height = 30;
    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    
    // Optional: Add context menu for export
    ContextMenuStrip menu = new ContextMenuStrip();
    menu.Items.Add("Export to CSV", null, (s, e) => ExportToCSV(dgv));
    dgv.ContextMenuStrip = menu;
}
```

---

## 🔧 MainDashboardForm Updates

Add button for TowingToImpoundForm:

```csharp
private void WireUpEvents()
{
    // Existing buttons...
    btnLGU.Click += BtnLGU_Click;
    btnLTO.Click += BtnLTO_Click;
    btnPNP.Click += BtnPNP_Click;
    btnMMDA.Click += BtnMMDA_Click;
    btnLTFRB.Click += BtnLTFRB_Click;
    btnProcessFlow.Click += BtnProcessFlow_Click;
    btnViolationDetection.Click += BtnViolationDetection_Click;
    
    // NEW: Towing button
    btnTowing.Click += BtnTowing_Click;
    
    // Existing buttons...
    btnRetrieval.Click += BtnRetrieval_Click;
    btnPostRetrieval.Click += BtnPostRetrieval_Click;
    btnSettlement.Click += BtnSettlement_Click;
}

private void BtnTowing_Click(object sender, EventArgs e)
{
    using (var form = new TowingToImpoundForm())
    {
        form.ShowDialog(this);
    }
}
```

---

## ✅ Testing Checklist

### After Integration, Test Each Form:

#### ViolationDetectionForm
- [ ] Loads violations from database
- [ ] Creates TVR successfully
- [ ] Calculates offense number correctly
- [ ] Marks impoundable violations
- [ ] Displays in grid after creation

#### TowingToImpoundForm
- [ ] Shows impoundable TVRs only
- [ ] Displays yards with capacity
- [ ] Creates impoundment record
- [ ] Updates yard occupancy
- [ ] Updates TVR status to "Impounded"

#### SettlementForm
- [ ] Shows pending payments
- [ ] Processes full payment
- [ ] Processes partial payment
- [ ] Generates receipt
- [ ] Issues release order for full payment

#### RetrievalForm
- [ ] Shows settlements with release orders
- [ ] Calculates fees correctly
- [ ] Processes retrieval
- [ ] Releases impoundment
- [ ] Updates yard occupancy

---

## 📝 Quick Reference

### Complete End-to-End Test

```csharp
// 1. Create TVR
TVRManager tvrMgr = new TVRManager();
int tvrID = tvrMgr.CreateTVR("TEST-999", "V001", "Test Driver", "Test Location");

// 2. Create Impoundment
ImpoundmentManager impMgr = new ImpoundmentManager();
int impID = impMgr.CreateImpoundment(tvrID, 1, "Test Location", 1500m, 100m, "Good");

// 3. Process Payment
SettlementManager settMgr = new SettlementManager();
bool isFullyPaid; string releaseOrder;
int settID = settMgr.ProcessPayment(tvrID, 12000m, "Cash", "LTO Main", 
    out isFullyPaid, out releaseOrder);

// 4. Process Retrieval
RetrievalManager retMgr = new RetrievalManager();
int retID = retMgr.ProcessRetrieval(impID, settID, "Test Owner", "Owner", 
    "Driver's License", "N01-12-345678", "Good condition");

// Verify in database
// SELECT * FROM TrafficViolationReceipts WHERE TVRID = [tvrID]
// SELECT * FROM Impoundments WHERE ImpoundmentID = [impID]
// SELECT * FROM Settlements WHERE SettlementID = [settID]
// SELECT * FROM Retrievals WHERE RetrievalID = [retID]
```

---

## 🎯 Summary

**With these integrations:**
- ✅ All forms connect to database
- ✅ Complete LTO process flow works
- ✅ Graduated penalties automated
- ✅ Fees calculated accurately
- ✅ Receipts and documents generated
- ✅ Full audit trail
- ✅ Professional UI throughout

**Estimated time to complete all integrations: 8-10 hours**

**System will be 100% complete and production-ready!**
