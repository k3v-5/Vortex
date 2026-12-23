using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class Employee : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; private set; }
    public string EmployeeNumber { get; private set; } = string.Empty; 
    public string FirstName { get; private set; } = string.Empty;      
    public string? MiddleName { get; private set; }                    
    public string LastName { get; private set; } = string.Empty;       
    public string? SecondLastName { get; private set; }                
    public string FullName { get; private set; } = string.Empty;       
    public string? Nickname { get; private set; }                      
    public string Rfc { get; private set; } = string.Empty;            
    public string Curp { get; private set; } = string.Empty;           
    public DateTime? BirthDate { get; private set; }                   
    public string Gender { get; private set; } = "M";                  
    public string Email { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;          
    public string AddressStreet { get; private set; } = string.Empty;  
    public string AddressCity { get; private set; } = string.Empty;    
    public string AddressState { get; private set; } = string.Empty;   
    public string AddressPostalCode { get; private set; } = string.Empty; 
    public string JobTitle { get; private set; } = "OPERADOR";         
    public string? LicenseNumber => DriverProfile?.LicenseNumber;
    public string Status { get; private set; } = "ACTIVO";             
    public string? PhotoUrl { get; private set; }

    public EmployeeEmployment? Employment { get; private set; }
    public EmployeeSocialSecurity? SocialSecurity { get; private set; }
    public EmployeeDriverProfile? DriverProfile { get; private set; }
    private readonly List<EmployeeIncident> _incidents = new();
    public IReadOnlyCollection<EmployeeIncident> Incidents => _incidents.AsReadOnly();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    private Employee() { }

    public Employee(
        int id,
        int companyId,
        string employeeNumber,
        string firstName,
        string? middleName,
        string lastName,
        string? secondLastName,
        string rfc,
        string curp,
        string jobTitle,
        string email,
        string phone,
        string status = "ACTIVO")
    {
        Id = id;
        CompanyId = companyId;
        EmployeeNumber = employeeNumber;
        FirstName = firstName;
        MiddleName = middleName;
        LastName = lastName;
        SecondLastName = secondLastName;
        FullName = string.IsNullOrWhiteSpace(middleName)
            ? $"{firstName} {lastName} {secondLastName}".Trim()
            : $"{firstName} {middleName} {lastName} {secondLastName}".Trim();
        Rfc = rfc.ToUpperInvariant();
        Curp = curp.ToUpperInvariant();
        JobTitle = jobTitle;
        Email = email;
        Phone = phone;
        Status = status;
    }

    public Employee(int id, string employeeNumber, string fullName, string rfc, string curp, string jobTitle, string? licenseNumber, int companyId)
    {
        Id = id;
        EmployeeNumber = employeeNumber;
        FullName = fullName;
        FirstName = fullName.Split(' ').FirstOrDefault() ?? fullName;
        LastName = fullName.Split(' ').Length > 1 ? fullName.Split(' ')[1] : string.Empty;
        Rfc = rfc.ToUpperInvariant();
        Curp = curp.ToUpperInvariant();
        JobTitle = jobTitle;
        CompanyId = companyId;
        Status = "ACTIVO";

        if (!string.IsNullOrWhiteSpace(licenseNumber) || jobTitle.ToUpperInvariant().Contains("OPERADOR"))
        {
            DriverProfile = new EmployeeDriverProfile(
                employeeId: id,
                isDriver: true,
                licenseNumber: licenseNumber,
                licenseType: "FEDERAL_B",
                licenseExpiryDate: DateTime.UtcNow.AddMonths(12),
                medicalCertificateExpiry: DateTime.UtcNow.AddMonths(12),
                assignedUnitId: null,
                driverCategory: "GENERAL",
                doubleArticulatedCertified: false,
                dangerousGoodsCertified: false,
                yearsOfExperience: 5);
        }
    }

    public void UpdatePersonalInfo(string firstName, string? middleName, string lastName, string? secondLastName, string email, string phone, string addressStreet, string addressCity, string addressState, string addressPostalCode)
    {
        FirstName = firstName;
        MiddleName = middleName;
        LastName = lastName;
        SecondLastName = secondLastName;
        FullName = string.IsNullOrWhiteSpace(middleName)
            ? $"{firstName} {lastName} {secondLastName}".Trim()
            : $"{firstName} {middleName} {lastName} {secondLastName}".Trim();
        Email = email;
        Phone = phone;
        AddressStreet = addressStreet;
        AddressCity = addressCity;
        AddressState = addressState;
        AddressPostalCode = addressPostalCode;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void SetStatus(string newStatus, string user)
    {
        Status = newStatus;
        UpdatedBy = user;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void SetEmployment(EmployeeEmployment employment)
    {
        Employment = employment;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void SetSocialSecurity(EmployeeSocialSecurity socialSecurity)
    {
        SocialSecurity = socialSecurity;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void SetDriverProfile(EmployeeDriverProfile driverProfile)
    {
        DriverProfile = driverProfile;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void AddIncident(EmployeeIncident incident)
    {
        _incidents.Add(incident);
        UpdatedAtUtc = DateTime.UtcNow;
    }
}

public class EmployeeEmployment
{
    public int EmployeeId { get; private set; }
    public DateTime HireDate { get; private set; } = DateTime.UtcNow;
    public DateTime? TerminationDate { get; private set; }
    public string Department { get; private set; } = "OPERACIONES";
    public string Position { get; private set; } = "OPERADOR_CARGA_PESADA";
    public string ContractType { get; private set; } = "INDETERMINADO";
    public string ShiftType { get; private set; } = "DIURNA";
    public string PaymentFrequency { get; private set; } = "SEMANAL";
    public decimal DailySalary { get; private set; }
    public decimal MonthlySalary { get; private set; }
    public decimal WeeklySalary { get; private set; }
    public decimal PayPerKilometerRate { get; private set; } = 2.50m;
    public string BankName { get; private set; } = "BBVA";
    public string BankAccount { get; private set; } = string.Empty;
    public string Clabe { get; private set; } = string.Empty;

    private EmployeeEmployment() { }

    public EmployeeEmployment(
        int employeeId,
        DateTime hireDate,
        string department,
        string position,
        string contractType,
        string shiftType,
        string paymentFrequency,
        decimal dailySalary,
        decimal monthlySalary,
        decimal weeklySalary,
        decimal payPerKilometerRate,
        string bankName,
        string bankAccount,
        string clabe)
    {
        EmployeeId = employeeId;
        HireDate = hireDate;
        Department = department;
        Position = position;
        ContractType = contractType;
        ShiftType = shiftType;
        PaymentFrequency = paymentFrequency;
        DailySalary = dailySalary;
        MonthlySalary = monthlySalary;
        WeeklySalary = weeklySalary;
        PayPerKilometerRate = payPerKilometerRate;
        BankName = bankName;
        BankAccount = bankAccount;
        Clabe = clabe;
    }

    public void Terminate(DateTime terminationDate)
    {
        TerminationDate = terminationDate;
    }

    public void UpdateSalaryRates(decimal dailySalary)
    {
        if (dailySalary < 0m) return;
        DailySalary = dailySalary;
        WeeklySalary = Math.Round(dailySalary * 7m, 4);
        MonthlySalary = Math.Round(dailySalary * 30m, 4);
    }
}

public class EmployeeSocialSecurity
{
    public int EmployeeId { get; private set; }
    public string Nss { get; private set; } = string.Empty;               
    public decimal ImssSalary { get; private set; }                      
    public decimal Sdi { get; private set; }                             
    public string? InfonavitCreditNumber { get; private set; }           
    public decimal InfonavitRetentionValue { get; private set; }
    public string TaxRegime { get; private set; } = "605";               
    public string FiscalPostalCode { get; private set; } = string.Empty; 

    private EmployeeSocialSecurity() { }

    public EmployeeSocialSecurity(
        int employeeId,
        string nss,
        decimal imssSalary,
        decimal sdi,
        string? infonavitCreditNumber,
        decimal infonavitRetentionValue,
        string taxRegime,
        string fiscalPostalCode)
    {
        EmployeeId = employeeId;
        Nss = nss;
        ImssSalary = imssSalary;
        Sdi = sdi;
        InfonavitCreditNumber = infonavitCreditNumber;
        InfonavitRetentionValue = infonavitRetentionValue;
        TaxRegime = taxRegime;
        FiscalPostalCode = fiscalPostalCode;
    }

    public void UpdateIntegratedSalaries(decimal imssSalary, decimal sdi)
    {
        if (imssSalary >= 0m) ImssSalary = imssSalary;
        if (sdi >= 0m) Sdi = sdi;
    }
}

public class EmployeeDriverProfile
{
    public int EmployeeId { get; private set; }
    public bool IsDriver { get; private set; } = true;
    public string? LicenseNumber { get; private set; }                   
    public string? LicenseType { get; private set; }                     
    public DateTime? LicenseExpiryDate { get; private set; }             
    public DateTime? MedicalCertificateExpiry { get; private set; }      
    public int? AssignedUnitId { get; private set; }                     
    public string? AssignedUnitPlate { get; private set; }
    public string DriverCategory { get; private set; } = "FULL";         
    public bool DoubleArticulatedCertified { get; private set; }        
    public bool DangerousGoodsCertified { get; private set; }           
    public int YearsOfExperience { get; private set; } = 3;

    private EmployeeDriverProfile() { }

    public EmployeeDriverProfile(
        int employeeId,
        bool isDriver,
        string? licenseNumber,
        string? licenseType,
        DateTime? licenseExpiryDate,
        DateTime? medicalCertificateExpiry,
        int? assignedUnitId,
        string driverCategory,
        bool doubleArticulatedCertified,
        bool dangerousGoodsCertified,
        int yearsOfExperience)
    {
        EmployeeId = employeeId;
        IsDriver = isDriver;
        LicenseNumber = licenseNumber;
        LicenseType = licenseType;
        LicenseExpiryDate = licenseExpiryDate;
        MedicalCertificateExpiry = medicalCertificateExpiry;
        AssignedUnitId = assignedUnitId;
        DriverCategory = driverCategory;
        DoubleArticulatedCertified = doubleArticulatedCertified;
        DangerousGoodsCertified = dangerousGoodsCertified;
        YearsOfExperience = yearsOfExperience;
    }

    public int GetDaysUntilLicenseExpiry(DateTime now)
    {
        if (!LicenseExpiryDate.HasValue) return -999;
        return (int)(LicenseExpiryDate.Value.Date - now.Date).TotalDays;
    }

    public bool IsLicenseValid(DateTime now)
    {
        return LicenseExpiryDate.HasValue && LicenseExpiryDate.Value.Date >= now.Date;
    }

    public bool IsMedicalCertificateValid(DateTime now)
    {
        return MedicalCertificateExpiry.HasValue && MedicalCertificateExpiry.Value.Date >= now.Date;
    }

    public void RenewLicense(string newLicenseNumber, string licenseType, DateTime newExpiry, DateTime newMedicalExpiry)
    {
        LicenseNumber = newLicenseNumber;
        LicenseType = licenseType;
        LicenseExpiryDate = newExpiry;
        MedicalCertificateExpiry = newMedicalExpiry;
    }

    public void AssignUnit(int unitId, string plate)
    {
        AssignedUnitId = unitId;
        AssignedUnitPlate = plate;
    }
}

public class EmployeeIncident : Entity<int>, IAuditableEntity
{
    public int EmployeeId { get; private set; }
    public string IncidentType { get; private set; } = "FALTA_INJUSTIFICADA"; 
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public int DaysCount { get; private set; } = 1;
    public string Comments { get; private set; } = string.Empty;
    public decimal DeductionOrBonusAmount { get; private set; }
    public bool IsApproved { get; private set; }
    public string? ApprovedBy { get; private set; }
    public DateTime? ApprovedAtUtc { get; private set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    private EmployeeIncident() { }

    public EmployeeIncident(
        int id,
        int employeeId,
        string incidentType,
        DateTime startDate,
        DateTime endDate,
        int daysCount,
        string comments,
        decimal deductionOrBonusAmount,
        bool isApproved,
        string? approvedBy)
    {
        Id = id;
        EmployeeId = employeeId;
        IncidentType = incidentType;
        StartDate = startDate;
        EndDate = endDate;
        DaysCount = daysCount;
        Comments = comments;
        DeductionOrBonusAmount = deductionOrBonusAmount;
        IsApproved = isApproved;
        ApprovedBy = approvedBy;
        if (isApproved) ApprovedAtUtc = DateTime.UtcNow;
    }

    public void Approve(string approvedBy)
    {
        IsApproved = true;
        ApprovedBy = approvedBy;
        ApprovedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
