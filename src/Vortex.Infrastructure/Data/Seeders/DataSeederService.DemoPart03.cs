using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

public partial class DataSeederService
{
    private async Task SeedDemoPart03Async(CancellationToken cancellationToken)
    {
        var unit1 = _context.Units.Local.First(u => u.Id == 1);
        var unit2 = _context.Units.Local.First(u => u.Id == 2);
        var unit3 = _context.Units.Local.First(u => u.Id == 3);
        var unit4 = _context.Units.Local.First(u => u.Id == 4);
        var unit8 = _context.Units.Local.First(u => u.Id == 8);

        var emp1 = new Employee(1, "OP-001", "Juan Carlos Pérez Morales", "PEMJ800101XYZ", "PEMJ800101HDFRRN01", "OPERADOR", "LIC-FED-98124", 1);
        emp1.SetEmployment(new EmployeeEmployment(1, DateTime.UtcNow.AddYears(-3), "OPERACIONES", "OPERADOR_SENIOR", "INDETERMINADO", "DIURNA", "SEMANAL", 650.00m, 19500.00m, 4550.00m, 2.80m, "BBVA", "0123456789", "012180001234567890"));
        emp1.SetSocialSecurity(new EmployeeSocialSecurity(1, "12345678901", 650.00m, 679.38m, null, 0, "605", "64000"));
        emp1.SetDriverProfile(new EmployeeDriverProfile(1, true, "LIC-FED-98124", "FEDERAL_B", DateTime.UtcNow.AddDays(180), DateTime.UtcNow.AddDays(240), 1, "FULL", true, false, 8));

        var emp2 = new Employee(2, "OP-002", "Roberto González Silva", "GOSR850510AA2", "GOSR850510HNLRLB02", "OPERADOR", "LIC-FED-45123", 1);
        emp2.SetEmployment(new EmployeeEmployment(2, DateTime.UtcNow.AddYears(-1), "OPERACIONES", "OPERADOR_TRANSFER", "INDETERMINADO", "MIXTA", "SEMANAL", 550.00m, 16500.00m, 3850.00m, 2.50m, "SANTANDER", "9876543210", "014180009876543210"));
        emp2.SetSocialSecurity(new EmployeeSocialSecurity(2, "23456789012", 550.00m, 574.86m, "INF-9988", 1200.00m, "605", "64000"));
        emp2.SetDriverProfile(new EmployeeDriverProfile(2, true, "LIC-FED-45123", "FEDERAL_B", DateTime.UtcNow.AddDays(15), DateTime.UtcNow.AddDays(90), 2, "SENCILLO", false, false, 4));

        var emp3 = new Employee(3, "OP-003", "Carlos Mendoza Ortiz", "MEOC901201BB3", "MEOC901201HDFRNT03", "OPERADOR", "LIC-FED-78654", 1);
        emp3.SetEmployment(new EmployeeEmployment(3, DateTime.UtcNow.AddYears(-5), "OPERACIONES", "OPERADOR_FULL_HAZMAT", "INDETERMINADO", "MIXTA", "SEMANAL", 750.00m, 22500.00m, 5250.00m, 3.20m, "BANORTE", "1122334455", "072180001122334455"));
        emp3.SetSocialSecurity(new EmployeeSocialSecurity(3, "34567890123", 750.00m, 783.90m, null, 0, "605", "64000"));
        emp3.SetDriverProfile(new EmployeeDriverProfile(3, true, "LIC-FED-78654", "FEDERAL_E", DateTime.UtcNow.AddDays(320), DateTime.UtcNow.AddDays(300), 3, "FULL", true, true, 12));

        var emp4 = new Employee(4, "AY-101", "Miguel Ángel López Soto", "LOSM950315CC4", "LOSM950315HDFRPP04", "AYUDANTE", null, 1);
        emp4.SetEmployment(new EmployeeEmployment(4, DateTime.UtcNow.AddMonths(-6), "PATIO", "AYUDANTE_GENERAL", "INDETERMINADO", "DIURNA", "SEMANAL", 400.00m, 12000.00m, 2800.00m, 0m, "AZTECA", "5566778899", "127180005566778899"));
        emp4.SetSocialSecurity(new EmployeeSocialSecurity(4, "45678901234", 400.00m, 418.08m, null, 0, "605", "64000"));

        var emp5 = new Employee(5, 2, "RL-OP-01", "Héctor", null, "González", "Ramos", "GORH780412XYZ", "GORH780412HNLRL001", "OPERADOR_ESPECIALIZADO", "hector.gonzalez@vortex.mx", "8180009988", "ACTIVO");
        emp5.SetEmployment(new EmployeeEmployment(5, DateTime.UtcNow.AddYears(-2), "OPERACIONES", "OPERADOR_ESPECIALIZADO", "INDETERMINADO", "DIURNA", "SEMANAL", 800.00m, 24000.00m, 5600.00m, 3.20m, "BBVA", "9988776655", "012180009988776655"));
        emp5.SetSocialSecurity(new EmployeeSocialSecurity(5, "56789012345", 800.00m, 836.16m, null, 0, "605", "64000"));
        emp5.SetDriverProfile(new EmployeeDriverProfile(5, true, "LIC-FED-11223", "FEDERAL_E", DateTime.UtcNow.AddDays(200), DateTime.UtcNow.AddDays(180), null, "FULL", true, true, 10));

        var emp6 = new Employee(6, 3, "VT-OP-01", "Alejandro", null, "Vargas", "Navarro", "VANA820815XYZ", "VANA820815HAGRVR01", "OPERADOR_SENIOR", "alejandro.vargas@vortex.local", "4491234567", "ACTIVO");
        emp6.SetEmployment(new EmployeeEmployment(6, DateTime.UtcNow.AddYears(-1), "OPERACIONES", "OPERADOR_SENIOR", "INDETERMINADO", "DIURNA", "SEMANAL", 850.00m, 25500.00m, 5950.00m, 3.50m, "BBVA", "4491122334", "012180004491122334"));
        emp6.SetSocialSecurity(new EmployeeSocialSecurity(6, "67890123456", 850.00m, 888.42m, null, 0, "601", "20000"));
        emp6.SetDriverProfile(new EmployeeDriverProfile(6, true, "LIC-FED-77889", "FEDERAL_B", DateTime.UtcNow.AddDays(300), DateTime.UtcNow.AddDays(280), null, "FULL", true, false, 9));

        _context.Employees.AddRange(emp1, emp2, emp3, emp4, emp5, emp6);
        await _context.SaveChangesAsync(cancellationToken);

        var order1 = new AssignmentOrder(1, 1, "OA", "OA-2026-0001", "SENCILLO", "Monterrey, N.L.", "Ciudad de México");
        order1.AssignResources(unit1.Id, emp1.Id, "R-501");
        order1.SetSchedule(DateTime.UtcNow.AddDays(-2), DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(-2).AddHours(1), DateTime.UtcNow.AddDays(-1).AddHours(2));
        order1.SetTracking("CP-440129", "TIMBRADO_OK", "EVIDENCIAS_COMPLETAS");
        order1.UpdateStatus("ENTREGADO", "SYSTEM");

        var order2 = new AssignmentOrder(2, 1, "OA", "OA-2026-0002", "SENCILLO", "Guadalajara, Jal.", "Nuevo Laredo, Tamps.");
        order2.AssignResources(unit2.Id, emp2.Id, "R-502");
        order2.SetSchedule(DateTime.UtcNow.AddHours(-12), DateTime.UtcNow.AddHours(12), DateTime.UtcNow.AddHours(-11), null);
        order2.SetTracking("CP-440130", "TIMBRADO_OK", "EN_TRANSITO");
        order2.UpdateStatus("EN_RUTA", "SYSTEM");

        var order3 = new AssignmentOrder(3, 1, "OA", "OA-2026-0003", "FULL", "Querétaro, Qro.", "Altamira, Tamps.");
        order3.AssignResources(unit3.Id, emp3.Id, "R-501", "R-502");
        order3.SetSchedule(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(2));
        order3.SetTracking("CP-440131", "BORRADOR", "SIN_EVIDENCIAS");
        order3.UpdateStatus("PROGRAMADO", "SYSTEM");

        var order4 = new AssignmentOrder(4, 2, "RL", "RL-2026-0001", "SENCILLO", "Veracruz, Ver.", "Puebla, Pue.");
        order4.AssignResources(unit1.Id, emp1.Id, "R-501");
        order4.SetSchedule(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(2));
        order4.SetTracking("CP-440132", "TIMBRADO_OK", "PENDIENTE");
        order4.UpdateStatus("PROGRAMADO", "SYSTEM");

        var order5 = new AssignmentOrder(5, 2, "RL", "RL-2026-0002", "SENCILLO", "Toluca, EdoMex", "Monterrey, N.L.");
        order5.AssignResources(unit2.Id, emp2.Id); 
        order5.SetSchedule(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(2));
        order5.UpdateStatus("PROGRAMADO", "SYSTEM");

        var order6 = new AssignmentOrder(6, 3, "VT", "VT-2026-0001", "FULL", "Aguascalientes, Ags.", "Manzanillo, Col.");
        order6.AssignResources(unit8.Id, emp6.Id, "VT-R301");
        order6.SetSchedule(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(3));
        order6.SetTracking("CP-TEST-001", "TIMBRADO_OK", "LISTO_DESPACHO");
        order6.UpdateStatus("PROGRAMADO", "SYSTEM");

        _context.AssignmentOrders.AddRange(order1, order2, order3, order4, order5, order6);

        var viewDefault = new ScreenViewConfiguration(1, 0, "AssignmentOrdersBrowser", "Plantilla Estándar", "{\"columns\":[\"Id\",\"Folio\",\"Status\",\"TripType\",\"Origin\",\"Destination\"],\"density\":\"compact\"}", true);
        var viewComp1 = new ScreenViewConfiguration(2, 1, "AssignmentOrdersBrowser", "Vista Operativa Vortex Transportes", "{\"columns\":[\"Id\",\"Folio\",\"Status\",\"UnitEconomicNumber\",\"DriverFullName\",\"Destination\"],\"density\":\"comfortable\"}", true);
        var viewComp2 = new ScreenViewConfiguration(3, 2, "AssignmentOrdersBrowser", "Vista Fiscal Vortex", "{\"columns\":[\"Id\",\"Folio\",\"Status\",\"CartaPorteFolio\",\"CartaPorteStatus\",\"Trailer1Number\"],\"density\":\"compact\"}", true);
        var viewComp3 = new ScreenViewConfiguration(4, 3, "AssignmentOrdersBrowser", "Vista Operativa Vortex Transportes", "{\"columns\":[\"Id\",\"Folio\",\"Status\",\"UnitEconomicNumber\",\"DriverFullName\",\"Destination\"],\"density\":\"comfortable\"}", true);

        _context.ScreenViews.AddRange(viewDefault, viewComp1, viewComp2, viewComp3);
        await _context.SaveChangesAsync(cancellationToken);

        var wo1 = new WorkOrder(1, "OT-2026-0001", "PREVENTIVO", unit1.Id, unit1.EconomicNumber, 1, "Taller Central Monterrey", 145000, "Mantenimiento preventivo 150k km", "Servicio tipo B con cambio de filtros", "SYSTEM");
        wo1.AddTask(101, "Cambio de Aceite y Filtros de Motor", emp1.Id, emp1.FullName, 4.0m);
        wo1.AddTask(102, "Inspección de Frenos y Balatas", emp2.Id, emp2.FullName, 2.5m);
        wo1.AddPart("FIL-ACE-01", "Filtro Aceite Sintético Heavy Duty", 2, 450m);
        wo1.AddPart("LUB-15W40", "Aceite Motor 15W40 Cubeta 19L", 2, 1850m);
        wo1.UpdateStatus("EN_PROCESO", "SYSTEM");

        var wo2 = new WorkOrder(1, "OT-2026-0002", "CORRECTIVO", unit2.Id, unit2.EconomicNumber, 1, "Taller Central Monterrey", 220000, "Falla en alternador y batería", "Revisión eléctrica integral", "SYSTEM");
        wo2.AddTask(103, "Diagnóstico Eléctrico y Cambio de Alternador", emp2.Id, emp2.FullName, 3.5m);
        wo2.AddPart("ALT-24V-01", "Alternador Delco Remy 24V 160A", 1, 8200m);

        var wo3 = new WorkOrder(1, "OT-2026-0003", "CORRECTIVO", unit3.Id, unit3.EconomicNumber, 2, "Taller Especializado Saltillo", 185000, "Falla en embrague / clutch", "Cambio de kit de embrague completo", "SYSTEM");
        wo3.AddTask(104, "Bajar Transmisión y Cambio de Clutch", emp1.Id, emp1.FullName, 8.0m);
        wo3.AddPart("KIT-CLU-EATON", "Kit de Embrague Eaton Fuller 15.5 Easy Pedal", 1, 16800m);

        wo3.Costs.SetRequiresApproval(true);
        wo3.UpdateStatus("PENDIENTE_AUTORIZACION", "SYSTEM");

        var wo4 = new WorkOrder(2, "OT-RL-0001", "CORRECTIVO", unit4.Id, unit4.EconomicNumber, 3, "Taller Externo Bajío", 310000, "Fuga de aire en sistema neumático", "Política Taller: Requiere visto bueno si supera $10k", "SYSTEM");
        wo4.AddTask(105, "Reparación de Válvulas Neumáticas", emp3.Id, emp3.FullName, 5.0m);
        wo4.AddPart("VALV-NEUM-02", "Válvula de Gobernador Bendix", 2, 5200m);

        wo4.Costs.SetRequiresApproval(true);
        wo4.UpdateStatus("PENDIENTE_AUTORIZACION", "SYSTEM");

        _context.WorkOrders.AddRange(wo1, wo2, wo3, wo4);

        var po1 = new PurchaseOrder(
            1, "OC-2026-001", 101, "TractoPartes y Refacciones del Norte SA de CV",
            emp1.Id, emp1.FullName, 1, "Almacén Central Monterrey", "Taller Diésel Central",
            "MXN", "Suministro de filtros y lubricantes para servicio preventivo de flota.", "SYSTEM", DateTime.UtcNow.AddDays(5));
        po1.AddItem(201, "FLT-ACE-01", "Filtro de Aceite Donaldson P550388", 10, 450m, 16m, "SYSTEM");
        po1.AddItem(202, "ACE-15W40", "Aceite para Motor Mobil Delvac 15W40 Tambor 208L", 2, 6800m, 16m, "SYSTEM");
        po1.SetApprovalStatus(false, true, "GERENCIA_COMPRAS", "Dentro del presupuesto operativo estándar.", "SYSTEM");

        var po2 = new PurchaseOrder(
            1, "OC-2026-002", 102, "Llantas y Renovados Michelin México SA",
            emp1.Id, emp1.FullName, 1, "Almacén Central Monterrey", "Patio Carga y Llantas",
            "MXN", "Renovación semestral de neumáticos de tracción para tractocamiones.", "SYSTEM", DateTime.UtcNow.AddDays(7));
        po2.AddItem(203, "LLN-295-80", "Neumático Michelin X Multi D 295/80R22.5", 8, 8500m, 16m, "SYSTEM");
        po2.SetApprovalStatus(true, false, null, "El importe total supera el umbral estándar de autorización de $25,000 MXN.", "SYSTEM");

        var po3 = new PurchaseOrder(
            2, "OC-2026-003", 103, "Frenos y Balatas de Occidente SA de CV",
            emp3.Id, emp3.FullName, 2, "Almacén Refacciones Guadalajara", "Mantenimiento Preventivo",
            "MXN", "Juegos de balatas de repuesto para remolques refrigerados.", "SYSTEM", DateTime.UtcNow.AddDays(3));
        po3.AddItem(204, "BAL-DEL-01", "Juego de Balatas Delanteras Meritor", 4, 1800m, 16m, "SYSTEM");
        po3.SetApprovalStatus(false, true, "GERENCIA_GDL", "Aprobada bajo política de compras especializada.", "SYSTEM");

        var po4 = new PurchaseOrder(
            2, "OC-2026-004", 104, "Turbos y Sistemas de Inyección Diésel",
            emp3.Id, emp3.FullName, 2, "Almacén Refacciones Guadalajara", "Taller Especializado GDL",
            "MXN", "Reemplazo mayor de turbocargador por daño en aspas.", "SYSTEM", DateTime.UtcNow.AddDays(4));
        po4.AddItem(205, "TRB-ISX-01", "Turbocargador Holset Cummins ISX15", 1, 28000m, 16m, "SYSTEM");
        po4.SetApprovalStatus(true, false, null, "El importe total ($32,480.00 MXN) excede el límite de compras de $15,000.00 MXN.", "SYSTEM");

        _context.PurchaseOrders.AddRange(po1, po2, po3, po4);

        var inv1 = new Invoice(
            folio: "FACT-2026-001",
            serie: "A",
            companyId: 1,
            clientId: 101,
            clientRfc: "APM920310XYZ",
            clientBusinessName: "ACEROS Y PERFILES MONTERREY SA DE CV",
            clientTaxRegime: "601",
            clientPostalCode: "64000",
            cfdiUse: "G03",
            paymentForm: "03",
            paymentMethod: "PPD",
            expeditionPlace: "64000",
            assignmentOrderId: order1.Id
        );
        inv1.AddItem("78101802", "Servicio de transporte federal de carga pesada Mty - CDMX", "E48", "Servicio", 1, 45000m, 0.16m, 0.04m, "SRV-TRN-01");
        inv1.MarkAsStamped(
            uuid: "4A5B6C7D-8E9F-4012-B345-6789ABCDEF01",
            stampedAtUtc: DateTime.UtcNow.AddDays(-2),
            satCertNumber: "30001000000400002434",
            cfdiStamp: "c2VsbG9fZGlnaXRhbF9jZmRpX2R1bW15X3NpbXVsYXRpb24=",
            satStamp: "c2VsbG9fc2F0X2R1bW15X3NpbXVsYXRpb25fMTIzNDU2Nzg5MA==",
            originalString: "||1.1|4A5B6C7D-8E9F-4012-B345-6789ABCDEF01|2026-10-11T12:00:00|PAC980101XYZ|c2VsbG9fZGlnaXRhbF9jZmRpX2R1bW15X3NpbXVsYXRpb24=|30001000000400002434||",
            qrCode: "https://verificacfdi.facturaelectronica.sat.gob.mx/default.aspx?id=4A5B6C7D-8E9F-4012-B345-6789ABCDEF01&re=TIE120401ABC&rr=APM920310XYZ&tt=50400.00&fe=12345678",
            xmlPayload: "<?xml version=\"1.0\" encoding=\"utf-8\"?><cfdi:Comprobante xmlns:cfdi=\"http://www.sat.gob.mx/cfd/4\" Version=\"4.0\" Folio=\"FACT-2026-001\" Total=\"50400.00\"><cfdi:Emisor Rfc=\"TIE120401ABC\" Nombre=\"TRANSPORTES INTERNACIONALES VORTEX SA DE CV\" RegimenFiscal=\"601\"/><cfdi:Receptor Rfc=\"APM920310XYZ\" Nombre=\"ACEROS Y PERFILES MONTERREY SA DE CV\" UsoCFDI=\"G03\"/><cfdi:Complemento><tfd:TimbreFiscalDigital xmlns:tfd=\"http://www.sat.gob.mx/TimbreFiscalDigital\" Version=\"1.1\" UUID=\"4A5B6C7D-8E9F-4012-B345-6789ABCDEF01\" FechaTimbrado=\"2026-10-11T12:00:00\"/></cfdi:Complemento></cfdi:Comprobante>"
        );

        var inv2 = new Invoice(
            folio: "FACT-2026-002",
            serie: "A",
            companyId: 1,
            clientId: 102,
            clientRfc: "CCM850101XYZ",
            clientBusinessName: "CERVECERIA CUAUHTEMOC MOCTEZUMA SA DE CV",
            clientTaxRegime: "601",
            clientPostalCode: "64000",
            cfdiUse: "G03",
            paymentForm: "03",
            paymentMethod: "PUE",
            expeditionPlace: "64000",
            assignmentOrderId: order2.Id
        );
        inv2.AddItem("78101802", "Flete foráneo en caja seca Monterrey - Guadalajara", "E48", "Servicio", 1, 60000m, 0.16m, 0.04m, "SRV-TRN-02");
        var cp2 = new InvoiceCartaPorte(
            invoice: inv2,
            idCcp: "CCC11111-2222-3333-4444-555566667777",
            totalDistanceKm: 785.5m,
            originLocation: "Planta Cervecera Monterrey",
            originRfc: "CCM850101XYZ",
            originPostalCode: "64000",
            departureDateUtc: DateTime.UtcNow.AddDays(-1),
            destinationLocation: "CEDIS Bebidas Guadalajara",
            destinationRfc: "CCM850101XYZ",
            destinationPostalCode: "44100",
            arrivalDateUtc: DateTime.UtcNow.AddDays(-1).AddHours(14),
            vehiclePlate: "77-AA-22",
            vehicleConfig: "T3S2",
            vehicleModelYear: 2023,
            sctPermitType: "TPAF01",
            sctPermitNumber: "SCT-MEX-987654",
            insuranceCompany: "Qualitas Seguros",
            insurancePolicy: "POL-AUTO-998877",
            operatorName: emp1.FullName,
            operatorRfc: emp1.Rfc,
            operatorLicense: emp1.LicenseNumber ?? "FED-998811",
            goodsDescription: "Bebidas embotelladas y malta en tarimas",
            weightInKg: 24500m
        );
        inv2.AttachCartaPorte(cp2);
        inv2.MarkAsStamped(
            uuid: "9B8C7D6E-5F4E-3D2C-1B0A-FEDCBA987654",
            stampedAtUtc: DateTime.UtcNow.AddDays(-1),
            satCertNumber: "30001000000400002434",
            cfdiStamp: "c2VsbG9fZGlnaXRhbF9jZmRpX2NhcnRhcG9ydGU=",
            satStamp: "c2VsbG9fc2F0X2NhcnRhcG9ydGVfZHVtbXk=",
            originalString: "||1.1|9B8C7D6E-5F4E-3D2C-1B0A-FEDCBA987654|2026-10-12T09:30:00|PAC980101XYZ|c2VsbG9fZGlnaXRhbF9jZmRpX2NhcnRhcG9ydGU=|30001000000400002434||",
            qrCode: "https://verificacfdi.facturaelectronica.sat.gob.mx/default.aspx?id=9B8C7D6E-5F4E-3D2C-1B0A-FEDCBA987654&re=TIE120401ABC&rr=CCM850101XYZ&tt=67200.00&fe=87654321",
            xmlPayload: "<?xml version=\"1.0\" encoding=\"utf-8\"?><cfdi:Comprobante xmlns:cfdi=\"http://www.sat.gob.mx/cfd/4\" Version=\"4.0\" Folio=\"FACT-2026-002\" Total=\"67200.00\"><cfdi:Complemento><cartaporte31:CartaPorte xmlns:cartaporte31=\"http://www.sat.gob.mx/CartaPorte31\" Version=\"3.1\" IdCCP=\"CCC11111-2222-3333-4444-555566667777\"/></cfdi:Complemento></cfdi:Comprobante>"
        );

        var inv3 = new Invoice(
            folio: "FACT-2026-003",
            serie: "A",
            companyId: 1,
            clientId: 103,
            clientRfc: "DLI931201ABC",
            clientBusinessName: "DISTRIBUIDORA LIVERPOOL SA DE CV",
            clientTaxRegime: "601",
            clientPostalCode: "05348",
            cfdiUse: "G03",
            paymentForm: "99",
            paymentMethod: "PPD",
            expeditionPlace: "64000"
        );
        inv3.AddItem("78101802", "Flete logístico de paquetería y retail Monterrey - Saltillo", "E48", "Servicio", 1, 25000m, 0.16m, 0.04m, "SRV-TRN-03");

        var inv4 = new Invoice(
            folio: "FACT-RL-001",
            serie: "RL",
            companyId: 2,
            clientId: 104,
            clientRfc: "LAN100520ABC",
            clientBusinessName: "LOGISTICA AUTOMOTRIZ NISSAN SA DE CV",
            clientTaxRegime: "601",
            clientPostalCode: "20000",
            cfdiUse: "G03",
            paymentForm: "03",
            paymentMethod: "PPD",
            expeditionPlace: "20000",
            assignmentOrderId: order4.Id
        );
        inv4.AddItem("78101802", "Transporte nodriza / madrina de vehículos terminados Aguascalientes - Laredo", "E48", "Servicio", 1, 85000m, 0.16m, 0.04m, "SRV-MAD-01");
        var cp4 = new InvoiceCartaPorte(
            invoice: inv4,
            idCcp: "CCC99999-8888-7777-6666-555544443333",
            totalDistanceKm: 650.0m,
            originLocation: "Planta Nissan Aguascalientes A1",
            originRfc: "LAN100520ABC",
            originPostalCode: "20000",
            departureDateUtc: DateTime.UtcNow.AddDays(-3),
            destinationLocation: "Patio Fronterizo Nuevo Laredo",
            destinationRfc: "LAN100520ABC",
            destinationPostalCode: "88000",
            arrivalDateUtc: DateTime.UtcNow.AddDays(-3).AddHours(10),
            vehiclePlate: "99-BB-33",
            vehicleConfig: "T3S2R4",
            vehicleModelYear: 2024,
            sctPermitType: "TPAF01",
            sctPermitNumber: "SCT-AGS-554433",
            insuranceCompany: "Axa Seguros México",
            insurancePolicy: "POL-CARGA-332211",
            operatorName: emp3.FullName,
            operatorRfc: emp3.Rfc,
            operatorLicense: emp3.LicenseNumber ?? "FED-778822",
            goodsDescription: "8 Vehículos nuevos tipo sedán Nissan Versa",
            weightInKg: 9600m
        );
        inv4.AttachCartaPorte(cp4);
        inv4.MarkAsStamped(
            uuid: "E1F2A3B4-C5D6-4E7F-8A9B-0C1D2E3F4A5B",
            stampedAtUtc: DateTime.UtcNow.AddDays(-3),
            satCertNumber: "30001000000400002434",
            cfdiStamp: "c2VsbG9fZW1wcmVzYV8yX2NhcnRhcG9ydGU=",
            satStamp: "c2VsbG9fc2F0X2VtcHJlc2FfMl9zaW11bGF0aW9u",
            originalString: "||1.1|E1F2A3B4-C5D6-4E7F-8A9B-0C1D2E3F4A5B|2026-10-10T15:00:00|PAC980101XYZ|c2VsbG9fZW1wcmVzYV8yX2NhcnRhcG9ydGU=|30001000000400002434||",
            qrCode: "https://verificacfdi.facturaelectronica.sat.gob.mx/default.aspx?id=E1F2A3B4-C5D6-4E7F-8A9B-0C1D2E3F4A5B&re=VTX180515XYZ&rr=LAN100520ABC&tt=95200.00&fe=01234567",
            xmlPayload: "<?xml version=\"1.0\" encoding=\"utf-8\"?><cfdi:Comprobante xmlns:cfdi=\"http://www.sat.gob.mx/cfd/4\" Version=\"4.0\" Folio=\"FACT-RL-001\" Total=\"95200.00\"><cfdi:Complemento><cartaporte31:CartaPorte xmlns:cartaporte31=\"http://www.sat.gob.mx/CartaPorte31\" Version=\"3.1\"/></cfdi:Complemento></cfdi:Comprobante>"
        );

        _context.Invoices.AddRange(inv1, inv2, inv3, inv4);
    }
}
