using GMCHPatientImagesDtos.Attributes;
using GMCHPatientImagesDtos.DTOs;
using System;

namespace ConfigurationDtos.DTOs
{
    public class PatientImagesDTO : BaseDTO
    {
        public long ID { get; set; }
        public long PatientImagesId { get; set; }
        public string PatientImagesIds { get; set; }
        public string HIS_ID { get; set; }
        public string AdmissionNo { get; set; }
        public DateTime? AdmissionDate { get; set; }
        public int PatientTypeId { get; set; }
        public string PatientName { get; set; }
        public DateTime? DOB { get; set; }
        public string Gender { get; set; }        
        public string MobileNo { get; set; }
        public int PayerId { get; set; }
        public string PayerName { get; set; }
        public int WardId { get; set; }
        public string WardName { get; set; }
        public string BedNumber { get; set; }
        public int DoctorId { get; set; }
        public string DoctorName { get; set; }
        [IgnoreParam]
        public string DoctorMobileNo { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int CaseTypeId { get; set; }
        public string CaseTypeName { get; set; }
        public string FontColorCode { get; set; }
        public string BackgroundColorCode { get; set; }
        public string HISStatus { get; set; }
        public int StatusId { get; set; }
        public string CurrentStatus { get; set; }
        [IgnoreParam]
        public bool ConsentStatus { get; set; }
        [IgnoreParam]
        public bool IsConsentShow { get; set; }
        [IgnoreParam]
        public string ConsentDoctor { get; set; }
        [IgnoreParam]
        public DateTime? CrDate { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string UserName { get; set; }        
        public bool? IsLock { get; set; }
        [IgnoreParam]
        public bool IsOutside { get; set; }
        [IgnoreParam]
        public int TotalPhotosUploaded { get; set; }
        [IgnoreParam]
        public bool IsPhotoPending { get; set; }
        [IgnoreParam]
        public int PhotoPendingHours { get; set; }
        [IgnoreParam]
        public string StatusDetails { get; set; }
        public bool IsReAdmitted { get; set; }
        [IgnoreParam]
        public bool IsOTScheduled { get; set; }
        [IgnoreParam]
        public bool IsOTCompleted { get; set; }
        public DateTime? OTScheduledStartTime { get; set; }
        public DateTime? OTScheduledEndTime { get; set; }
        public string OTStatus { get; set; }
        [IgnoreParam]
        public string OTScheduledBy { get; set; }
        [IgnoreParam]
        public DateTime? OTScheduledDate { get; set; }
    }
}
