using System;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class WorkforceService
{
    private async Task EnsureInitialSeedDataAsync(int companyId, CancellationToken cancellationToken)
    {
        var hasEmployees = await _dbContext.EmployeeMasters
            .AnyAsync(e => e.CompanyId == companyId && !e.IsDeleted, cancellationToken);

        if (hasEmployees) return;

        var emp1 = new EmployeeMaster
        {
            CompanyId = companyId,
            EmployeeNumber = "OP-1042",
            FirstName = "Juan Carlos",
            LastName = "Mendoza",
            SecondLastName = "Luna",
            FullName = "Juan Carlos Mendoza Luna",
            Nickname = "El Águila",
            DateOfBirth = new DateTime(1982, 4, 15, 0, 0, 0, DateTimeKind.Utc),
            Rfc = "MELJ820415HN9",
            Curp = "MELJ820415HDFNLN02",
            Gender = "M",
            BloodType = "O+",
            MaritalStatus = "MARRIED",
            DepartmentId = 10,
            DepartmentName = "Operaciones Foráneas",
            PositionId = 101,
            PositionTitle = "Operador Tracto Quinta Rueda",
            WorkerType = "OPERATOR_LONG_HAUL",
            EmploymentStatus = "ACTIVE",
            IsUnionMember = true,
            UnionName = "Sindicato Nacional de Operadores y Autotransporte",
            DigitalSignatureSha256 = ComputeSha256($"{companyId}|OP-1042|MELJ820415HN9"),
            CreatedAtUtc = DateTime.UtcNow.AddYears(-3),
            CreatedBy = "SEED_DATA"
        };

        var emp2 = new EmployeeMaster
        {
            CompanyId = companyId,
            EmployeeNumber = "OP-2088",
            FirstName = "Roberto",
            LastName = "Hernandez",
            SecondLastName = "Vazquez",
            FullName = "Roberto Hernandez Vazquez",
            Nickname = "El Rayo",
            DateOfBirth = new DateTime(1985, 9, 12, 0, 0, 0, DateTimeKind.Utc),
            Rfc = "HEVR850912KM4",
            Curp = "HEVR850912HDFRRZ08",
            Gender = "M",
            BloodType = "A+",
            MaritalStatus = "MARRIED",
            DepartmentId = 12,
            DepartmentName = "Cruces Fronterizos Nuevo Laredo",
            PositionId = 102,
            PositionTitle = "Operador Transfer B1 / Cruces Seguridad",
            WorkerType = "OPERATOR_LOCAL",
            EmploymentStatus = "ACTIVE",
            IsUnionMember = true,
            UnionName = "Sindicato Nacional de Operadores y Autotransporte",
            DigitalSignatureSha256 = ComputeSha256($"{companyId}|OP-2088|HEVR850912KM4"),
            CreatedAtUtc = DateTime.UtcNow.AddYears(-2),
            CreatedBy = "SEED_DATA"
        };

        var emp3 = new EmployeeMaster
        {
            CompanyId = companyId,
            EmployeeNumber = "MC-4015",
            FirstName = "Guillermo",
            LastName = "Silva",
            SecondLastName = "Treviño",
            FullName = "Guillermo Silva Treviño",
            DateOfBirth = new DateTime(1979, 3, 20, 0, 0, 0, DateTimeKind.Utc),
            Rfc = "SITG790320LP1",
            Curp = "SITG790320HDFLRT05",
            Gender = "M",
            BloodType = "B+",
            MaritalStatus = "MARRIED",
            DepartmentId = 20,
            DepartmentName = "Mantenimiento y Taller Central",
            PositionId = 201,
            PositionTitle = "Técnico Especialista Diésel Cummins X15",
            WorkerType = "MECHANIC",
            EmploymentStatus = "ACTIVE",
            IsUnionMember = false,
            DigitalSignatureSha256 = ComputeSha256($"{companyId}|MC-4015|SITG790320LP1"),
            CreatedAtUtc = DateTime.UtcNow.AddYears(-4),
            CreatedBy = "SEED_DATA"
        };

        var emp4 = new EmployeeMaster
        {
            CompanyId = companyId,
            EmployeeNumber = "AD-5021",
            FirstName = "Mariana",
            LastName = "Flores",
            SecondLastName = "Garza",
            FullName = "Mariana Flores Garza",
            DateOfBirth = new DateTime(1992, 11, 5, 0, 0, 0, DateTimeKind.Utc),
            Rfc = "FOGM921105TY3",
            Curp = "FOGM921105MDFLRZ09",
            Gender = "F",
            BloodType = "O+",
            MaritalStatus = "SINGLE",
            DepartmentId = 30,
            DepartmentName = "Tráfico y Logística",
            PositionId = 301,
            PositionTitle = "Coordinadora de Embarques y Despacho",
            WorkerType = "ADMINISTRATIVE",
            EmploymentStatus = "ACTIVE",
            IsExecutive = false,
            IsUnionMember = false,
            DigitalSignatureSha256 = ComputeSha256($"{companyId}|AD-5021|FOGM921105TY3"),
            CreatedAtUtc = DateTime.UtcNow.AddYears(-1),
            CreatedBy = "SEED_DATA"
        };

        _dbContext.EmployeeMasters.AddRange(emp1, emp2, emp3, emp4);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _dbContext.EmployeeAddresses.Add(new EmployeeAddress
        {
            CompanyId = companyId,
            EmployeeId = emp1.Id,
            Street = "Av. Huinalá",
            ExternalNumber = "450",
            Neighborhood = "Pueblo Nuevo",
            Municipality = "Apodaca",
            State = "Nuevo León",
            PostalCode = "66640",
            MobilePhone = "81-1234-5678",
            EmergencyContactName = "Rosa María Cantú (Esposa)",
            EmergencyContactPhone = "81-8765-4321",
            EmergencyContactRelationship = "Cónyuge"
        });

        _dbContext.EmployeeEmploymentRecords.Add(new EmployeeEmploymentRecord
        {
            CompanyId = companyId,
            EmployeeId = emp1.Id,
            ContractType = "INDEFINITE",
            HireDate = new DateTime(2023, 2, 1, 0, 0, 0, DateTimeKind.Utc),
            DailyWage = 750.00m,
            IntegratedDailyWage = 786.98m,
            MonthlyWage = 22500.00m,
            PaymentFrequency = "WEEKLY",
            WorkShift = "ROTATING"
        });

        _dbContext.EmployeeSocialSecurityRecords.Add(new EmployeeSocialSecurityRecord
        {
            CompanyId = companyId,
            EmployeeId = emp1.Id,
            SocialSecurityNumber = "34088212341",
            BaseContributionSalarySbc = 786.98m,
            EmployerRegistrationNumber = "Y6712345101",
            ImssClinicNumber = "UMF-19",
            ImssRegistrationDate = new DateTime(2023, 2, 1, 0, 0, 0, DateTimeKind.Utc),
            HasInfonavitCredit = true,
            InfonavitCreditNumber = "0412345678",
            InfonavitDiscountType = "PERCENTAGE",
            InfonavitDiscountFactor = 0.20m
        });

        _dbContext.EmployeeDriverLicenses.Add(new EmployeeDriverLicense
        {
            CompanyId = companyId,
            EmployeeId = emp1.Id,
            LicenseNumber = "FED-NL-987654",
            LicenseType = "FEDERAL_B",
            IssueDate = DateTime.UtcNow.AddYears(-1),
            ExpirationDate = DateTime.UtcNow.AddYears(2),
            IssuingAuthority = "SICT",
            EndorsementHazMat = false,
            EndorsementDoubleArticulated = true,
            MedicalCertificateNumber = "MED-2024-88412",
            MedicalCertificateExpirationDate = DateTime.UtcNow.AddMonths(8)
        });

        _dbContext.EmployeeBankAccounts.Add(new EmployeeBankAccount
        {
            CompanyId = companyId,
            EmployeeId = emp1.Id,
            BankId = 12,
            BankName = "BBVA",
            AccountNumber = "0123456789",
            ClabeNumber = "012580001234567890",
            AccountingAccountCode = "2105-001-001",
            IsPrimaryPayrollAccount = true,
            IsActive = true
        });

        _dbContext.EmployeeDriverLicenses.Add(new EmployeeDriverLicense
        {
            CompanyId = companyId,
            EmployeeId = emp2.Id,
            LicenseNumber = "FED-TAM-451234",
            LicenseType = "FEDERAL_E_HAZMAT",
            IssueDate = DateTime.UtcNow.AddYears(-1),
            ExpirationDate = DateTime.UtcNow.AddYears(1),
            IssuingAuthority = "SICT",
            EndorsementHazMat = true,
            EndorsementDoubleArticulated = true,
            MedicalCertificateNumber = "MED-2025-99102",
            MedicalCertificateExpirationDate = DateTime.UtcNow.AddMonths(11)
        });

        var req1 = new StaffRequisition
        {
            CompanyId = companyId,
            RequisitionNumber = $"REQ-{DateTime.UtcNow.Year}-0001",
            DepartmentId = 10,
            DepartmentName = "Operaciones Foráneas",
            PositionTitle = "Operador Foráneo Quinta Rueda",
            VacanciesRequested = 5,
            VacanciesFilled = 1,
            SalaryRangeMin = 25000.00m,
            SalaryRangeMax = 38000.00m,
            Justification = "Expansión de flota de 10 tractocamiones nuevos Kenworth T680 para ruta Laredo - Bajío.",
            RequiredWorkerType = "OPERATOR_LONG_HAUL",
            UrgencyLevel = "HIGH",
            Status = "IN_RECRUITMENT",
            RequestedBy = "GERENCIA_OPERACIONES",
            RequestDate = DateTime.UtcNow.AddDays(-15),
            ApprovedBy = "DIR_GENERAL",
            ApprovalDate = DateTime.UtcNow.AddDays(-14),
            ApprovalTokenHmac = ComputeHmacSha256($"{companyId}|REQ-{DateTime.UtcNow.Year}-0001|DIR_GENERAL", "VORTEX_SECRET")
        };

        _dbContext.StaffRequisitions.Add(req1);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _dbContext.StaffRequisitionCandidates.Add(new StaffRequisitionCandidate
        {
            CompanyId = companyId,
            StaffRequisitionId = req1.Id,
            CandidateName = "Alberto Gonzalez Pineda",
            CandidateRfc = "GOPA860714KM1",
            CandidatePhone = "81-2233-4455",
            CandidateEmail = "alberto.gonzalez@candidatos.com",
            YearsOfExperience = 8,
            Status = "INTERVIEW_SCHEDULED",
            EvaluationScore = 92.5m,
            EvaluationNotes = "Experiencia comprobada en tracto full y carta de recomendación limpia."
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
