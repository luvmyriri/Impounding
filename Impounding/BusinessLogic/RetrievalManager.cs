using System;
using System.Collections.Generic;
using System.Data;
using Impounding.Data;

namespace Impounding.BusinessLogic
{
    /// <summary>
    /// Business logic for Vehicle Retrieval operations
    /// </summary>
    public class RetrievalManager
    {
        private readonly DatabaseHelper _db;

        public RetrievalManager()
        {
            _db = DatabaseHelper.Instance;
        }

        /// <summary>
        /// Get settlements ready for retrieval (with release orders)
        /// </summary>
        public DataTable GetPendingRetrievals()
        {
            SettlementManager settlementManager = new SettlementManager();
            return settlementManager.GetSettlementsWithReleaseOrders();
        }

        /// <summary>
        /// Get settlements ready for retrieval (alias)
        /// </summary>
        public DataTable GetSettlementsReadyForRetrieval()
        {
            return GetPendingRetrievals();
        }

        /// <summary>
        /// Process vehicle retrieval
        /// </summary>
        public int ProcessRetrieval(int impoundmentID, int settlementID, string retrieverName,
                                    string relationshipToOwner, string governmentIDType, string governmentIDNumber,
                                    string vehicleConditionOnRelease, string notes = null)
        {
            // Get impoundment details and calculate fees
            ImpoundmentManager impoundmentManager = new ImpoundmentManager();
            var fees = impoundmentManager.CalculateCurrentFees(impoundmentID);

            decimal towingFee = fees["TowingFee"];
            decimal storageFee = fees["StorageFee"];
            decimal totalFees = fees["TotalFees"];
            int daysImpounded = (int)fees["DaysImpounded"];

            // Generate retrieval number
            string retrievalSlipNumber = GenerateRetrievalNumber();

            // Insert retrieval record
            string insertQuery = @"INSERT INTO Retrievals 
                (RetrievalSlipNumber, ImpoundmentID, SettlementID, RetrievalDate, RetrieverName,
                 RelationshipToOwner, GovernmentIDType, GovernmentIDNumber, TotalFees,
                 DaysImpounded, InventorySigned, InventorySignDate, ProcessedByUserID, 
                 VehicleConditionOnRelease, Status, Notes, CreatedDate)
                OUTPUT INSERTED.RetrievalID
                VALUES (@RetrievalSlipNumber, @ImpoundmentID, @SettlementID, GETDATE(), @RetrieverName,
                 @RelationshipToOwner, @GovernmentIDType, @GovernmentIDNumber, @TotalFees,
                 @DaysImpounded, 1, GETDATE(), @ProcessedByUserID, @VehicleConditionOnRelease, 
                 'Released', @Notes, GETDATE())";

            var parameters = new Dictionary<string, object>
            {
                { "@RetrievalSlipNumber", retrievalSlipNumber },
                { "@ImpoundmentID", impoundmentID },
                { "@SettlementID", settlementID },
                { "@RetrieverName", retrieverName },
                { "@RelationshipToOwner", relationshipToOwner },
                { "@GovernmentIDType", governmentIDType },
                { "@GovernmentIDNumber", governmentIDNumber },
                { "@TotalTowingFee", towingFee },
                { "@TotalStorageFee", storageFee },
                { "@TotalFeesCollected", totalFees },
                { "@DaysImpounded", daysImpounded },
                { "@ProcessedByUserID", SessionManager.GetCurrentUserID() },
                { "@VehicleConditionOnRelease", vehicleConditionOnRelease },
                { "@Notes", notes ?? (object)DBNull.Value }
            };

            object result = _db.ExecuteScalar(insertQuery, parameters);
            int retrievalID = Convert.ToInt32(result);

            // Release the impoundment
            impoundmentManager.ReleaseImpoundment(impoundmentID);

            // Log audit
            _db.LogAudit("Retrievals", retrievalID, "INSERT",
                        SessionManager.GetCurrentUserID(), SessionManager.GetCurrentUserEntityType(),
                        null, $"Vehicle retrieved. Retrieval No: {retrievalSlipNumber}");

            return retrievalID;
        }

        /// <summary>
        /// Upload retrieval document
        /// </summary>
        public int UploadDocument(int impoundmentID, string documentType, string documentPath)
        {
            string insertQuery = @"INSERT INTO RetrievalDocuments 
                (ImpoundmentID, DocumentType, DocumentPath, UploadedDate, UploadedByUserID, IsVerified)
                OUTPUT INSERTED.DocumentID
                VALUES (@ImpoundmentID, @DocumentType, @DocumentPath, GETDATE(), @UploadedByUserID, 0)";

            var parameters = new Dictionary<string, object>
            {
                { "@ImpoundmentID", impoundmentID },
                { "@DocumentType", documentType },
                { "@DocumentPath", documentPath },
                { "@UploadedByUserID", SessionManager.GetCurrentUserID() }
            };

            object result = _db.ExecuteScalar(insertQuery, parameters);
            return Convert.ToInt32(result);
        }

        /// <summary>
        /// Verify retrieval document
        /// </summary>
        public void VerifyDocument(int documentID)
        {
            string updateQuery = @"UPDATE RetrievalDocuments 
                                 SET IsVerified = 1, VerifiedByUserID = @VerifiedByUserID, VerificationDate = GETDATE()
                                 WHERE DocumentID = @DocumentID";

            var parameters = new Dictionary<string, object>
            {
                { "@DocumentID", documentID },
                { "@VerifiedByUserID", SessionManager.GetCurrentUserID() }
            };

            _db.ExecuteNonQuery(updateQuery, parameters);
        }

        /// <summary>
        /// Get uploaded documents for an impoundment
        /// </summary>
        public DataTable GetDocuments(int impoundmentID)
        {
            string query = @"SELECT rd.*, u.FullName AS UploadedBy, v.FullName AS VerifiedBy
                           FROM RetrievalDocuments rd
                           INNER JOIN Users u ON rd.UploadedByUserID = u.UserID
                           LEFT JOIN Users v ON rd.VerifiedByUserID = v.UserID
                           WHERE rd.ImpoundmentID = @ImpoundmentID
                           ORDER BY rd.UploadedDate DESC";

            var parameters = new Dictionary<string, object> { { "@ImpoundmentID", impoundmentID } };
            return _db.ExecuteQuery(query, parameters);
        }

        /// <summary>
        /// Create vehicle inspection record
        /// </summary>
        public int CreateInspection(int impoundmentID, bool hasDefects, string defectsFound, 
                                    string repairsRequired, bool repairsCompleted, string notes)
        {
            string status = hasDefects ? (repairsCompleted ? "Passed" : "Pending Repairs") : "Passed";

            string insertQuery = @"INSERT INTO VehicleInspections 
                (ImpoundmentID, InspectionDate, InspectorUserID, HasDefects, DefectsFound,
                 RepairsRequired, RepairsCompleted, RepairCompletionDate, InspectionStatus, Notes, CreatedDate)
                OUTPUT INSERTED.InspectionID
                VALUES (@ImpoundmentID, GETDATE(), @InspectorUserID, @HasDefects, @DefectsFound,
                 @RepairsRequired, @RepairsCompleted, @RepairCompletionDate, @InspectionStatus, @Notes, GETDATE())";

            var parameters = new Dictionary<string, object>
            {
                { "@ImpoundmentID", impoundmentID },
                { "@InspectorUserID", SessionManager.GetCurrentUserID() },
                { "@HasDefects", hasDefects },
                { "@DefectsFound", defectsFound ?? (object)DBNull.Value },
                { "@RepairsRequired", repairsRequired ?? (object)DBNull.Value },
                { "@RepairsCompleted", repairsCompleted },
                { "@RepairCompletionDate", repairsCompleted ? (object)DateTime.Now : DBNull.Value },
                { "@InspectionStatus", status },
                { "@Notes", notes ?? (object)DBNull.Value }
            };

            object result = _db.ExecuteScalar(insertQuery, parameters);
            return Convert.ToInt32(result);
        }

        /// <summary>
        /// Generate retrieval number
        /// </summary>
        private string GenerateRetrievalNumber()
        {
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            return $"RET-{timestamp}";
        }

        /// <summary>
        /// Generate retrieval slip text
        /// </summary>
        public string GenerateRetrievalSlip(int retrievalID)
        {
            string query = @"SELECT r.*, i.ImpoundNumber, v.PlateNumber, v.Make, v.Model,
                           s.ReleaseOrderNumber, u.FullName AS ProcessedBy, iy.YardName
                           FROM Retrievals r
                           INNER JOIN Impoundments i ON r.ImpoundmentID = i.ImpoundmentID
                           INNER JOIN Vehicles v ON i.VehicleID = v.VehicleID
                           INNER JOIN Settlements s ON r.SettlementID = s.SettlementID
                           INNER JOIN Users u ON r.ProcessedByUserID = u.UserID
                           INNER JOIN ImpoundYards iy ON i.ImpoundYardID = iy.ImpoundYardID
                           WHERE r.RetrievalID = @RetrievalID";

            var parameters = new Dictionary<string, object> { { "@RetrievalID", retrievalID } };
            DataTable dt = _db.ExecuteQuery(query, parameters);

            if (dt.Rows.Count == 0) return "Retrieval not found.";

            DataRow row = dt.Rows[0];

            string slip = $@"
=====================================
     VEHICLE RELEASE SLIP
  Land Transportation Office (LTO)
=====================================

Retrieval No: {row["RetrievalNumber"]}
Date: {Convert.ToDateTime(row["RetrievalDate"]):yyyy-MM-dd HH:mm}

Impound No: {row["ImpoundNumber"]}
Release Order No: {row["ReleaseOrderNumber"]}

VEHICLE INFORMATION
-----------------------------------
Plate Number: {row["PlateNumber"]}
Make/Model: {row["Make"]} {row["Model"]}
Impound Yard: {row["YardName"]}
Days Impounded: {row["DaysImpounded"]} days

RETRIEVER INFORMATION
-----------------------------------
Name: {row["RetrieverName"]}
Relationship: {row["RelationshipToOwner"]}
ID Type: {row["GovernmentIDType"]}
ID Number: {row["GovernmentIDNumber"]}

FEES COLLECTED
-----------------------------------
Towing Fee: ₱{Convert.ToDecimal(row["TotalTowingFee"]):N2}
Storage Fee: ₱{Convert.ToDecimal(row["TotalStorageFee"]):N2}
TOTAL PAID: ₱{Convert.ToDecimal(row["TotalFeesCollected"]):N2}

VEHICLE CONDITION
-----------------------------------
{row["VehicleConditionOnRelease"]}

INVENTORY SIGNED: {(Convert.ToBoolean(row["InventorySigned"]) ? "YES" : "NO")}
Sign Date: {Convert.ToDateTime(row["InventorySignDate"]):yyyy-MM-dd HH:mm}

Processed By: {row["ProcessedBy"]}
Status: {row["Status"]}

=====================================
  VEHICLE RELEASED - KEEP COPY
=====================================
";

            return slip;
        }

        /// <summary>
        /// Get retrieval history
        /// </summary>
        public DataTable GetRetrievalHistory(DateTime? startDate = null, DateTime? endDate = null)
        {
            string query = @"SELECT r.RetrievalID, r.RetrievalNumber, r.RetrievalDate, r.RetrieverName,
                           v.PlateNumber, i.ImpoundNumber, r.TotalFeesCollected, r.DaysImpounded, r.Status
                           FROM Retrievals r
                           INNER JOIN Impoundments i ON r.ImpoundmentID = i.ImpoundmentID
                           INNER JOIN Vehicles v ON i.VehicleID = v.VehicleID
                           WHERE 1=1";

            var parameters = new Dictionary<string, object>();

            if (startDate.HasValue)
            {
                query += " AND r.RetrievalDate >= @StartDate";
                parameters.Add("@StartDate", startDate.Value);
            }

            if (endDate.HasValue)
            {
                query += " AND r.RetrievalDate <= @EndDate";
                parameters.Add("@EndDate", endDate.Value);
            }

            query += " ORDER BY r.RetrievalDate DESC";

            return _db.ExecuteQuery(query, parameters);
        }
    }
}
