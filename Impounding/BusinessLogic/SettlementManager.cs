using System;
using System.Collections.Generic;
using System.Data;
using Impounding.Data;

namespace Impounding.BusinessLogic
{
    /// <summary>
    /// Business logic for Settlement (Payment) operations
    /// </summary>
    public class SettlementManager
    {
        private readonly DatabaseHelper _db;

        public SettlementManager()
        {
            _db = DatabaseHelper.Instance;
        }

        /// <summary>
        /// Get pending payments (unpaid or partially paid TVRs)
        /// </summary>
        public DataTable GetPendingPayments()
        {
            string query = "SELECT * FROM vw_PendingPayments ORDER BY ViolationDate DESC";
            return _db.ExecuteQuery(query);
        }

        /// <summary>
        /// Get TVR details for settlement
        /// </summary>
        public DataTable GetTVRForSettlement(string tvrNumber)
        {
            string query = @"SELECT t.TVRID, t.TVRNumber, v.PlateNumber, vt.ViolationName,
                           t.FineAmount, t.ViolationDate, t.Status, t.DriverName,
                           ISNULL(s.PaymentAmount, 0) AS PaidAmount,
                           (t.FineAmount - ISNULL(s.PaymentAmount, 0)) AS BalanceDue
                           FROM TrafficViolationReceipts t
                           INNER JOIN Vehicles v ON t.VehicleID = v.VehicleID
                           INNER JOIN ViolationTypes vt ON t.ViolationTypeID = vt.ViolationTypeID
                           LEFT JOIN (
                               SELECT TVRID, SUM(PaymentAmount) AS PaymentAmount 
                               FROM Settlements 
                               GROUP BY TVRID
                           ) s ON t.TVRID = s.TVRID
                           WHERE t.TVRNumber = @TVRNumber";
            
            var parameters = new Dictionary<string, object> { { "@TVRNumber", tvrNumber } };
            return _db.ExecuteQuery(query, parameters);
        }

        /// <summary>
        /// Process payment for TVR
        /// </summary>
        public int ProcessPayment(int tvrID, decimal paymentAmount, string paymentMethod, 
                                  string processingOffice, out bool isFullyPaid, out string releaseOrderNumber)
        {
            releaseOrderNumber = null;
            isFullyPaid = false;

            // Get TVR fine amount and existing payments
            string getTVRQuery = @"SELECT t.FineAmount, ISNULL(SUM(s.PaymentAmount), 0) AS TotalPaid
                                 FROM TrafficViolationReceipts t
                                 LEFT JOIN Settlements s ON t.TVRID = s.TVRID
                                 WHERE t.TVRID = @TVRID
                                 GROUP BY t.FineAmount";
            
            var getTVRParams = new Dictionary<string, object> { { "@TVRID", tvrID } };
            DataTable tvrData = _db.ExecuteQuery(getTVRQuery, getTVRParams);

            if (tvrData.Rows.Count == 0)
            {
                throw new Exception($"TVR with ID {tvrID} not found.");
            }

            decimal fineAmount = Convert.ToDecimal(tvrData.Rows[0]["FineAmount"]);
            decimal totalPaid = Convert.ToDecimal(tvrData.Rows[0]["TotalPaid"]);
            decimal newTotalPaid = totalPaid + paymentAmount;
            decimal balanceDue = fineAmount - newTotalPaid;

            // Determine payment status
            string status;
            if (newTotalPaid >= fineAmount)
            {
                status = "Full Payment";
                isFullyPaid = true;
                releaseOrderNumber = GenerateReleaseOrderNumber();
            }
            else if (newTotalPaid > 0)
            {
                status = "Partial Payment";
            }
            else
            {
                status = "Pending";
            }

            // Generate settlement and receipt numbers
            string settlementNumber = GenerateSettlementNumber();
            string receiptNumber = GenerateReceiptNumber();

            // Insert settlement record
            string insertQuery = @"INSERT INTO Settlements 
                (SettlementNumber, TVRID, PaymentDate, FineAmount, PaymentAmount, BalanceDue,
                 PaymentMethod, ReceiptNumber, ProcessedByUserID, ProcessingOffice,
                 ReleaseOrderIssued, ReleaseOrderNumber, Status, CreatedDate)
                OUTPUT INSERTED.SettlementID
                VALUES (@SettlementNumber, @TVRID, GETDATE(), @FineAmount, @PaymentAmount, @BalanceDue,
                 @PaymentMethod, @ReceiptNumber, @ProcessedByUserID, @ProcessingOffice,
                 @ReleaseOrderIssued, @ReleaseOrderNumber, @Status, GETDATE())";

            var parameters = new Dictionary<string, object>
            {
                { "@SettlementNumber", settlementNumber },
                { "@TVRID", tvrID },
                { "@FineAmount", fineAmount },
                { "@PaymentAmount", paymentAmount },
                { "@BalanceDue", Math.Max(0, balanceDue) },
                { "@PaymentMethod", paymentMethod },
                { "@ReceiptNumber", receiptNumber },
                { "@ProcessedByUserID", SessionManager.GetCurrentUserID() },
                { "@ProcessingOffice", processingOffice },
                { "@ReleaseOrderIssued", isFullyPaid },
                { "@ReleaseOrderNumber", releaseOrderNumber ?? (object)DBNull.Value },
                { "@Status", status }
            };

            object result = _db.ExecuteScalar(insertQuery, parameters);
            int settlementID = Convert.ToInt32(result);

            // Update TVR status
            string newTVRStatus = isFullyPaid ? "Paid" : "Pending Payment";
            _db.ExecuteNonQuery(
                "UPDATE TrafficViolationReceipts SET Status = @Status, UpdatedDate = GETDATE() WHERE TVRID = @TVRID",
                new Dictionary<string, object> { { "@Status", newTVRStatus }, { "@TVRID", tvrID } }
            );

            // Log audit
            _db.LogAudit("Settlements", settlementID, "INSERT",
                        SessionManager.GetCurrentUserID(), SessionManager.GetCurrentUserEntityType(),
                        null, $"Payment of ₱{paymentAmount:N2} processed for TVR ID {tvrID}. Status: {status}");

            return settlementID;
        }

        /// <summary>
        /// Generate settlement number
        /// </summary>
        private string GenerateSettlementNumber()
        {
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            return $"SET-{timestamp}";
        }

        /// <summary>
        /// Generate receipt number
        /// </summary>
        private string GenerateReceiptNumber()
        {
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            string random = new Random().Next(1000, 9999).ToString();
            return $"REC-{timestamp}-{random}";
        }

        /// <summary>
        /// Generate release order number
        /// </summary>
        private string GenerateReleaseOrderNumber()
        {
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            return $"REL-{timestamp}";
        }

        /// <summary>
        /// Get settlement history for a TVR
        /// </summary>
        public DataTable GetSettlementHistory(int tvrID)
        {
            string query = @"SELECT s.SettlementID, s.SettlementNumber, s.PaymentDate, s.PaymentAmount,
                           s.BalanceDue, s.PaymentMethod, s.ReceiptNumber, s.Status,
                           u.FullName AS ProcessedBy
                           FROM Settlements s
                           INNER JOIN Users u ON s.ProcessedByUserID = u.UserID
                           WHERE s.TVRID = @TVRID
                           ORDER BY s.PaymentDate DESC";
            
            var parameters = new Dictionary<string, object> { { "@TVRID", tvrID } };
            return _db.ExecuteQuery(query, parameters);
        }

        /// <summary>
        /// Get settlements with release orders (for retrieval)
        /// </summary>
        public DataTable GetSettlementsWithReleaseOrders()
        {
            string query = @"SELECT s.SettlementID, s.ReleaseOrderNumber, t.TVRNumber, v.PlateNumber,
                           vt.ViolationName, s.PaymentDate, s.PaymentAmount, s.ReceiptNumber,
                           i.ImpoundmentID, i.ImpoundNumber
                           FROM Settlements s
                           INNER JOIN TrafficViolationReceipts t ON s.TVRID = t.TVRID
                           INNER JOIN Vehicles v ON t.VehicleID = v.VehicleID
                           INNER JOIN ViolationTypes vt ON t.ViolationTypeID = vt.ViolationTypeID
                           LEFT JOIN Impoundments i ON t.TVRID = i.TVRID AND i.Status = 'Active'
                           WHERE s.ReleaseOrderIssued = 1 
                           AND NOT EXISTS (
                               SELECT 1 FROM Retrievals r WHERE r.SettlementID = s.SettlementID
                           )
                           ORDER BY s.PaymentDate DESC";
            
            return _db.ExecuteQuery(query);
        }

        /// <summary>
        /// Generate payment receipt text
        /// </summary>
        public string GenerateReceiptText(int settlementID)
        {
            string query = @"SELECT s.*, t.TVRNumber, v.PlateNumber, vt.ViolationName, u.FullName AS ProcessedBy
                           FROM Settlements s
                           INNER JOIN TrafficViolationReceipts t ON s.TVRID = t.TVRID
                           INNER JOIN Vehicles v ON t.VehicleID = v.VehicleID
                           INNER JOIN ViolationTypes vt ON t.ViolationTypeID = vt.ViolationTypeID
                           INNER JOIN Users u ON s.ProcessedByUserID = u.UserID
                           WHERE s.SettlementID = @SettlementID";
            
            var parameters = new Dictionary<string, object> { { "@SettlementID", settlementID } };
            DataTable dt = _db.ExecuteQuery(query, parameters);

            if (dt.Rows.Count == 0) return "Settlement not found.";

            DataRow row = dt.Rows[0];

            string receipt = $@"
=====================================
  OFFICIAL PAYMENT RECEIPT
  Land Transportation Office (LTO)
=====================================

Receipt No: {row["ReceiptNumber"]}
Date: {Convert.ToDateTime(row["PaymentDate"]):yyyy-MM-dd HH:mm}

TVR Number: {row["TVRNumber"]}
Vehicle Plate: {row["PlateNumber"]}
Violation: {row["ViolationName"]}

Fine Amount: ₱{Convert.ToDecimal(row["FineAmount"]):N2}
Payment: ₱{Convert.ToDecimal(row["PaymentAmount"]):N2}
Balance Due: ₱{Convert.ToDecimal(row["BalanceDue"]):N2}

Payment Method: {row["PaymentMethod"]}
Status: {row["Status"]}

Processing Office: {row["ProcessingOffice"]}
Processed By: {row["ProcessedBy"]}
";

            if (Convert.ToBoolean(row["ReleaseOrderIssued"]))
            {
                receipt += $@"
-------------------------------------
  RELEASE ORDER ISSUED
-------------------------------------
Release Order No: {row["ReleaseOrderNumber"]}

Present this receipt at the impound yard
along with required documents to retrieve
your vehicle.

Required Documents:
- This Release Order
- Valid Government ID
- Vehicle OR/CR
- SPA (if not vehicle owner)
";
            }

            receipt += @"
=====================================
   This is a computer-generated
   receipt. Keep for your records.
=====================================
";

            return receipt;
        }
    }
}
