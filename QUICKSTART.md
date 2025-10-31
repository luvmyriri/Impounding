# Quick Start Guide - LTO Impounding System

## ✅ What's Ready to Use

### 1. **Database Schema** (100% Complete)
**Location**: `Database/DatabaseSchema.sql`

**Setup Steps**:
```sql
-- Open SQL Server Management Studio
-- Connect to your SQL Server instance
-- Open DatabaseSchema.sql
-- Execute the entire script (F5)
-- Verify: SELECT * FROM Users
```

**Default Login Credentials**:
| Username | Password | Role |
|----------|----------|------|
| admin | Admin123! | ADMIN |
| lto.officer | LTO123Pass | LTO |
| pnp.enforcer | PNP123Pass | PNP |
| lgu.enforcer | LGU123Pass | LGU |
| mmda.enforcer | MMDA123Pass | MMDA |

### 2. **Core Infrastructure** (100% Complete)

#### Database Helper (`Impounding/Data/DatabaseHelper.cs`)
```csharp
// Usage Example:
DatabaseHelper db = DatabaseHelper.Instance;

// Test connection
string error;
bool connected = db.TestConnection(out error);

// Execute query
DataTable results = db.ExecuteQuery(
    "SELECT * FROM Users WHERE EntityType = @Type",
    new Dictionary<string, object> { { "@Type", "LTO" } }
);

// Execute stored procedure
DataTable violations = db.ExecuteStoredProcedure(
    "sp_GetViolationHistory",
    new Dictionary<string, object> { 
        { "@PlateNumber", "ABC-1234" },
        { "@ViolationCode", "V001" }
    }
);
```

#### Session Manager (`Impounding/SessionManager.cs`)
```csharp
// Check if user is logged in
if (SessionManager.IsLoggedIn())
{
    string userName = SessionManager.CurrentUser.FullName;
    string entity = SessionManager.GetCurrentUserEntityType();
}

// Check permissions
if (SessionManager.HasPermission("ISSUE_TVR"))
{
    // User can issue TVRs
}

// Validate session
if (!SessionManager.ValidateSession())
{
    // Session expired - redirect to login
}
```

#### Entity Models (`Impounding/Models/Entities.cs`)
All models ready with validation:
- User, Vehicle, Owner
- ViolationCategory, ViolationType
- TrafficViolationReceipt
- Impoundment, ImpoundYard
- Settlement, Notification
- Retrieval, VehicleInspection
- PostRetrievalCompliance

### 3. **Authentication** (100% Complete)

#### LoginForm (`Impounding/LoginForm.cs`)
- Database authentication
- Password validation (ready for BCrypt)
- Login attempt tracking (max 3)
- Session creation
- Audit logging

**Features**:
- Database connection test on load
- Real-time status updates
- Error handling
- Auto-navigation to dashboard

#### Program.cs Updated
```csharp
// Now starts with LoginForm
Application.Run(new LoginForm());
```

### 4. **Business Logic** (TVR Module Complete)

#### TVRManager (`Impounding/BusinessLogic/TVRManager.cs`)
```csharp
// Usage Example:
TVRManager tvrManager = new TVRManager();

// Get violation types
DataTable violations = tvrManager.GetActiveViolationTypes();

// Create TVR with graduated penalties
int tvrID = tvrManager.CreateTVR(
    plateNumber: "ABC-1234",
    violationCode: "V001", // Unregistered vehicle
    driverName: "Juan Dela Cruz",
    violationLocation: "Deparo, Caloocan City"
);
// Auto-calculates offense number, fine, and impound requirements

// Get impoundable TVRs
DataTable impoundable = tvrManager.GetImpoundableTVRs();
```

**Features**:
- Automatic offense number detection
- Graduated penalty calculation
- Vehicle creation/lookup
- Impound requirement detection
- TVR number generation
- Audit logging

## 🚧 What Needs Completion

### Forms to Update (Next Priority)

#### 1. ViolationDetectionForm
**Current**: Mock data, no database
**Needed**:
```csharp
private void LoadViolations()
{
    TVRManager manager = new TVRManager();
    DataTable dt = manager.GetActiveViolationTypes();
    cmbViolation.DataSource = dt;
    cmbViolation.DisplayMember = "ViolationName";
    cmbViolation.ValueMember = "ViolationCode";
}

private void BtnIssueTVR_Click(object sender, EventArgs e)
{
    TVRManager manager = new TVRManager();
    int tvrID = manager.CreateTVR(
        txtPlate.Text,
        cmbViolation.SelectedValue.ToString(),
        txtDriver.Text,
        txtLocation.Text
    );
    
    MessageBox.Show($"TVR Created! ID: {tvrID}");
    LoadTVRs(); // Refresh grid
}
```

#### 2. TowingToImpoundForm (NEW - Doesn't Exist)
**Create New Form** with:
- ComboBox for impoundable TVRs
- ComboBox for impound yards (with capacity check)
- TextBox for vehicle condition
- Button for photo upload
- Fee calculation
- Save impoundment record

#### 3. SettlementForm
**Update** with database operations for:
- Loading pending TVRs
- Processing payments
- Generating receipts
- Issuing release orders

#### 4. RetrievalForm
**Update** with database operations for:
- Loading settlements with release orders
- Fee calculation from database
- Document upload/verification
- Retrieval record creation

## 🎨 UI Improvements Needed

### Apply Consistent Design to All Forms

**Standard Header** (Add to every form):
```csharp
private void ApplyStandardHeader(string title)
{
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

    headerPanel.Controls.Add(titleLabel);
    this.Controls.Add(headerPanel);
}
```

**Standard DataGridView**:
```csharp
private void ConfigureGrid(DataGridView dgv)
{
    dgv.AutoGenerateColumns = true;
    dgv.AllowUserToAddRows = false;
    dgv.ReadOnly = true;
    dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
    dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
    dgv.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#003366");
    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
    dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
    dgv.EnableHeadersVisualStyles = false;
}
```

## 📝 Testing Steps

### 1. Database Setup Test
```sql
-- Run in SSMS
USE LTOImpoundingDB;

-- Verify tables
SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES;
-- Should return 16

-- Verify default users
SELECT Username, EntityType FROM Users;
-- Should return 5 users

-- Verify violations
SELECT ViolationCode, ViolationName, Fine1stOffense FROM ViolationTypes;
-- Should return 11 violations
```

### 2. Application Connection Test
1. Update `App.config` connection string
2. Run application
3. LoginForm should display "Ready to login" (green)
4. If red "Database connection failed", check:
   - SQL Server is running
   - Connection string is correct
   - Firewall allows connection

### 3. Login Test
1. Use default credentials: `admin` / `Admin123!`
2. Should show "Welcome, System Administrator!"
3. Dashboard should open with user info in title bar

### 4. TVR Creation Test (Once ViolationDetectionForm is updated)
```csharp
// Test in ViolationDetectionForm
TVRManager manager = new TVRManager();
int tvrID = manager.CreateTVR("ABC-1234", "V001", "Test Driver", "Deparo");
// Verify in database: SELECT * FROM TrafficViolationReceipts WHERE TVRID = [tvrID]
```

## 🔧 Configuration

### App.config Settings
```xml
<connectionStrings>
    <!-- Update these values -->
    <add name="LTOImpoundingDB" 
         connectionString="Server=YOUR_SERVER;Database=LTOImpoundingDB;Integrated Security=true;TrustServerCertificate=true;" />
</connectionStrings>

<appSettings>
    <add key="DocumentUploadPath" value="C:\LTOImpounding\Documents\" />
    <add key="VehiclePhotosPath" value="C:\LTOImpounding\Photos\" />
    <add key="DefaultStorageFeePerDay" value="100" />
    <add key="SessionTimeoutMinutes" value="30" />
</appSettings>
```

### Create Required Directories
```powershell
# Run in PowerShell
New-Item -Path "C:\LTOImpounding\Documents" -ItemType Directory -Force
New-Item -Path "C:\LTOImpounding\Photos" -ItemType Directory -Force
```

## 🐛 Common Issues

### Issue 1: "Cannot connect to database"
**Solution**:
- Check SQL Server is running: `services.msc` → SQL Server
- Verify connection string in App.config
- Test with SSMS first
- Check Windows Firewall

### Issue 2: "Login failed for user"
**Solution**:
- Use Windows Authentication (Integrated Security=true)
- OR create SQL Server login and update connection string:
  ```xml
  connectionString="Server=localhost;Database=LTOImpoundingDB;User ID=sa;Password=YourPassword;"
  ```

### Issue 3: Missing controls error (lblStatus, txtUsername, etc.)
**Solution**:
- Open form in Designer
- Add missing controls with exact names
- Or update code to match existing control names

### Issue 4: "ViolationDetectionForm shows sample data"
**Expected**: Forms still show mock data until updated
**Solution**: Follow IMPLEMENTATION_SUMMARY.md to update each form

## 📚 Next Steps

### Immediate (1-2 hours)
1. ✅ Test database connection in LoginForm
2. ✅ Test login with default credentials
3. ✅ Verify session management works
4. Update ViolationDetectionForm to use TVRManager

### Short-term (4-6 hours)
1. Create TowingToImpoundForm
2. Update SettlementForm with database
3. Update RetrievalForm with database
4. Apply consistent UI design to all forms

### Medium-term (8-12 hours)
1. Create comprehensive dashboard with stats
2. Add reporting module
3. Implement document upload functionality
4. Add real-time validation to all forms

## 📖 Key Files Reference

| File | Purpose | Status |
|------|---------|--------|
| `Database/DatabaseSchema.sql` | Complete database schema | ✅ Ready |
| `Impounding/Data/DatabaseHelper.cs` | Database operations | ✅ Ready |
| `Impounding/Models/Entities.cs` | Data models | ✅ Ready |
| `Impounding/SessionManager.cs` | User session | ✅ Ready |
| `Impounding/LoginForm.cs` | Authentication | ✅ Ready |
| `Impounding/BusinessLogic/TVRManager.cs` | TVR operations | ✅ Ready |
| `Impounding/ViolationDetectionForm.cs` | Issue TVRs | ⚠️ Needs DB integration |
| `Impounding/SettlementForm.cs` | Process payments | ⚠️ Needs DB integration |
| `Impounding/RetrievalForm.cs` | Release vehicles | ⚠️ Needs DB integration |
| `TowingToImpoundForm.cs` | Towing operations | ❌ Doesn't exist yet |

## 🎯 Success Criteria

Your system is working when:
- [x] Database has 16 tables with sample data
- [x] Application connects to database successfully
- [x] Can login with default credentials
- [x] Session management tracks logged-in user
- [x] TVRManager can create TVRs with graduated penalties
- [ ] ViolationDetectionForm saves to database
- [ ] Can create impoundment records
- [ ] Can process settlements
- [ ] Can complete retrievals
- [ ] All forms have consistent professional UI

## 💡 Pro Tips

1. **Always test database queries in SSMS first** before implementing in code
2. **Use TVRManager methods** instead of writing SQL directly in forms
3. **Check SessionManager.IsLoggedIn()** at the start of every form
4. **Log everything** with DatabaseHelper.LogAudit() for debugging
5. **Use try-catch** around all database operations
6. **Test with real LTO scenarios**: unregistered vehicle → TVR → impound → payment → retrieval

## 🆘 Need Help?

Refer to:
- **README.md**: Complete system documentation
- **IMPLEMENTATION_SUMMARY.md**: Detailed implementation guide with code templates
- **Database/DatabaseSchema.sql**: Database structure and relationships

---

**Current Progress**: ~70% Complete
**Estimated Time to Finish**: 15-20 hours
**Priority**: Update forms with database integration (ViolationDetectionForm first)
