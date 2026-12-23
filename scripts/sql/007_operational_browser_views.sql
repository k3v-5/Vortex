-- ============================================================================
-- Migration 007: Vistas Operacionales Multi-Tabla para Browsers (AUD-013)
-- Consolida tablas principales + satélites normalizadas + empresa en PostgreSQL 17
-- ============================================================================

CREATE OR REPLACE VIEW "Fleet"."vw_AssignmentOrders_Browser" AS
SELECT
    o."Id",
    o."CompanyId",
    c."BusinessName" AS "CompanyName",
    c."CompanyCode",
    o."Serie",
    o."Folio",
    o."Status",
    o."TripType",
    o."Origin",
    o."Destination",
    r."UnitId",
    u."EconomicNumber" AS "UnitEconomicNumber",
    u."Plate" AS "UnitPlate",
    u."Brand" AS "UnitBrand",
    r."PrimaryDriverId",
    emp."EmployeeNumber" AS "DriverEmployeeNumber",
    emp."FullName" AS "DriverFullName",
    r."Trailer1Number",
    r."Trailer2Number",
    s."ScheduledDeparture",
    s."ScheduledArrival",
    s."ActualDeparture",
    s."ActualArrival",
    t."CartaPorteFolio",
    t."CartaPorteStatus",
    t."EvidencesStatus",
    o."CreatedAtUtc",
    o."CreatedBy",
    o."UpdatedAtUtc",
    o."IsDeleted"
FROM "Fleet"."AssignmentOrders" o
LEFT JOIN "Master"."Companies" c ON c."Id" = o."CompanyId"
LEFT JOIN "Fleet"."AssignmentOrderResources" r ON r."AssignmentOrderId" = o."Id"
LEFT JOIN "Fleet"."Units" u ON u."Id" = r."UnitId"
LEFT JOIN "Payroll"."Employees" emp ON emp."Id" = r."PrimaryDriverId"
LEFT JOIN "Fleet"."AssignmentOrderSchedules" s ON s."AssignmentOrderId" = o."Id"
LEFT JOIN "Fleet"."AssignmentOrderTrackings" t ON t."AssignmentOrderId" = o."Id"
WHERE o."IsDeleted" = false;

CREATE OR REPLACE VIEW "Fleet"."vw_Units_Browser" AS
SELECT
    u."Id",
    u."CompanyId",
    c."BusinessName" AS "CompanyName",
    c."CompanyCode",
    u."EconomicNumber",
    u."Vin",
    u."Plate",
    u."Brand",
    u."ModelYear",
    u."UnitType",
    u."Status",
    mc."CirculationCardNumber",
    mc."TenenciaYear",
    mc."TransponderNumber",
    mc."ReserveDieselLiters",
    ins."PolicyNumber" AS "InsurancePolicyNumber",
    ins."InsuranceCompanyName",
    ins."EffectiveEndDateUtc" AS "InsuranceExpirationDateUtc",
    ins."PolicyStatus" AS "InsuranceStatus",
    ver."CertificateOrFolioNumber" AS "VerificationFolio",
    ver."VerificationDateUtc",
    ver."VerificationStatus",
    u."CreatedAtUtc",
    u."CreatedBy",
    u."UpdatedAtUtc",
    u."IsDeleted"
FROM "Fleet"."Units" u
LEFT JOIN "Master"."Companies" c ON c."Id" = u."CompanyId"
LEFT JOIN "Fleet"."UnitMasterCirculationProfiles" mc
    ON mc."UnitId" = u."Id" AND mc."CompanyId" = u."CompanyId" AND mc."IsDeleted" = false
LEFT JOIN LATERAL (
    SELECT vp."PolicyNumber", vp."InsuranceCompanyName", vp."EffectiveEndDateUtc", vp."PolicyStatus"
    FROM "Fleet"."VehicleInsurancePolicies" vp
    WHERE vp."UnitId" = u."Id" AND vp."CompanyId" = u."CompanyId" AND vp."IsDeleted" = false
    ORDER BY vp."EffectiveEndDateUtc" DESC
    LIMIT 1
) ins ON true
LEFT JOIN LATERAL (
    SELECT pv."CertificateOrFolioNumber", pv."VerificationDateUtc", pv."Status" AS "VerificationStatus"
    FROM "Fleet"."UnitPeriodicVerifications" pv
    WHERE pv."UnitId" = u."Id" AND pv."CompanyId" = u."CompanyId" AND pv."IsDeleted" = false
    ORDER BY pv."VerificationDateUtc" DESC
    LIMIT 1
) ver ON true
WHERE u."IsDeleted" = false;

CREATE OR REPLACE VIEW "Billing"."vw_Invoices_Browser" AS
SELECT
    i."Id",
    i."CompanyId",
    c."BusinessName" AS "IssuerBusinessName",
    c."CompanyCode",
    i."Serie",
    i."Folio",
    i."InvoiceType",
    i."Status",
    i."IssueDateUtc",
    i."PaymentForm",
    i."PaymentMethod",
    i."Currency",
    i."ExchangeRate",
    i."ExpeditionPlace",
    i."ClientId",
    i."ClientRfc",
    i."ClientBusinessName",
    i."AssignmentOrderId",
    tot."Subtotal",
    tot."Discount",
    tot."TaxIvaAmount",
    tot."RetentionIvaAmount",
    tot."Total",
    tim."Uuid" AS "FiscalUuid",
    tim."StampedAtUtc",
    tim."CancellationStatus",
    i."CreatedAtUtc",
    i."CreatedBy",
    i."UpdatedAtUtc",
    i."IsDeleted"
FROM "Billing"."Invoices" i
LEFT JOIN "Master"."Companies" c ON c."Id" = i."CompanyId"
LEFT JOIN "Billing"."InvoiceTotals" tot ON tot."InvoiceId" = i."Id"
LEFT JOIN "Billing"."InvoiceTimbres" tim ON tim."InvoiceId" = i."Id"
WHERE i."IsDeleted" = false;

CREATE OR REPLACE VIEW "Treasury"."vw_TripSettlements_Browser" AS
SELECT
    ts."Id",
    ts."CompanyId",
    c."BusinessName" AS "CompanyName",
    ts."Folio",
    ts."AssignmentOrderId",
    ts."AssignmentOrderFolio",
    o."Origin" AS "TripOrigin",
    o."Destination" AS "TripDestination",
    o."Status" AS "AssignmentStatus",
    ts."OperatorId",
    emp."EmployeeNumber" AS "OperatorCode",
    ts."OperatorName",
    ts."UnitId",
    ts."UnitEconomicNumber",
    u."Plate" AS "UnitPlate",
    u."Brand" AS "UnitBrand",
    ts."SettlementDateUtc",
    ts."Status",
    ts."InitialOdometerKm",
    ts."FinalOdometerKm",
    ts."RouteDescription",
    ts."BaseFreightAmount",
    ts."TotalBonusesAmount",
    ts."TotalExpensesAmount",
    ts."TotalAdvancesAmount",
    ts."FuelDeductionAmount",
    ts."OtherDeductionsAmount",
    ts."NetAmountToPay",
    ts."PaidAtUtc",
    ts."CreatedAtUtc",
    ts."IsDeleted"
FROM "Treasury"."TripSettlements" ts
LEFT JOIN "Master"."Companies" c ON c."Id" = ts."CompanyId"
LEFT JOIN "Fleet"."AssignmentOrders" o ON o."Id" = ts."AssignmentOrderId"
LEFT JOIN "Payroll"."Employees" emp ON emp."Id" = ts."OperatorId"
LEFT JOIN "Fleet"."Units" u ON u."Id" = ts."UnitId"
WHERE ts."IsDeleted" = false;

CREATE OR REPLACE VIEW "Workshop"."vw_WorkOrders_Browser" AS
SELECT
    wo."Id",
    wo."CompanyId",
    c."BusinessName" AS "CompanyName",
    wo."Folio",
    wo."OrderType",
    wo."Status",
    wo."UnitId",
    wo."UnitEconomicNumber",
    u."Plate" AS "UnitPlate",
    u."Brand" AS "UnitBrand",
    u."UnitType",
    wo."WorkshopId",
    wo."WorkshopName",
    wo."Mileage",
    wo."FailureReported",
    wo."Comments",
    wc."LaborCost",
    wc."PartsCost",
    wc."EstimatedCost",
    wc."RequiresApproval",
    wc."IsApproved",
    wc."ApprovedBy",
    wc."ApprovedAtUtc",
    wo."CreatedAtUtc",
    wo."CreatedBy",
    wo."UpdatedAtUtc",
    wo."IsDeleted"
FROM "Workshop"."WorkOrders" wo
LEFT JOIN "Master"."Companies" c ON c."Id" = wo."CompanyId"
LEFT JOIN "Fleet"."Units" u ON u."Id" = wo."UnitId"
LEFT JOIN "Workshop"."WorkOrderCosts" wc ON wc."WorkOrderId" = wo."Id"
WHERE wo."IsDeleted" = false;

CREATE OR REPLACE VIEW "Treasury"."vw_BankMovements_Browser" AS
SELECT
    bm."Id",
    bm."CompanyId",
    c."BusinessName" AS "CompanyName",
    bm."BankAccountId",
    ba."BankName",
    ba."AccountNumber",
    ba."Clabe",
    ba."Alias" AS "BankAccountAlias",
    bm."MovementFolio",
    bm."MovementType",
    bm."Category",
    bm."Amount",
    bm."Currency",
    bm."ExchangeRate",
    bm."MovementDateUtc",
    bm."Status",
    bm."Concept",
    bm."ReferenceNumber",
    bm."BeneficiaryOrClientName",
    bm."BeneficiaryRfc",
    bm."RelatedInvoiceId",
    bm."RelatedTripSettlementId",
    bm."CreatedAtUtc",
    bm."IsDeleted"
FROM "Treasury"."BankMovements" bm
LEFT JOIN "Master"."Companies" c ON c."Id" = bm."CompanyId"
LEFT JOIN "Treasury"."BankAccounts" ba ON ba."Id" = bm."BankAccountId"
WHERE bm."IsDeleted" = false;

CREATE OR REPLACE VIEW "Master"."vw_PurchaseOrders_Browser" AS
SELECT
    po."Id",
    po."CompanyId",
    c."BusinessName" AS "CompanyName",
    po."Folio",
    po."OrderDateUtc",
    po."PromisedDeliveryDateUtc",
    po."Status",
    po."SupplierId",
    po."SupplierName",
    po."RequesterId",
    po."RequesterName",
    po."WarehouseId",
    po."WarehouseName",
    po."Destination",
    po."Currency",
    po."ExchangeRate",
    po."Notes",
    pot."Subtotal",
    pot."Tax",
    pot."Total",
    pot."RequiresApproval",
    pot."IsApproved",
    pot."ApprovedBy",
    pot."ApprovedAtUtc",
    po."CreatedAtUtc",
    po."CreatedBy",
    po."IsDeleted"
FROM "Master"."PurchaseOrders" po
LEFT JOIN "Master"."Companies" c ON c."Id" = po."CompanyId"
LEFT JOIN "Master"."PurchaseOrderTotals" pot ON pot."PurchaseOrderId" = po."Id"
WHERE po."IsDeleted" = false;

CREATE OR REPLACE VIEW "Payroll"."vw_Employees_Browser" AS
SELECT
    e."Id",
    e."CompanyId",
    c."BusinessName" AS "CompanyName",
    e."EmployeeNumber",
    e."FullName",
    e."Rfc",
    e."Curp",
    e."Email",
    e."Phone",
    e."JobTitle",
    e."Status",
    ee."HireDate",
    ee."Department",
    ee."Position",
    ee."ContractType",
    ee."ShiftType",
    ee."PaymentFrequency",
    ee."DailySalary",
    ee."MonthlySalary",
    ee."BankName",
    ee."Clabe",
    e."CreatedAtUtc",
    e."CreatedBy",
    e."IsDeleted"
FROM "Payroll"."Employees" e
LEFT JOIN "Master"."Companies" c ON c."Id" = e."CompanyId"
LEFT JOIN "Payroll"."EmployeeEmployments" ee ON ee."EmployeeId" = e."Id"
WHERE e."IsDeleted" = false;
