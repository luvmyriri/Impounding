using System;
using System.ComponentModel.DataAnnotations;

namespace Impounding.Models
{
    #region User and Authentication

    public class User
    {
        public int UserID { get; set; }
        
        [Required(ErrorMessage = "Username is required")]
        [StringLength(50)]
        public string Username { get; set; }
        
        [Required]
        public string PasswordHash { get; set; }
        
        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100)]
        public string FullName { get; set; }
        
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }
        
        [Phone(ErrorMessage = "Invalid contact number")]
        public string ContactNumber { get; set; }
        
        [Required]
        public string EntityType { get; set; } // LTO, PNP, LGU, MMDA, LTFRB, TOWING, ADMIN
        
        public string LocationAssignment { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? LastLoginDate { get; set; }
    }

    #endregion

    #region Vehicle and Owner

    public class Vehicle
    {
        public int VehicleID { get; set; }
        
        [Required(ErrorMessage = "Plate number is required")]
        [StringLength(20)]
        public string PlateNumber { get; set; }
        
        [StringLength(50)]
        public string ChassisNumber { get; set; }
        
        [StringLength(50)]
        public string EngineNumber { get; set; }
        
        public string Make { get; set; }
        public string Model { get; set; }
        public string Color { get; set; }
        public int? YearManufactured { get; set; }
        public string VehicleType { get; set; } // Light, Medium, Heavy, Motorcycle, PUV, etc.
        public string RegistrationStatus { get; set; } // Registered, Unregistered, Expired, Suspended
        public DateTime? RegistrationExpiry { get; set; }
        public bool IsCompanyOwned { get; set; }
        public string CompanyName { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }

    public class Owner
    {
        public int OwnerID { get; set; }
        public int VehicleID { get; set; }
        
        [Required(ErrorMessage = "Owner name is required")]
        [StringLength(100)]
        public string FullName { get; set; }
        
        [Required(ErrorMessage = "Address is required")]
        [StringLength(200)]
        public string Address { get; set; }
        
        [Required(ErrorMessage = "Contact number is required")]
        [Phone]
        public string ContactNumber { get; set; }
        
        [EmailAddress]
        public string Email { get; set; }
        
        public string GovernmentIDType { get; set; }
        public string GovernmentIDNumber { get; set; }
        public bool IsPrimaryOwner { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    #endregion

    #region Violations

    public class ViolationCategory
    {
        public int ViolationCategoryID { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class ViolationType
    {
        public int ViolationTypeID { get; set; }
        public int ViolationCategoryID { get; set; }
        
        [Required]
        public string ViolationCode { get; set; }
        
        [Required]
        public string ViolationName { get; set; }
        
        public string Description { get; set; }
        
        [Range(0, double.MaxValue, ErrorMessage = "Fine must be positive")]
        public decimal Fine1stOffense { get; set; }
        
        public decimal? Fine2ndOffense { get; set; }
        public decimal? Fine3rdOffense { get; set; }
        public decimal? Fine4thOffense { get; set; }
        
        public string ImpoundTrigger { get; set; } // Immediate, 2nd Offense, 3rd Offense, Never
        public string ImpoundDuration { get; set; }
        public string AdditionalPenalty { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        
        // Helper method to get fine by offense number
        public decimal GetFineByOffenseNumber(int offenseNumber)
        {
            switch (offenseNumber)
            {
                case 1: return Fine1stOffense;
                case 2: return Fine2ndOffense ?? Fine1stOffense;
                case 3: return Fine3rdOffense ?? Fine2ndOffense ?? Fine1stOffense;
                case 4:
                default: return Fine4thOffense ?? Fine3rdOffense ?? Fine2ndOffense ?? Fine1stOffense;
            }
        }
        
        // Check if impound required based on offense number
        public bool IsImpoundRequired(int offenseNumber)
        {
            if (ImpoundTrigger == "Immediate") return true;
            if (ImpoundTrigger == "2nd Offense" && offenseNumber >= 2) return true;
            if (ImpoundTrigger == "3rd Offense" && offenseNumber >= 3) return true;
            return false;
        }
    }

    #endregion

    #region Traffic Violation Receipts

    public class TrafficViolationReceipt
    {
        public int TVRID { get; set; }
        
        [Required]
        public string TVRNumber { get; set; }
        
        public int VehicleID { get; set; }
        public int ViolationTypeID { get; set; }
        public int EnforcerUserID { get; set; }
        
        [Required]
        public string EnforcerEntity { get; set; }
        
        public string DriverName { get; set; }
        public string DriverLicenseNumber { get; set; }
        public DateTime ViolationDate { get; set; }
        
        [Required]
        public string ViolationLocation { get; set; }
        
        [Range(1, 10)]
        public int OffenseNumber { get; set; }
        
        [Range(0, double.MaxValue)]
        public decimal FineAmount { get; set; }
        
        public string ImpoundNotice { get; set; }
        public bool IsImpoundable { get; set; }
        public bool VehicleImmobilized { get; set; }
        public string Status { get; set; } // Issued, Pending Payment, Paid, Contested, Cancelled
        public string Notes { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        
        // Navigation properties
        public Vehicle Vehicle { get; set; }
        public ViolationType ViolationType { get; set; }
    }

    #endregion

    #region Impound Yards and Impoundments

    public class ImpoundYard
    {
        public int ImpoundYardID { get; set; }
        
        [Required]
        public string YardName { get; set; }
        
        [Required]
        public string YardCode { get; set; }
        
        [Required]
        public string Address { get; set; }
        
        public string City { get; set; }
        public string Barangay { get; set; }
        public string ContactNumber { get; set; }
        public string ManagingEntity { get; set; } // LTO, MMDA, LGU, PRIVATE
        public int Capacity { get; set; }
        public int CurrentOccupancy { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        
        public bool HasCapacity()
        {
            return CurrentOccupancy < Capacity;
        }
        
        public int AvailableCapacity()
        {
            return Math.Max(0, Capacity - CurrentOccupancy);
        }
    }

    public class Impoundment
    {
        public int ImpoundmentID { get; set; }
        
        [Required]
        public string ImpoundNumber { get; set; }
        
        public int TVRID { get; set; }
        public int VehicleID { get; set; }
        public int ImpoundYardID { get; set; }
        public int? TowingCompanyUserID { get; set; }
        public DateTime TowDate { get; set; }
        public string TowLocation { get; set; }
        
        [Range(0, double.MaxValue)]
        public decimal TowingFee { get; set; }
        
        [Range(0, double.MaxValue)]
        public decimal StorageFeePerDay { get; set; }
        
        public string VehicleConditionOnTow { get; set; }
        public string PhotosPath { get; set; }
        public string ImpoundReason { get; set; }
        public DateTime? ExpectedReleaseDate { get; set; }
        public DateTime? ActualReleaseDate { get; set; }
        public string Status { get; set; } // Active, Released, Abandoned, Auctioned, Disposed
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        
        // Navigation properties
        public TrafficViolationReceipt TVR { get; set; }
        public Vehicle Vehicle { get; set; }
        public ImpoundYard ImpoundYard { get; set; }
        
        // Calculate total storage fees
        public decimal CalculateTotalStorageFee()
        {
            int daysImpounded = (DateTime.Now - TowDate).Days;
            return daysImpounded * StorageFeePerDay;
        }
        
        public decimal CalculateTotalFees()
        {
            return TowingFee + CalculateTotalStorageFee();
        }
        
        public int GetDaysImpounded()
        {
            return (DateTime.Now - TowDate).Days;
        }
    }

    #endregion

    #region Notifications

    public class Notification
    {
        public int NotificationID { get; set; }
        
        [Required]
        public string NotificationNumber { get; set; }
        
        public int ImpoundmentID { get; set; }
        public int OwnerID { get; set; }
        public string NotificationType { get; set; } // SMS, Email, Registered Mail, Personal
        public DateTime NotificationDate { get; set; }
        public string MessageContent { get; set; }
        public string DeliveryStatus { get; set; } // Sent, Delivered, Failed, Pending
        public bool ResponseReceived { get; set; }
        public DateTime? ResponseDate { get; set; }
        public DateTime CreatedDate { get; set; }
        
        // Navigation properties
        public Impoundment Impoundment { get; set; }
        public Owner Owner { get; set; }
    }

    #endregion

    #region Settlements

    public class Settlement
    {
        public int SettlementID { get; set; }
        
        [Required]
        public string SettlementNumber { get; set; }
        
        public int TVRID { get; set; }
        public DateTime PaymentDate { get; set; }
        
        [Range(0, double.MaxValue)]
        public decimal FineAmount { get; set; }
        
        [Range(0, double.MaxValue)]
        public decimal PaymentAmount { get; set; }
        
        public decimal BalanceDue { get; set; }
        public string PaymentMethod { get; set; } // Cash, Check, Credit Card, etc.
        
        [Required]
        public string ReceiptNumber { get; set; }
        
        public int ProcessedByUserID { get; set; }
        public string ProcessingOffice { get; set; }
        public bool ReleaseOrderIssued { get; set; }
        public string ReleaseOrderNumber { get; set; }
        public string Status { get; set; } // Full Payment, Partial Payment, Overpaid, Refunded
        public string Notes { get; set; }
        public DateTime CreatedDate { get; set; }
        
        // Navigation properties
        public TrafficViolationReceipt TVR { get; set; }
        public User ProcessedBy { get; set; }
        
        // Check if fully paid
        public bool IsFullyPaid()
        {
            return PaymentAmount >= FineAmount;
        }
    }

    #endregion

    #region Vehicle Inspections

    public class VehicleInspection
    {
        public int InspectionID { get; set; }
        public int ImpoundmentID { get; set; }
        public DateTime InspectionDate { get; set; }
        public int InspectorUserID { get; set; }
        public bool HasDefects { get; set; }
        public string DefectsFound { get; set; }
        public string RepairsRequired { get; set; }
        public bool RepairsCompleted { get; set; }
        public DateTime? RepairCompletionDate { get; set; }
        public string InspectionStatus { get; set; } // Passed, Failed, Conditional Pass, Pending Repairs
        public string Notes { get; set; }
        public DateTime CreatedDate { get; set; }
        
        // Navigation properties
        public Impoundment Impoundment { get; set; }
        public User Inspector { get; set; }
    }

    #endregion

    #region Retrieval Documents

    public class RetrievalDocument
    {
        public int DocumentID { get; set; }
        public int ImpoundmentID { get; set; }
        public string DocumentType { get; set; } // Release Order, Government ID, OR/CR, SPA, etc.
        public string DocumentPath { get; set; }
        public DateTime UploadedDate { get; set; }
        public int UploadedByUserID { get; set; }
        public bool IsVerified { get; set; }
        public int? VerifiedByUserID { get; set; }
        public DateTime? VerificationDate { get; set; }
        public string Notes { get; set; }
        
        // Navigation properties
        public Impoundment Impoundment { get; set; }
    }

    #endregion

    #region Retrievals

    public class Retrieval
    {
        public int RetrievalID { get; set; }
        
        [Required]
        public string RetrievalNumber { get; set; }
        
        public int ImpoundmentID { get; set; }
        public int SettlementID { get; set; }
        public DateTime RetrievalDate { get; set; }
        
        [Required]
        public string RetrieverName { get; set; }
        
        public string RelationshipToOwner { get; set; }
        public string GovernmentIDType { get; set; }
        public string GovernmentIDNumber { get; set; }
        
        [Range(0, double.MaxValue)]
        public decimal TotalTowingFee { get; set; }
        
        [Range(0, double.MaxValue)]
        public decimal TotalStorageFee { get; set; }
        
        [Range(0, double.MaxValue)]
        public decimal TotalFeesCollected { get; set; }
        
        public int DaysImpounded { get; set; }
        public int? InspectionID { get; set; }
        public bool InventorySigned { get; set; }
        public DateTime? InventorySignDate { get; set; }
        public int ProcessedByUserID { get; set; }
        public string VehicleConditionOnRelease { get; set; }
        public string Status { get; set; } // Released, Pending Documents, Pending Payment, Pending Repairs
        public string Notes { get; set; }
        public DateTime CreatedDate { get; set; }
        
        // Navigation properties
        public Impoundment Impoundment { get; set; }
        public Settlement Settlement { get; set; }
        public VehicleInspection Inspection { get; set; }
    }

    #endregion

    #region Post-Retrieval Compliance

    public class PostRetrievalCompliance
    {
        public int ComplianceID { get; set; }
        public int RetrievalID { get; set; }
        public string ComplianceType { get; set; } // Vehicle Registration, License Renewal, etc.
        public DateTime ComplianceDeadline { get; set; }
        public string ComplianceStatus { get; set; } // Pending, Completed, Overdue, Non-Compliant
        public DateTime? CompletionDate { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        
        // Navigation properties
        public Retrieval Retrieval { get; set; }
        
        // Check if overdue
        public bool IsOverdue()
        {
            return DateTime.Now > ComplianceDeadline && ComplianceStatus != "Completed";
        }
    }

    #endregion

    #region View Models for Display

    public class ActiveImpoundmentView
    {
        public int ImpoundmentID { get; set; }
        public string ImpoundNumber { get; set; }
        public string PlateNumber { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public string OwnerName { get; set; }
        public string ContactNumber { get; set; }
        public string TVRNumber { get; set; }
        public string ViolationName { get; set; }
        public DateTime TowDate { get; set; }
        public int DaysImpounded { get; set; }
        public decimal TowingFee { get; set; }
        public decimal StorageFeePerDay { get; set; }
        public decimal TotalFees { get; set; }
        public string YardName { get; set; }
        public string Status { get; set; }
    }

    public class PendingPaymentView
    {
        public int TVRID { get; set; }
        public string TVRNumber { get; set; }
        public string PlateNumber { get; set; }
        public string ViolationName { get; set; }
        public DateTime ViolationDate { get; set; }
        public decimal FineAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal BalanceDue { get; set; }
        public string Status { get; set; }
        public string OwnerName { get; set; }
        public string ContactNumber { get; set; }
    }

    #endregion
}
