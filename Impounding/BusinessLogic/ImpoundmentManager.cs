using System;
using System.Collections.Generic;
using System.Data;
using Impounding.Data;
using Impounding.Models;

namespace Impounding.BusinessLogic
{
    /// <summary>
    /// Business logic for Impoundment operations (Towing and Yard Management)
    /// </summary>
    public class ImpoundmentManager
    {
        private readonly DatabaseHelper _db;

        public ImpoundmentManager()
        {
            _db = DatabaseHelper.Instance;
        }

        /// <summary>
        /// Get all available impound yards with capacity
        /// </summary>
        public DataTable GetAvailableImpoundYards()
        {
            string query = @"SELECT ImpoundYardID AS YardID, YardName, YardCode, 
                           Address + ', ' + City + ', ' + Barangay AS YardLocation, 
                           Capacity AS MaxCapacity, CurrentOccupancy, 
                           (Capacity - CurrentOccupancy) AS AvailableSpace,
                           ManagingEntity AS ManagedByEntity
                           FROM ImpoundYards 
                           WHERE IsActive = 1 AND CurrentOccupancy < Capacity
                           ORDER BY YardName";
            
            return _db.ExecuteQuery(query);
        }

        /// <summary>
        /// Get all available yards (alias for GetAvailableImpoundYards)
        /// </summary>
        public DataTable GetAvailableYards()
        {
            return GetAvailableImpoundYards();
        }

        /// <summary>
        /// Get impound yard details by ID
        /// </summary>
        public ImpoundYard GetImpoundYardByID(int yardID)
        {
            string query = "SELECT * FROM ImpoundYards WHERE ImpoundYardID = @YardID";
            var parameters = new Dictionary<string, object> { { "@YardID", yardID } };
            
            DataTable dt = _db.ExecuteQuery(query, parameters);
            
            if (dt.Rows.Count == 0) return null;

            DataRow row = dt.Rows[0];
            return new ImpoundYard
            {
                ImpoundYardID = Convert.ToInt32(row["ImpoundYardID"]),
                YardName = row["YardName"].ToString(),
                YardCode = row["YardCode"].ToString(),
                Address = row["Address"].ToString(),
                City = row["City"].ToString(),
                Barangay = row["Barangay"].ToString(),
                ContactNumber = row["ContactNumber"].ToString(),
                ManagingEntity = row["ManagingEntity"].ToString(),
                Capacity = Convert.ToInt32(row["Capacity"]),
                CurrentOccupancy = Convert.ToInt32(row["CurrentOccupancy"]),
                IsActive = Convert.ToBoolean(row["IsActive"]),
                CreatedDate = Convert.ToDateTime(row["CreatedDate"])
            };
        }

        /// <summary>
        /// Create impoundment record
        /// </summary>
        public int CreateImpoundment(int tvrID, int yardID, string towLocation, 
                                     decimal towingFee, decimal storageFeePerDay,
                                     string vehicleCondition, int? towingCompanyUserID = null)
        {
            // Check yard capacity
            ImpoundYard yard = GetImpoundYardByID(yardID);
            if (yard == null || !yard.HasCapacity())
            {
                throw new Exception("Selected impound yard is at full capacity.");
            }

            // Get vehicle ID from TVR
            string getTVRQuery = "SELECT VehicleID FROM TrafficViolationReceipts WHERE TVRID = @TVRID";
            var getTVRParams = new Dictionary<string, object> { { "@TVRID", tvrID } };
            DataTable tvrData = _db.ExecuteQuery(getTVRQuery, getTVRParams);
            
            if (tvrData.Rows.Count == 0)
            {
                throw new Exception($"TVR with ID {tvrID} not found.");
            }

            int vehicleID = Convert.ToInt32(tvrData.Rows[0]["VehicleID"]);

            // Generate impound number
            string impoundNumber = GenerateImpoundNumber();

            // Calculate expected release date (30 days default)
            DateTime expectedReleaseDate = DateTime.Now.AddDays(30);

            // Insert impoundment record
            string insertQuery = @"INSERT INTO Impoundments 
                (ImpoundNumber, TVRID, VehicleID, ImpoundYardID, TowingCompanyUserID,
                 TowDate, TowLocation, TowingFee, StorageFeePerDay, VehicleConditionOnTow,
                 ImpoundReason, ExpectedReleaseDate, Status, CreatedDate)
                OUTPUT INSERTED.ImpoundmentID
                VALUES (@ImpoundNumber, @TVRID, @VehicleID, @ImpoundYardID, @TowingCompanyUserID,
                 GETDATE(), @TowLocation, @TowingFee, @StorageFeePerDay, @VehicleCondition,
                 @ImpoundReason, @ExpectedReleaseDate, 'Active', GETDATE())";

            var parameters = new Dictionary<string, object>
            {
                { "@ImpoundNumber", impoundNumber },
                { "@TVRID", tvrID },
                { "@VehicleID", vehicleID },
                { "@ImpoundYardID", yardID },
                { "@TowingCompanyUserID", towingCompanyUserID ?? (object)DBNull.Value },
                { "@TowLocation", towLocation },
                { "@TowingFee", towingFee },
                { "@StorageFeePerDay", storageFeePerDay },
                { "@VehicleCondition", vehicleCondition },
                { "@ImpoundReason", "Traffic violation - impoundable offense" },
                { "@ExpectedReleaseDate", expectedReleaseDate }
            };

            object result = _db.ExecuteScalar(insertQuery, parameters);
            int impoundmentID = Convert.ToInt32(result);

            // Update yard occupancy
            UpdateYardOccupancy(yardID, 1);

            // Update TVR status to an allowed value (avoid CHECK constraint conflicts)
            _db.ExecuteNonQuery(
                "UPDATE TrafficViolationReceipts SET Status = 'Pending Payment', UpdatedDate = GETDATE() WHERE TVRID = @TVRID",
                new Dictionary<string, object> { { "@TVRID", tvrID } }
            );

            // Log audit
            _db.LogAudit("Impoundments", impoundmentID, "INSERT",
                        SessionManager.GetCurrentUserID(), SessionManager.GetCurrentUserEntityType(),
                        null, $"Impoundment {impoundNumber} created for TVR ID {tvrID}");

            return impoundmentID;
        }

        /// <summary>
        /// Generate unique impound number
        /// </summary>
        private string GenerateImpoundNumber()
        {
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            return $"IMP-{timestamp}";
        }

        /// <summary>
        /// Update impound yard occupancy
        /// </summary>
        private void UpdateYardOccupancy(int yardID, int change)
        {
            string query = "UPDATE ImpoundYards SET CurrentOccupancy = CurrentOccupancy + @Change WHERE ImpoundYardID = @YardID";
            var parameters = new Dictionary<string, object>
            {
                { "@Change", change },
                { "@YardID", yardID }
            };

            _db.ExecuteNonQuery(query, parameters);
        }

        /// <summary>
        /// Get all active impoundments
        /// </summary>
        public DataTable GetActiveImpoundments()
        {
            string query = "SELECT * FROM vw_ActiveImpoundments ORDER BY TowDate DESC";
            return _db.ExecuteQuery(query);
        }

        /// <summary>
        /// Get impoundment by ID
        /// </summary>
        public DataTable GetImpoundmentByID(int impoundmentID)
        {
            string query = @"SELECT i.*, v.PlateNumber, v.Make, v.Model, iy.YardName, iy.Address AS YardAddress
                           FROM Impoundments i
                           INNER JOIN Vehicles v ON i.VehicleID = v.VehicleID
                           INNER JOIN ImpoundYards iy ON i.ImpoundYardID = iy.ImpoundYardID
                           WHERE i.ImpoundmentID = @ImpoundmentID";
            
            var parameters = new Dictionary<string, object> { { "@ImpoundmentID", impoundmentID } };
            return _db.ExecuteQuery(query, parameters);
        }

        /// <summary>
        /// Calculate current fees for an impoundment
        /// </summary>
        public Dictionary<string, decimal> CalculateCurrentFees(int impoundmentID)
        {
            var outputParams = new List<string> { "@TotalFees", "@DaysImpounded" };
            var inputParams = new Dictionary<string, object> { { "@ImpoundmentID", impoundmentID } };
            
            var results = _db.ExecuteStoredProcedureWithOutput("sp_CalculateRetrievalFees", inputParams, outputParams);

            decimal totalFees = results.ContainsKey("@TotalFees") && results["@TotalFees"] != DBNull.Value 
                              ? Convert.ToDecimal(results["@TotalFees"]) : 0m;
            
            int daysImpounded = results.ContainsKey("@DaysImpounded") && results["@DaysImpounded"] != DBNull.Value
                              ? Convert.ToInt32(results["@DaysImpounded"]) : 0;

            // Get base fees
            string query = "SELECT TowingFee, StorageFeePerDay FROM Impoundments WHERE ImpoundmentID = @ImpoundmentID";
            var parameters = new Dictionary<string, object> { { "@ImpoundmentID", impoundmentID } };
            DataTable dt = _db.ExecuteQuery(query, parameters);

            decimal towingFee = 0m;
            decimal storageFee = 0m;

            if (dt.Rows.Count > 0)
            {
                towingFee = Convert.ToDecimal(dt.Rows[0]["TowingFee"]);
                decimal storageFeePerDay = Convert.ToDecimal(dt.Rows[0]["StorageFeePerDay"]);
                storageFee = daysImpounded * storageFeePerDay;
            }

            return new Dictionary<string, decimal>
            {
                { "TowingFee", towingFee },
                { "StorageFee", storageFee },
                { "TotalFees", totalFees },
                { "DaysImpounded", daysImpounded }
            };
        }

        /// <summary>
        /// Calculate towing fee based on vehicle type
        /// </summary>
        public decimal CalculateTowingFee(string vehicleType)
        {
            switch (vehicleType)
            {
                case "Light":
                case "Motorcycle":
                case "Tricycle":
                    return 1500m;
                case "Medium":
                case "PUV":
                case "PUJ":
                    return 3000m;
                case "Heavy":
                    return 5000m;
                default:
                    return 1500m;
            }
        }

        /// <summary>
        /// Release impounded vehicle
        /// </summary>
        public void ReleaseImpoundment(int impoundmentID)
        {
            // Get impoundment details
            string query = "SELECT ImpoundYardID, Status FROM Impoundments WHERE ImpoundmentID = @ImpoundmentID";
            var parameters = new Dictionary<string, object> { { "@ImpoundmentID", impoundmentID } };
            DataTable dt = _db.ExecuteQuery(query, parameters);

            if (dt.Rows.Count == 0)
            {
                throw new Exception($"Impoundment {impoundmentID} not found.");
            }

            string currentStatus = dt.Rows[0]["Status"].ToString();
            if (currentStatus != "Active")
            {
                throw new Exception($"Impoundment is not active (current status: {currentStatus}).");
            }

            int yardID = Convert.ToInt32(dt.Rows[0]["ImpoundYardID"]);

            // Update impoundment status
            string updateQuery = @"UPDATE Impoundments 
                                 SET Status = 'Released', ActualReleaseDate = GETDATE(), UpdatedDate = GETDATE()
                                 WHERE ImpoundmentID = @ImpoundmentID";
            
            _db.ExecuteNonQuery(updateQuery, new Dictionary<string, object> { { "@ImpoundmentID", impoundmentID } });

            // Update yard occupancy
            UpdateYardOccupancy(yardID, -1);

            // Log audit
            _db.LogAudit("Impoundments", impoundmentID, "UPDATE",
                        SessionManager.GetCurrentUserID(), SessionManager.GetCurrentUserEntityType(),
                        currentStatus, "Released");
        }
    }
}
