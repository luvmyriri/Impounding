using Impounding.Data;
using Impounding.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Impounding.BusinessLogic
{
    /// <summary>
    /// Business logic for Traffic Violation Receipt (TVR) operations
    /// </summary>
    public class TVRManager
    {
        private readonly DatabaseHelper _db;

        public TVRManager()
        {
            _db = DatabaseHelper.Instance;
        }

        /// <summary>
        /// Get all active violation types from database
        /// </summary>
        public DataTable GetActiveViolationTypes()
        {
            string query = @"SELECT ViolationTypeID, ViolationCode, ViolationName, Description,
                           Fine1stOffense, Fine2ndOffense, Fine3rdOffense, Fine4thOffense,
                           ImpoundTrigger, ImpoundDuration, AdditionalPenalty
                           FROM ViolationTypes 
                           WHERE IsActive = 1 
                           ORDER BY ViolationName";
            
            return _db.ExecuteQuery(query);
        }

        /// <summary>
        /// Get violation types (alias for GetActiveViolationTypes)
        /// </summary>
        public DataTable GetViolationTypes()
        {
            return GetActiveViolationTypes();
        }

        /// <summary>
        /// Get or create vehicle in database
        /// </summary>
        public int GetOrCreateVehicle(string plateNumber, string make = null, string model = null, 
                                      string vehicleType = "Light", string registrationStatus = "Unregistered")
        {
            // Check if vehicle exists
            string checkQuery = "SELECT VehicleID FROM Vehicles WHERE PlateNumber = @PlateNumber";
            var checkParams = new Dictionary<string, object> { { "@PlateNumber", plateNumber } };
            
            DataTable dt = _db.ExecuteQuery(checkQuery, checkParams);
            
            if (dt.Rows.Count > 0)
            {
                return Convert.ToInt32(dt.Rows[0]["VehicleID"]);
            }

            // Insert new vehicle
            string insertQuery = @"INSERT INTO Vehicles (PlateNumber, Make, Model, VehicleType, RegistrationStatus, CreatedDate)
                                 OUTPUT INSERTED.VehicleID
                                 VALUES (@PlateNumber, @Make, @Model, @VehicleType, @RegistrationStatus, GETDATE())";
            
            var insertParams = new Dictionary<string, object>
            {
                { "@PlateNumber", plateNumber },
                { "@Make", make ?? "Unknown" },
                { "@Model", model ?? "Unknown" },
                { "@VehicleType", vehicleType },
                { "@RegistrationStatus", registrationStatus }
            };

            object result = _db.ExecuteScalar(insertQuery, insertParams);
            return Convert.ToInt32(result);
        }

        /// <summary>
        /// Get violation history count for graduated penalties
        /// </summary>
        public int GetOffenseNumber(string plateNumber, string violationCode)
        {
            var parameters = new Dictionary<string, object>
            {
                { "@PlateNumber", plateNumber },
                { "@ViolationCode", violationCode }
            };

            DataTable dt = _db.ExecuteStoredProcedure("sp_GetViolationHistory", parameters);
            
            return dt.Rows.Count + 1; // Current offense number
        }

        /// <summary>
        /// Get violation type details by code
        /// </summary>
        public ViolationType GetViolationTypeByCode(string violationCode)
        {
            string query = @"SELECT * FROM ViolationTypes WHERE ViolationCode = @ViolationCode AND IsActive = 1";
            var parameters = new Dictionary<string, object> { { "@ViolationCode", violationCode } };
            
            DataTable dt = _db.ExecuteQuery(query, parameters);
            
            if (dt.Rows.Count == 0) return null;

            DataRow row = dt.Rows[0];
            return new ViolationType
            {
                ViolationTypeID = Convert.ToInt32(row["ViolationTypeID"]),
                ViolationCategoryID = Convert.ToInt32(row["ViolationCategoryID"]),
                ViolationCode = row["ViolationCode"].ToString(),
                ViolationName = row["ViolationName"].ToString(),
                Description = row["Description"].ToString(),
                Fine1stOffense = Convert.ToDecimal(row["Fine1stOffense"]),
                Fine2ndOffense = row["Fine2ndOffense"] != DBNull.Value ? Convert.ToDecimal(row["Fine2ndOffense"]) : (decimal?)null,
                Fine3rdOffense = row["Fine3rdOffense"] != DBNull.Value ? Convert.ToDecimal(row["Fine3rdOffense"]) : (decimal?)null,
                Fine4thOffense = row["Fine4thOffense"] != DBNull.Value ? Convert.ToDecimal(row["Fine4thOffense"]) : (decimal?)null,
                ImpoundTrigger = row["ImpoundTrigger"].ToString(),
                ImpoundDuration = row["ImpoundDuration"].ToString(),
                AdditionalPenalty = row["AdditionalPenalty"].ToString(),
                IsActive = Convert.ToBoolean(row["IsActive"])
            };
        }

        /// <summary>
        /// Create and save a new TVR
        /// </summary>
        public int CreateTVR(string plateNumber, string violationCode, string driverName, 
                            string violationLocation, string notes = null)
        {
            // Get or create vehicle
            int vehicleID = GetOrCreateVehicle(plateNumber);

            // Get violation type
            ViolationType violationType = GetViolationTypeByCode(violationCode);
            if (violationType == null)
            {
                throw new Exception($"Violation code '{violationCode}' not found.");
            }

            // Get offense number
            int offenseNumber = GetOffenseNumber(plateNumber, violationCode);

            // Calculate fine based on offense number
            decimal fineAmount = violationType.GetFineByOffenseNumber(offenseNumber);

            // Check if impoundment is required
            bool isImpoundable = violationType.IsImpoundRequired(offenseNumber);

            // Generate TVR number
            string tvrNumber = GenerateTVRNumber();

            // Build impound notice
            string impoundNotice = isImpoundable 
                ? $"IMPOUND REQUIRED: {violationType.ImpoundDuration}. {violationType.AdditionalPenalty}"
                : "No impoundment required.";

            // Insert TVR
            string insertQuery = @"INSERT INTO TrafficViolationReceipts 
                (TVRNumber, VehicleID, ViolationTypeID, EnforcerUserID, EnforcerEntity,
                 DriverName, ViolationDate, ViolationLocation, OffenseNumber, FineAmount,
                 ImpoundNotice, IsImpoundable, VehicleImmobilized, Status, CreatedDate)
                OUTPUT INSERTED.TVRID
                VALUES (@TVRNumber, @VehicleID, @ViolationTypeID, @EnforcerUserID, @EnforcerEntity,
                 @DriverName, GETDATE(), @ViolationLocation, @OffenseNumber, @FineAmount,
                 @ImpoundNotice, @IsImpoundable, 0, 'Issued', GETDATE())";

            var parameters = new Dictionary<string, object>
            {
                { "@TVRNumber", tvrNumber },
                { "@VehicleID", vehicleID },
                { "@ViolationTypeID", violationType.ViolationTypeID },
                { "@EnforcerUserID", SessionManager.GetCurrentUserID() },
                { "@EnforcerEntity", SessionManager.GetCurrentUserEntityType() },
                { "@DriverName", driverName },
                { "@ViolationLocation", violationLocation },
                { "@OffenseNumber", offenseNumber },
                { "@FineAmount", fineAmount },
                { "@ImpoundNotice", impoundNotice },
                { "@IsImpoundable", isImpoundable }
            };

            object result = _db.ExecuteScalar(insertQuery, parameters);
            int tvrID = Convert.ToInt32(result);

            // Log audit
            _db.LogAudit("TrafficViolationReceipts", tvrID, "INSERT",
                        SessionManager.GetCurrentUserID(), SessionManager.GetCurrentUserEntityType(),
                        null, $"TVR {tvrNumber} created for vehicle {plateNumber}");

            return tvrID;
        }

        /// <summary>
        /// Generate unique TVR number
        /// </summary>
        private string GenerateTVRNumber()
        {
            string prefix = SessionManager.GetCurrentUserEntityType();
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            return $"{prefix}-{timestamp}";
        }

        /// <summary>
        /// Get all TVRs with optional filtering
        /// </summary>
        public DataTable GetTVRs(string status = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            string query = @"SELECT t.TVRID, t.TVRNumber, v.PlateNumber, vt.ViolationName, 
                           t.DriverName, t.ViolationLocation, t.OffenseNumber, t.FineAmount,
                           t.IsImpoundable, t.Status, t.ViolationDate, t.EnforcerEntity
                           FROM TrafficViolationReceipts t
                           INNER JOIN Vehicles v ON t.VehicleID = v.VehicleID
                           INNER JOIN ViolationTypes vt ON t.ViolationTypeID = vt.ViolationTypeID
                           WHERE 1=1";

            var parameters = new Dictionary<string, object>();

            if (!string.IsNullOrEmpty(status))
            {
                query += " AND t.Status = @Status";
                parameters.Add("@Status", status);
            }

            if (startDate.HasValue)
            {
                query += " AND t.ViolationDate >= @StartDate";
                parameters.Add("@StartDate", startDate.Value);
            }

            if (endDate.HasValue)
            {
                query += " AND t.ViolationDate <= @EndDate";
                parameters.Add("@EndDate", endDate.Value);
            }

            query += " ORDER BY t.ViolationDate DESC";

            return _db.ExecuteQuery(query, parameters);
        }

        /// <summary>
        /// Get impoundable TVRs (for towing)
        /// </summary>
        public DataTable GetImpoundableTVRs()
        {
            string query = @"SELECT t.TVRID, t.TVRNumber, v.PlateNumber, v.VehicleType, vt.ViolationName,
                           t.DriverName, t.ViolationLocation, t.FineAmount, t.ViolationDate,
                           t.ImpoundNotice
                           FROM TrafficViolationReceipts t
                           INNER JOIN Vehicles v ON t.VehicleID = v.VehicleID
                           INNER JOIN ViolationTypes vt ON t.ViolationTypeID = vt.ViolationTypeID
                           WHERE t.IsImpoundable = 1 
                           AND t.TVRID NOT IN (SELECT TVRID FROM Impoundments)
                           AND t.Status = 'Issued'
                           ORDER BY t.ViolationDate DESC";

            return _db.ExecuteQuery(query);
        }

        /// <summary>
        /// Update TVR status
        /// </summary>
        public void UpdateTVRStatus(int tvrID, string newStatus)
        {
            var validStatuses = new[] { "Issued", "Pending Payment", "Paid", "Contested", "Cancelled", "Impounded" }; // Original constraint
            if (!validStatuses.Contains(newStatus))
            {
                // Fallback or log; adjust as needed
                newStatus = "Issued"; // Safe default
                                      // Optional: MessageBox.Show($"Invalid status '{newStatus}'; using 'Issued' instead.", "Warning");
            }

            string query = "UPDATE TrafficViolationReceipts SET Status = @Status, UpdatedDate = GETDATE() WHERE TVRID = @TVRID";
            var parameters = new Dictionary<string, object>
    {
        { "@Status", newStatus },
        { "@TVRID", tvrID }
    };

            _db.ExecuteNonQuery(query, parameters);

            // Log audit...
            _db.LogAudit("TrafficViolationReceipts", tvrID, "UPDATE",
                        SessionManager.GetCurrentUserID(), SessionManager.GetCurrentUserEntityType(),
                        null, $"Status updated to {newStatus}");
        }
        /// <summary>
        /// Immobilize vehicle for TVR
        /// </summary>
        public void ImmobilizeVehicle(int tvrID)
        {
            string query = "UPDATE TrafficViolationReceipts SET VehicleImmobilized = 1, UpdatedDate = GETDATE() WHERE TVRID = @TVRID";
            var parameters = new Dictionary<string, object> { { "@TVRID", tvrID } };

            _db.ExecuteNonQuery(query, parameters);

            // Log audit
            _db.LogAudit("TrafficViolationReceipts", tvrID, "UPDATE",
                        SessionManager.GetCurrentUserID(), SessionManager.GetCurrentUserEntityType(),
                        null, "Vehicle immobilized");
        }

        /// <summary>
        /// Force-set the TVR as impoundable (or not) after issuance.
        /// Updates IsImpoundable and optionally ImpoundNotice.
        /// </summary>
        public void SetImpoundable(int tvrID, bool impoundable, string impoundNotice = null)
        {
            string query = "UPDATE TrafficViolationReceipts SET IsImpoundable = @Imp, " +
                           "ImpoundNotice = ISNULL(@Notice, ImpoundNotice), UpdatedDate = GETDATE() WHERE TVRID = @TVRID";
            var parameters = new Dictionary<string, object>
            {
                { "@Imp", impoundable },
                { "@Notice", (object)(impoundNotice ?? (impoundable ? "IMPOUND REQUIRED" : null)) ?? DBNull.Value },
                { "@TVRID", tvrID }
            };

            _db.ExecuteNonQuery(query, parameters);

            _db.LogAudit("TrafficViolationReceipts", tvrID, "UPDATE",
                        SessionManager.GetCurrentUserID(), SessionManager.GetCurrentUserEntityType(),
                        null, impoundable ? "Marked as impoundable" : "Marked as not impoundable");
        }
    }
}
