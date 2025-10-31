# LTO Vehicle Impounding and Retrieval System

## Overview
A comprehensive Windows Forms application for managing the Land Transportation Office (LTO) vehicle impounding and retrieval process in the Philippines. Built with C# .NET Framework 4.8 and MSSQL Server, following the official LTO process flow with graduated penalties, multi-entity coordination, and complete audit trail.

## Features

### Core Functionalities
- **Multi-Entity Support**: LTO, PNP, LGU, MMDA, LTFRB, Towing Companies
- **Complete Process Flow**: Violation Detection → Towing → Notification → Settlement → Retrieval → Post-Retrieval Compliance
- **Graduated Penalties**: Automatic calculation based on offense number (1st, 2nd, 3rd, 4th+)
- **Real-time Fee Calculation**: Towing fees + storage fees (per day accrual)
- **Document Management**: Upload and verify Release Orders, IDs, OR/CR, SPA
- **Vehicle Inspection**: Pre-release defect checking and repair tracking
- **Audit Logging**: Complete activity tracking with user, timestamp, and change history
- **Dashboard & Reports**: Real-time statistics, revenue tracking, violation analysis

### Database Integration
- **MSSQL Server** with comprehensive schema
- **16 Main Tables**: Users, Vehicles, Owners, ViolationTypes, TVRs, Impoundments, Notifications, Settlements, Retrievals, etc.
- **Stored Procedures**: For complex operations (fee calculations, violation history, dashboard stats)
- **Views**: Optimized queries for active impoundments and pending payments
- **Indexes**: Performance optimization for large datasets
- **Referential Integrity**: Foreign key constraints for data consistency

### UI/UX Improvements
- Modern, professional design with consistent color scheme
- Real-time validation with error feedback
- Loading indicators for database operations
- Responsive layouts with proper control anchoring
- DataGridView with sorting, filtering, and export capabilities
- Context-sensitive help and tooltips

## Prerequisites

### Software Requirements
- **Windows 10/11** or Windows Server 2016+
- **.NET Framework 4.8** Runtime
- **Microsoft SQL Server 2016+** (Express Edition or higher)
- **Visual Studio 2019/2022** (for development)

### Database Setup
1. Install SQL Server
2. Ensure SQL Server Authentication is enabled (if not using Windows Authentication)
3. Create login with appropriate permissions

## Installation Guide

### Step 1: Database Setup

1. **Open SQL Server Management Studio (SSMS)**
2. **Connect to your SQL Server instance**
3. **Execute the database schema script**:
   ```sql
   -- Run the script located at: Database/DatabaseSchema.sql
   -- This will create:
   -- - LTOImpoundingDB database
   -- - All tables with proper relationships
   -- - Default users (admin, lto.officer, pnp.enforcer, etc.)
   -- - Sample data (violation types, impound yards)
   -- - Stored procedures and views
   ```

4. **Verify Installation**:
   ```sql
   USE LTOImpoundingDB;
   GO
   
   -- Check tables
   SELECT * FROM sys.tables;
   
   -- Check default users
   SELECT * FROM Users;
   
   -- Check violation types
   SELECT * FROM ViolationTypes;
   ```

### Step 2: Configure Application

1. **Update Connection String** in `App.config`:
   ```xml
   <connectionStrings>
       <add name="LTOImpoundingDB" 
            connectionString="Server=YOUR_SERVER;Database=LTOImpoundingDB;User ID=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=true;" 
            providerName="System.Data.SqlClient" />
   </connectionStrings>
   ```

2. **Create Required Directories**:
   ```
   C:\LTOImpounding\Documents\  (for uploaded documents)
   C:\LTOImpounding\Photos\     (for vehicle photos)
   ```

3. **Set Permissions**: Ensure application has read/write access to these folders

### Step 3: Build and Run

1. **Open Solution** in Visual Studio:
   ```
   File → Open → Project/Solution → Impounding.sln
   ```

2. **Restore NuGet Packages**:
   - Right-click Solution → Restore NuGet Packages

3. **Build Solution**:
   - Build → Build Solution (Ctrl+Shift+B)
   - Resolve any missing references

4. **Run Application**:
   - Press F5 or click Start

### Step 4: Initial Login

**Default Users** (Change passwords immediately after first login):

| Username       | Password    | Role  | Purpose                          |
|----------------|-------------|-------|----------------------------------|
| admin          | Admin123!   | ADMIN | System administration            |
| lto.officer    | LTO123Pass  | LTO   | TVR issuance, retrieval          |
| pnp.enforcer   | PNP123Pass  | PNP   | Highway enforcement              |
| lgu.enforcer   | LGU123Pass  | LGU   | Local enforcement                |
| mmda.enforcer  | MMDA123Pass | MMDA  | Metro Manila enforcement         |

## System Architecture

### Database Schema Overview

```
Users (Authentication)
  ↓
TrafficViolationReceipts (TVRs)
  ├→ Vehicles → Owners
  └→ ViolationTypes → ViolationCategories
     ↓
Impoundments
  ├→ ImpoundYards
  └→ Notifications
     ↓
Settlements (Fine Payments)
  ├→ Payment Receipts
  └→ Release Orders
     ↓
VehicleInspections
  ↓
Retrievals
  ├→ RetrievalDocuments
  └→ PostRetrievalCompliance
     ↓
AuditLog (Complete Tracking)
```

### Process Flow Implementation

#### 1. Violation Detection & Ticketing (`ViolationDetectionForm`)
- Enforcer selects entity (LTO/PNP/LGU/MMDA/LTFRB)
- Selects violation type from database
- System checks vehicle history for offense number
- Calculates fine based on graduated penalties
- Determines if impoundment required
- Generates TVR with unique number
- Option to immobilize vehicle

**Key Features**:
- Location tracking (barangay/city)
- Real-time violation history lookup
- Automatic fine calculation
- Impound notice generation

#### 2. Towing to Impound Yard (`TowingToImpoundForm`)
- Select TVR from impoundable violations
- Choose available impound yard (capacity check)
- Record vehicle condition and take photos
- Calculate towing fee based on vehicle type and distance
- Generate tow slip with inventory
- Update yard occupancy

**Towing Fees** (2025 LTO Rates):
- Light Vehicle: ₱1,500
- Medium Vehicle: ₱3,000
- Heavy Vehicle: ₱5,000
- Distance surcharge applicable

#### 3. Owner Notification (`NotificationForm`)
- Auto-generate notification from impoundment
- Multiple delivery methods: SMS, Email, Registered Mail, Personal
- Track delivery status
- Record response from owner
- Escalation for non-response (15-30 days)

**Notification Template**:
```
IMPOUNDMENT NOTICE

Vehicle: [Plate Number]
Violation: [Violation Type]
Date: [Date]
Location: [Impound Yard]

Fine Amount: ₱[Amount]
Towing Fee: ₱[Amount]
Storage Fee: ₱[Amount/day]

Deadline: [Date] (15-30 days)

Contact: [LTO Office]
```

#### 4. Settlement of Fines (`SettlementForm`)
- Search TVR by number or plate
- Display total fines
- Accept payment (Cash, Card, Bank Transfer, GCash, PayMaya)
- Support partial payments
- Generate official receipt
- Issue Release Order if fully paid
- Update TVR status

**Validations**:
- Payment amount must be positive
- Partial payment tracking
- Receipt number uniqueness
- Release order generation only for full payment

#### 5. Vehicle Retrieval (`RetrievalForm`)
- Verify Release Order
- Upload and verify required documents:
  - Release Order (mandatory)
  - Government ID (mandatory)
  - OR/CR (mandatory)
  - SPA (if not owner)
  - Company Authorization (if company vehicle)
- Calculate retrieval fees:
  - Towing Fee (one-time)
  - Storage Fee (days × rate)
- Vehicle inspection
- Sign inventory form
- Release vehicle

**Document Verification Checklist**:
- ✓ Release Order from issuing office
- ✓ Valid Government ID (Driver's License, Passport, etc.)
- ✓ Original OR/CR or LTO printout
- ✓ SPA if representative (notarized)
- ✓ Company authorization if company-owned

#### 6. Post-Retrieval Compliance
- Track required actions:
  - Vehicle registration (if unregistered)
  - License renewal
  - Defect repairs
  - Franchise acquisition (for PUVs)
- Set compliance deadlines
- Monitor completion
- Flag overdue items
- Generate compliance reports

### Validation Rules

#### Plate Number Validation
```csharp
// Format: XXX-123 or ABC-1234
Regex: @"^[A-Z]{2,3}-\d{3,4}$"
```

#### Contact Number Validation
```csharp
// Philippine mobile format: 09XX-XXX-XXXX or +639XX-XXX-XXXX
Regex: @"^(09|\+639)\d{2}-\d{3}-\d{4}$"
```

#### Fine Calculation Logic
```csharp
// Get offense number from violation history
int offenseNumber = GetOffenseCount(plateNumber, violationCode) + 1;

// Get fine from violation type
decimal fine = violationType.GetFineByOffenseNumber(offenseNumber);

// Check if impoundment required
bool requiresImpound = violationType.IsImpoundRequired(offenseNumber);
```

#### Fee Calculation
```csharp
// Storage fee calculation
int daysImpounded = (DateTime.Now - impoundment.TowDate).Days;
decimal storageFee = daysImpounded * impoundment.StorageFeePerDay;
decimal totalFees = impoundment.TowingFee + storageFee;
```

## UI Design Guidelines

### Color Scheme
- **Primary (Navy)**: #003366 - Headers, primary buttons
- **Secondary (Light Blue)**: #4A90E2 - Hover states, accents
- **Success (Green)**: #28A745 - Success messages, checkmarks
- **Warning (Orange)**: #FF9800 - Warnings, pending states
- **Danger (Red)**: #DC3545 - Errors, critical actions
- **Background**: #F5F5F5 - Form backgrounds
- **Text**: #333333 - Primary text

### Form Layout Standards
```
┌──────────────────────────────────────┐
│  HEADER (Navy, 60px height)          │
│  [Form Title]              [X Close] │
├──────────────────────────────────────┤
│  CONTENT PANEL (Padding: 20px)       │
│  ┌────────────────────────────────┐  │
│  │ Input Fields                   │  │
│  │ (Labels above, TextBoxes below)│  │
│  └────────────────────────────────┘  │
│  ┌────────────────────────────────┐  │
│  │ DataGridView (Full width)      │  │
│  └────────────────────────────────┘  │
├──────────────────────────────────────┤
│  FOOTER (Buttons: Right-aligned)     │
│             [Cancel] [Save] [Process]│
└──────────────────────────────────────┘
```

### Control Standards
- **Labels**: Segoe UI, 10pt, Bold for field labels
- **TextBoxes**: Height 25px, Width based on content
- **Buttons**: Height 35px, Min Width 100px
- **DataGridView**: AlternatingRowsDefaultCellStyle for readability
- **Spacing**: 10px between controls, 20px for sections

## Security Features

### Password Hashing
```csharp
// Use BCrypt or PBKDF2 for password hashing
// Current: Simple placeholder (CHANGE IN PRODUCTION!)
// Implement: BCrypt.Net-Next NuGet package
string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
bool isValid = BCrypt.Net.BCrypt.Verify(password, hashedPassword);
```

### SQL Injection Prevention
- All database operations use **parameterized queries**
- No string concatenation for SQL commands
- Stored procedures for complex operations

### Audit Trail
Every operation logged with:
- User ID and entity type
- Action performed (INSERT/UPDATE/DELETE/VIEW)
- Timestamp
- Old and new values
- IP address and machine name

### Session Management
- Auto-logout after 30 minutes of inactivity
- Max login attempts: 3 (configurable)
- Session token stored in memory only

## Reporting & Analytics

### Dashboard Statistics
- Total TVRs issued (by entity, by violation type)
- Active impoundments count
- Revenue collected (by payment method)
- Average days impounded
- Top violations (by count, by revenue)
- Yard occupancy rates
- Pending payments summary

### Export Options
- DataGridView → Excel (CSV)
- Reports → PDF generation
- Audit logs → Text file

## Troubleshooting

### Connection Issues
**Problem**: "Cannot connect to database"
**Solution**:
1. Check SQL Server service is running
2. Verify connection string in App.config
3. Test with SQL Server Management Studio
4. Check firewall settings (port 1433)
5. Ensure user has db_datareader and db_datawriter roles

### Login Issues
**Problem**: "Invalid username or password"
**Solution**:
1. Use default credentials (see Initial Login section)
2. Check Users table in database
3. Reset password via SQL:
   ```sql
   UPDATE Users SET PasswordHash = 'NewHashedPassword' WHERE Username = 'admin';
   ```

### Performance Issues
**Problem**: Slow queries
**Solution**:
1. Check indexes are created (run DatabaseSchema.sql again)
2. Analyze query execution plans
3. Consider archiving old records
4. Increase SQL Server memory allocation

### Document Upload Issues
**Problem**: Cannot upload documents
**Solution**:
1. Verify folders exist: C:\LTOImpounding\Documents\ and Photos\
2. Check write permissions
3. Verify disk space
4. Check file size limits (update in code if needed)

## Maintenance

### Regular Tasks
- **Daily**: Backup database
- **Weekly**: Review audit logs for suspicious activity
- **Monthly**: Archive old records (>1 year)
- **Quarterly**: Update violation fines per LTO issuances
- **Annually**: User access review and cleanup

### Database Maintenance
```sql
-- Backup database
BACKUP DATABASE LTOImpoundingDB 
TO DISK = 'C:\Backups\LTOImpoundingDB.bak' 
WITH FORMAT, MEDIANAME = 'LTOBackup', NAME = 'Full Backup';

-- Rebuild indexes
ALTER INDEX ALL ON TrafficViolationReceipts REBUILD;
ALTER INDEX ALL ON Impoundments REBUILD;

-- Update statistics
UPDATE STATISTICS TrafficViolationReceipts WITH FULLSCAN;
UPDATE STATISTICS Impoundments WITH FULLSCAN;
```

## Future Enhancements

### Phase 2 Features
- [ ] SMS/Email integration (Twilio, SendGrid)
- [ ] Barcode/QR code generation for TVRs
- [ ] Mobile app for enforcers (Xamarin/MAUI)
- [ ] Online payment portal
- [ ] Dashboard charts (Chart.js integration via web view)
- [ ] Automated auction system for abandoned vehicles
- [ ] Integration with LTO Central Database

### Phase 3 Features
- [ ] AI-powered violation detection (license plate recognition)
- [ ] Predictive analytics for violation trends
- [ ] Multi-language support (Filipino, English)
- [ ] Offline mode with sync capabilities
- [ ] Biometric authentication
- [ ] Blockchain for immutable audit trail

## Support & Contact

For issues, suggestions, or contributions:
- **Email**: support@ltoimpounding.gov.ph
- **Phone**: (02) 8555-1234
- **Website**: https://lto.gov.ph

## License

This system is developed for the Land Transportation Office (LTO) Philippines.
Proprietary and confidential. Unauthorized use is prohibited.

## Credits

**Developed By**: LTO IT Development Team
**Database Design**: Based on LTO 2025 Guidelines and JAO 2014-01
**Version**: 1.0.0
**Last Updated**: November 2025

---

## Quick Start Commands

### Database Setup
```powershell
# From PowerShell (Windows)
sqlcmd -S localhost -i "Database\DatabaseSchema.sql"
```

### Test Connection
```csharp
// In Visual Studio Immediate Window
DatabaseHelper.Instance.TestConnection(out string error)
```

### View Logs
```sql
-- Recent audit entries
SELECT TOP 100 * FROM AuditLog ORDER BY ActionDate DESC;

-- Today's TVRs
SELECT * FROM TrafficViolationReceipts 
WHERE CAST(ViolationDate AS DATE) = CAST(GETDATE() AS DATE);
```

---

**Remember**: Change all default passwords immediately after deployment!
