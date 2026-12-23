using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

internal static partial class ScreenControlSeedCatalog
{
    private static List<ScreenManifest> BuildSettlementTreasuryAndMasterManifests() =>
    [
        CreateManifest(511, "PAYROLL", "Payroll.TripSettlementBrowser", "/payroll/settlements",
            "Liquidaciones & Comisiones", "Driver Trip Settlements",
            "Calcula pagos de viajes por kilómetro o comisión, deduce anticipos de ruta y prepara timbrado de raya.",
            "Calculates trip settlements by mileage or commission, deducts advances, and prepares payroll pay.",
            "PAYROLL_SETTLE_VIEW", ScreenSensitivityLevels.Pii,
            [
                Field("driverId", "payroll.settlement.driverId", "Operador", "Driver", "lookup", true, "REQUIRED", ScreenSensitivityLevels.Pii, 1),
                Field("grossCommission", "payroll.settlement.gross", "Comisión Bruta", "Gross Commission", "decimal", true, "MIN>=0", ScreenSensitivityLevels.Pii, 2),
                Field("netPayAmount", "payroll.settlement.netPay", "Neto a Pagar", "Net Pay Amount", "decimal", true, null, ScreenSensitivityLevels.Restricted, 3),
                Field("authToken", "payroll.settlement.authToken", "Token Autorización", "Approval Token", "password", false, null, ScreenSensitivityLevels.Restricted, 4)
            ],
            [
                ActionSpec("view", "payroll.settlement.grid", "Consultar Liquidaciones", "View Settlements", "VIEW", 1),
                ActionSpec("create", "payroll.settlement.btnCreate", "Calcular Liquidación", "Calculate Settlement", "CREATE", 2),
                ActionSpec("approve", "payroll.settlement.btnApprove", "Autorizar Pago", "Authorize Payout", "EXECUTE", 3)
            ],
            [
                Rule("SETTLE_ADVANCE_NET", "Descuento Obligatorio de Gastos Comprobados", "Mandatory Advance Deduction",
                    "Todo anticipo en tránsito pendiente del operador debe conciliarse en su liquidación vigente.",
                    "Outstanding trip cash advances must be reconciled within the active driver settlement.",
                    "Existen anticipos sin comprobar asociados a los viajes seleccionados.")
            ]),

        CreateManifest(512, "PAYROLL", "Payroll.EmployeePersonalLoanBrowser", "/payroll/loans",
            "Préstamos & Anticipos", "Employee Loans & Advances",
            "Administra créditos personales al trabajador, amortización semanal y saldos por descontar en nómina.",
            "Manages employee personal loans, weekly amortization schedules, and payroll balances.",
            "PAYROLL_SETTLE_VIEW", ScreenSensitivityLevels.Pii,
            [
                Field("employeeId", "payroll.loans.employeeId", "Trabajador", "Employee", "lookup", true, "REQUIRED", ScreenSensitivityLevels.Pii, 1),
                Field("principalAmount", "payroll.loans.amount", "Monto Solicitado", "Requested Amount", "decimal", true, "MIN>0", ScreenSensitivityLevels.Pii, 2),
                Field("weeklyDeduction", "payroll.loans.deduction", "Descuento Semanal", "Weekly Deduction", "decimal", true, "MIN>0", ScreenSensitivityLevels.Pii, 3)
            ],
            [
                ActionSpec("view", "payroll.loans.grid", "Consultar Préstamos", "View Loans", "VIEW", 1),
                ActionSpec("create", "payroll.loans.btnCreate", "Otorgar Préstamo", "Grant Loan", "CREATE", 2)
            ],
            [
                Rule("LOAN_LFT_CAP", "Tope de Descuento LFT", "Payroll Deduction Cap",
                    "La amortización periódica debe respetar los límites de descuento permitidos sobre el salario neto.",
                    "Periodic loan deductions must respect statutory net-salary retention limits.",
                    "El descuento semanal excede la capacidad de retención permitida.")
            ]),

        CreateManifest(521, "PAYROLL", "Payroll.EmployeeBrowser", "/payroll/employees",
            "Padrón de Empleados & Choferes", "Employees & Drivers Directory",
            "Expediente maestro laboral: datos personales, RFC, CURP, NSS IMSS, licencia SCT y sueldo diario.",
            "Master workforce file: personal details, RFC, CURP, IMSS NSS, SCT license, and daily wage.",
            "PAYROLL_HR_VIEW", ScreenSensitivityLevels.Pii,
            [
                Field("employeeNumber", "payroll.emp.number", "No. Trabajador", "Employee Number", "string", true, "REQUIRED;UNIQUE", ScreenSensitivityLevels.Internal, 1),
                Field("fullName", "payroll.emp.fullName", "Nombre Completo", "Full Name", "string", true, "REQUIRED", ScreenSensitivityLevels.Internal, 2),
                Field("curp", "payroll.emp.curp", "CURP", "CURP", "string", true, "REQUIRED;CURP_18", ScreenSensitivityLevels.Pii, 3),
                Field("nss", "payroll.emp.nss", "NSS IMSS", "IMSS NSS", "string", true, "REQUIRED;LEN=11", ScreenSensitivityLevels.Pii, 4),
                Field("dailyWage", "payroll.emp.dailyWage", "Salario Diario Integrado", "Integrated Daily Wage", "decimal", true, "MIN>0", ScreenSensitivityLevels.Restricted, 5),
                Field("bankAccount", "payroll.emp.clabe", "Cuenta CLABE Nómina", "Payroll CLABE Account", "string", false, "LEN=18", ScreenSensitivityLevels.Restricted, 6)
            ],
            [
                ActionSpec("view", "payroll.emp.grid", "Consultar Padrón", "View Directory", "VIEW", 1),
                ActionSpec("create", "payroll.emp.btnCreate", "Alta de Trabajador", "Hire Employee", "CREATE", 2),
                ActionSpec("update", "payroll.emp.btnEdit", "Actualizar Expediente", "Update File", "UPDATE", 3)
            ],
            [
                Rule("HR_CURP_NSS_VALID", "Validación Fiscal IMSS y CURP", "IMSS NSS & CURP Validation",
                    "Todo trabajador activo requiere CURP de 18 posiciones y NSS de 11 dígitos válidos para timbrar nómina.",
                    "Active employees require valid 18-char CURP and 11-digit IMSS NSS for payroll stamping.",
                    "Formato inválido de CURP o NSS para timbrado CFDI Nómina 1.2.")
            ]),

        CreateManifest(611, "TREASURY", "Treasury.BankAccountBrowser", "/treasury/accounts",
            "Cuentas Bancarias & Movimientos", "Bank Accounts & Movements",
            "Administra cuentas bancarias corporativas, saldos operativos, transferencias SPEI y flujos de tesorería.",
            "Manages corporate bank accounts, operating balances, SPEI transfers, and treasury cashflows.",
            "TREASURY_VIEW", ScreenSensitivityLevels.Pii,
            [
                Field("bankName", "treasury.accounts.bank", "Institución Bancaria", "Bank Institution", "string", true, "REQUIRED", ScreenSensitivityLevels.Internal, 1),
                Field("clabe", "treasury.accounts.clabe", "CLABE Interbancaria", "Interbank CLABE", "string", true, "REQUIRED;LEN=18", ScreenSensitivityLevels.Restricted, 2),
                Field("balance", "treasury.accounts.balance", "Saldo Disponible", "Available Balance", "decimal", false, null, ScreenSensitivityLevels.Restricted, 3)
            ],
            [
                ActionSpec("view", "treasury.accounts.grid", "Consultar Cuentas", "View Accounts", "VIEW", 1),
                ActionSpec("create", "treasury.accounts.btnCreate", "Registrar Cuenta", "Register Account", "CREATE", 2)
            ],
            [
                Rule("TREASURY_CLABE_18", "CLABE Interbancaria 18 Dígitos", "18-Digit CLABE Standard",
                    "Toda cuenta nacional requiere CLABE exacta de 18 dígitos numéricos verificados.",
                    "Domestic bank accounts require an exact validated 18-digit numeric CLABE.",
                    "La CLABE interbancaria debe contener exactamente 18 dígitos.")
            ]),

        CreateManifest(612, "TREASURY", "Treasury.BankReconciliationBrowser", "/treasury/reconciliation",
            "Conciliación Bancaria", "Bank Reconciliation",
            "Cruza estados de cuenta bancarios contra movimientos auxiliares, cobranza aplicada y pagos a proveedor.",
            "Matches bank statement lines against auxiliary ledger movements, receipts, and vendor disbursements.",
            "TREASURY_VIEW", ScreenSensitivityLevels.Pii,
            [
                Field("accountId", "treasury.recon.accountId", "Cuenta Bancaria", "Bank Account", "lookup", true, "REQUIRED", ScreenSensitivityLevels.Pii, 1),
                Field("statementPeriod", "treasury.recon.period", "Periodo Conciliado", "Statement Period", "date", true, "REQUIRED", ScreenSensitivityLevels.Internal, 2),
                Field("statementBalance", "treasury.recon.balance", "Saldo Estado de Cuenta", "Bank Statement Balance", "decimal", true, null, ScreenSensitivityLevels.Restricted, 3)
            ],
            [
                ActionSpec("view", "treasury.recon.grid", "Ver Partidas", "View Line Items", "VIEW", 1),
                ActionSpec("reconcile", "treasury.recon.btnMatch", "Conciliar Partidas", "Match Statements", "EXECUTE", 2)
            ],
            [
                Rule("RECON_PERIOD_LOCK", "Bloqueo por Periodo Conciliado", "Reconciled Period Lock",
                    "Una vez cerrado el periodo bancario no se permite alterar movimientos conciliados.",
                    "Closed reconciliation periods lock matched ledger entries from modification.",
                    "El periodo bancario seleccionado ya se encuentra conciliado y cerrado.")
            ]),

        CreateManifest(613, "TREASURY", "Treasury.PettyCashFundBrowser", "/treasury/petty-cash",
            "Caja Chica & Gastos de Ruta", "Petty Cash & Route Expenses",
            "Controla fondos fijos por base operativa, reposiciones, comprobantes fiscales y reembolsos menores.",
            "Controls operating-base petty cash funds, replenishments, tax receipts, and minor reimbursements.",
            "TREASURY_VIEW", ScreenSensitivityLevels.Internal,
            [
                Field("fundName", "treasury.petty.fund", "Fondo Operativo", "Operating Fund", "string", true, "REQUIRED", ScreenSensitivityLevels.Public, 1),
                Field("custodianId", "treasury.petty.custodian", "Responsable de Fondo", "Custodian", "lookup", true, "REQUIRED", ScreenSensitivityLevels.Pii, 2),
                Field("expenseAmount", "treasury.petty.amount", "Importe Comprobado", "Voucher Amount", "decimal", true, "MIN>0", ScreenSensitivityLevels.Internal, 3)
            ],
            [
                ActionSpec("view", "treasury.petty.grid", "Consultar Fondos", "View Funds", "VIEW", 1),
                ActionSpec("replenish", "treasury.petty.btnReplenish", "Solicitar Reposición", "Request Replenishment", "EXECUTE", 2)
            ],
            [
                Rule("PETTY_FUND_CEILING", "Tope de Fondo Fijo", "Petty Cash Fund Ceiling",
                    "La suma de efectivo y vales por comprobar no puede exceder el monto autorizado del fondo fijo.",
                    "Combined cash and unliquidated vouchers cannot exceed the authorized fund ceiling.",
                    "El monto solicitado excede el límite autorizado para esta caja chica.")
            ]),

        CreateManifest(711, "COMMERCIAL", "Commercial.CustomerBrowser", "/commercial/customers",
            "Cartera de Clientes & Límites", "Customer Portfolio & Credit Limits",
            "Administra datos fiscales de clientes, límites de crédito autorizados, días de vencimiento y estatus comercial.",
            "Manages customer tax profiles, credit limits, payment terms, and commercial standing.",
            "COMMERCIAL_VIEW", ScreenSensitivityLevels.Pii,
            [
                Field("legalName", "commercial.cust.name", "Razón Social", "Legal Name", "string", true, "REQUIRED", ScreenSensitivityLevels.Internal, 1),
                Field("rfc", "commercial.cust.rfc", "RFC Cliente", "Customer RFC", "string", true, "REQUIRED;SAT_RFC", ScreenSensitivityLevels.Pii, 2),
                Field("creditLimit", "commercial.cust.creditLimit", "Límite de Crédito", "Credit Limit", "decimal", true, "MIN>=0", ScreenSensitivityLevels.Restricted, 3),
                Field("creditDays", "commercial.cust.creditDays", "Días de Crédito", "Credit Days", "number", true, "MIN>=0", ScreenSensitivityLevels.Internal, 4)
            ],
            [
                ActionSpec("view", "commercial.cust.grid", "Listar Clientes", "List Customers", "VIEW", 1),
                ActionSpec("create", "commercial.cust.btnCreate", "Alta de Cliente", "Create Customer", "CREATE", 2)
            ],
            [
                Rule("COMM_CREDIT_HOLD", "Bloqueo Automático por Límite de Crédito", "Credit Limit Hold",
                    "Clientes con saldo vencido o por encima de su límite de crédito requieren autorización para nuevos despachos.",
                    "Customers exceeding credit limits or with overdue balances require executive override for dispatch.",
                    "El cliente superó su límite de crédito autorizado.")
            ]),

        CreateManifest(712, "COMMERCIAL", "Commercial.CommercialAgreementBrowser", "/commercial/agreements",
            "Convenios Tarifarios de Flete", "Freight Rate Agreements",
            "Define tarifas pactadas por ruta, tipo de carga, equipo, estadias y vigencia contractual por cliente.",
            "Defines contracted freight rates by lane, cargo type, equipment, detention fees, and validity.",
            "COMMERCIAL_VIEW", ScreenSensitivityLevels.Internal,
            [
                Field("agreementCode", "commercial.agree.code", "Clave Convenio", "Agreement Code", "string", true, "REQUIRED", ScreenSensitivityLevels.Public, 1),
                Field("customerId", "commercial.agree.customerId", "Cliente", "Customer", "lookup", true, "REQUIRED", ScreenSensitivityLevels.Internal, 2),
                Field("ratePerKm", "commercial.agree.rate", "Tarifa Base", "Base Rate", "decimal", true, "MIN>0", ScreenSensitivityLevels.Internal, 3),
                Field("effectiveUntil", "commercial.agree.until", "Vigencia Hasta", "Valid Until", "date", true, "REQUIRED", ScreenSensitivityLevels.Internal, 4)
            ],
            [
                ActionSpec("view", "commercial.agree.grid", "Consultar Convenios", "View Agreements", "VIEW", 1),
                ActionSpec("create", "commercial.agree.btnCreate", "Nuevo Convenio", "New Agreement", "CREATE", 2)
            ],
            [
                Rule("COMM_AGREE_EXPIRY", "Vigencia Contractual Obligatoria", "Mandatory Validity Window",
                    "Sólo convenios vigentes en la fecha de despacho pueden aplicarse automáticamente a órdenes de carga.",
                    "Only agreements active on the dispatch date auto-price freight assignment orders.",
                    "El convenio seleccionado está vencido o fuera de vigencia.")
            ]),

        CreateManifest(811, "EXECUTIVE", "Executive.ExecutiveBiDashboard", "/executive/bi-dashboard",
            "Tablero Integral de Control", "Executive Control Dashboard",
            "Consolida KPIs estratégicos de ingresos, rentabilidad por kilómetro, disponibilidad de flota y flujo operativo.",
            "Consolidates strategic revenue KPIs, profitability per km, fleet availability, and cashflow.",
            "EXECUTIVE_VIEW", ScreenSensitivityLevels.Restricted,
            [
                Field("dateRange", "executive.bi.dateRange", "Periodo Analizado", "Analysis Period", "date", true, "REQUIRED", ScreenSensitivityLevels.Public, 1),
                Field("revenueTotal", "executive.bi.revenue", "Ingresos Facturados", "Billed Revenue", "decimal", false, null, ScreenSensitivityLevels.Restricted, 2),
                Field("operatingMargin", "executive.bi.margin", "Margen Operativo (%)", "Operating Margin (%)", "decimal", false, null, ScreenSensitivityLevels.Restricted, 3)
            ],
            [
                ActionSpec("view", "executive.bi.dashboard", "Visualizar Tablero", "View Dashboard", "VIEW", 1),
                ActionSpec("export", "executive.bi.btnExport", "Exportar Resumen Ejecutivo", "Export Executive Pack", "EXPORT", 2)
            ],
            [
                Rule("BI_COMPANY_SCOPE", "Aislamiento Multi-Empresa de KPIs", "Multi-Tenant KPI Isolation",
                    "Las métricas ejecutivas se calculan exclusivamente sobre empresas autorizadas para el usuario activo.",
                    "Executive metrics aggregate solely across companies authorized for the active session.",
                    "Sin acceso a métricas consolidadas de la empresa seleccionada.")
            ]),

        CreateManifest(911, "MASTER", "Master.CompanyBrowser", "/master/companies",
            "Empresas & Razones Sociales", "Companies & Legal Entities",
            "Administra razones sociales, RFC emisor, certificados CSD, domicilios fiscales y configuración multiempresa.",
            "Manages legal entities, issuer RFC, CSD certificates, tax addresses, and multi-tenant configuration.",
            "MASTER_ADMIN_VIEW", ScreenSensitivityLevels.Restricted,
            [
                Field("companyName", "master.comp.name", "Razón Social", "Legal Name", "string", true, "REQUIRED", ScreenSensitivityLevels.Internal, 1),
                Field("issuerRfc", "master.comp.rfc", "RFC Emisor", "Issuer RFC", "string", true, "REQUIRED;SAT_RFC", ScreenSensitivityLevels.Pii, 2),
                Field("csdCerFile", "master.comp.csd", "Certificado CSD (.cer)", "CSD Certificate", "string", false, null, ScreenSensitivityLevels.Restricted, 3)
            ],
            [
                ActionSpec("view", "master.comp.grid", "Listar Empresas", "List Companies", "VIEW", 1),
                ActionSpec("create", "master.comp.btnCreate", "Nueva Empresa", "Create Company", "CREATE", 2),
                ActionSpec("update", "master.comp.btnEdit", "Editar Configuración", "Edit Settings", "UPDATE", 3)
            ],
            [
                Rule("MASTER_RFC_UNIQUE", "Unicidad de Razón Social y RFC Emisor", "Unique Legal Entity RFC",
                    "Cada empresa activa debe contar con RFC válido y régimen fiscal configurado antes de emitir CFDI.",
                    "Each active company requires a valid issuer RFC and tax regime before CFDI issuance.",
                    "El RFC emisor ingresado es inválido o ya está registrado.")
            ]),

        CreateManifest(912, "MASTER", "Master.TenantBusinessRuleBrowser", "/master/tenant-rules",
            "Reglas de Negocio del Tenant", "Tenant Business Rules & Governance",
            "Gobernanza operativa por empresa: parámetros multitenant, feature flags de copiloto IA y manifiestos de pantalla.",
            "Per-company operational governance: tenant parameters, AI copilot feature flags, and screen manifests.",
            "MASTER_ADMIN_VIEW", ScreenSensitivityLevels.Restricted,
            [
                Field("parameterKey", "master.rules.paramKey", "Clave de Parámetro", "Parameter Key", "string", true, "REQUIRED", ScreenSensitivityLevels.Internal, 1),
                Field("flagKey", "master.rules.flagKey", "Clave Feature Flag", "Feature Flag Key", "string", true, "REQUIRED", ScreenSensitivityLevels.Internal, 2),
                Field("llmMode", "master.rules.llmMode", "Modo Motor LLM", "LLM Engine Mode", "enum", true, "LOCAL_RULE_ONLY|LOCAL_LLM|CLOUD_HYBRID", ScreenSensitivityLevels.Restricted, 3)
            ],
            [
                ActionSpec("view", "master.rules.grid", "Consultar Gobernanza", "View Governance", "VIEW", 1),
                ActionSpec("update", "master.rules.btnSave", "Guardar Reglas y Flags", "Save Rules & Flags", "UPDATE", 2)
            ],
            [
                Rule("GOV_TENANT_OVERRIDE", "Prioridad Override Empresa sobre Global", "Tenant Override Priority",
                    "Todo parámetro o feature flag configurado a nivel empresa prevalece sobre la configuración global base.",
                    "Company-level parameters and feature flags always take precedence over global defaults.",
                    "Sólo administradores de plataforma pueden modificar el alcance global.")
            ]),

        CreateManifest(921, "MASTER", "Master.UserBrowser", "/master/users",
            "Usuarios & Asignación de Roles", "Users & Role Assignment",
            "Controla cuentas de usuario, roles RBAC por pantalla, acceso multiempresa y políticas de contraseña.",
            "Controls user accounts, per-screen RBAC role matrices, multi-company access, and credential policies.",
            "MASTER_ADMIN_VIEW", ScreenSensitivityLevels.Restricted,
            [
                Field("username", "master.users.username", "Usuario", "Username", "string", true, "REQUIRED;UNIQUE", ScreenSensitivityLevels.Internal, 1),
                Field("fullName", "master.users.fullName", "Nombre Completo", "Full Name", "string", true, "REQUIRED", ScreenSensitivityLevels.Pii, 2),
                Field("email", "master.users.email", "Correo Corporativo", "Corporate Email", "string", true, "EMAIL", ScreenSensitivityLevels.Pii, 3),
                Field("roleIds", "master.users.roles", "Roles RBAC", "RBAC Roles", "lookup", true, "REQUIRED", ScreenSensitivityLevels.Restricted, 4)
            ],
            [
                ActionSpec("view", "master.users.grid", "Listar Usuarios", "List Users", "VIEW", 1),
                ActionSpec("create", "master.users.btnCreate", "Crear Usuario", "Create User", "CREATE", 2),
                ActionSpec("update", "master.users.btnEdit", "Asignar Roles RBAC", "Assign RBAC Roles", "UPDATE", 3)
            ],
            [
                Rule("RBAC_DENY_WINS", "Precedencia Deny-Wins en Permisos", "Deny-Wins RBAC Precedence",
                    "Cualquier denegación explícita a nivel usuario prevalece sobre los permisos heredados por rol.",
                    "Explicit user-level permission denials override any role-inherited grants.",
                    "El usuario tiene restricción explícita sobre el módulo seleccionado.")
            ])
    ];

    private static ScreenManifest CreateManifest(
        int menuNodeId,
        string moduleCode,
        string screenKey,
        string routePath,
        string titleEs,
        string titleEn,
        string purposeEs,
        string purposeEn,
        string requiredPermission,
        string minSensitivity,
        List<ScreenFieldSpec> fields,
        List<ScreenActionSpec> actions,
        List<ScreenBusinessRuleBinding> rules) => new()
    {
        MenuNodeId = menuNodeId,
        ModuleCode = moduleCode,
        ScreenKey = screenKey,
        RoutePath = routePath,
        TitleEs = titleEs,
        TitleEn = titleEn,
        PurposeEs = purposeEs,
        PurposeEn = purposeEn,
        RequiredPermission = requiredPermission,
        MinSensitivityLevel = minSensitivity,
        Version = "1.0.0",
        IsActive = true,
        CreatedBy = "SYSTEM",
        Fields = fields,
        Actions = actions,
        BusinessRuleBindings = rules
    };

    private static ScreenFieldSpec Field(
        string fieldKey,
        string domTargetId,
        string labelEs,
        string labelEn,
        string dataType,
        bool isRequired,
        string? validationExpr,
        string sensitivity,
        int order) => new()
    {
        FieldKey = fieldKey,
        DomTargetId = domTargetId,
        LabelEs = labelEs,
        LabelEn = labelEn,
        DataType = dataType,
        IsRequired = isRequired,
        ValidationRuleExpr = validationExpr,
        HelpTextEs = $"Capture {labelEs}.",
        HelpTextEn = $"Enter {labelEn}.",
        SensitivityLevel = sensitivity,
        DisplayOrder = order,
        CreatedBy = "SYSTEM"
    };

    private static ScreenActionSpec ActionSpec(
        string actionKey,
        string domTargetId,
        string labelEs,
        string labelEn,
        string rbacAction,
        int order) => new()
    {
        ActionKey = actionKey,
        DomTargetId = domTargetId,
        LabelEs = labelEs,
        LabelEn = labelEn,
        RequiredRbacAction = rbacAction,
        DisplayOrder = order,
        CreatedBy = "SYSTEM"
    };

    private static ScreenBusinessRuleBinding Rule(
        string ruleKey,
        string titleEs,
        string titleEn,
        string explanationEs,
        string explanationEn,
        string expectedErrorEs,
        string? expectedErrorEn = null) => new()
    {
        CompanyId = 0,
        RuleKey = ruleKey,
        FriendlyTitleEs = titleEs,
        FriendlyTitleEn = titleEn,
        ExplanationEs = explanationEs,
        ExplanationEn = explanationEn,
        ExpectedErrorMessageEs = expectedErrorEs,
        ExpectedErrorMessageEn = expectedErrorEn ?? explanationEn,
        IsActive = true,
        CreatedBy = "SYSTEM"
    };
}
