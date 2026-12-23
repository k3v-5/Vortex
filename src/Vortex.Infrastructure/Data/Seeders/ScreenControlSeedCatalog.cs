using System;
using System.Collections.Generic;
using System.Linq;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

internal static partial class ScreenControlSeedCatalog
{
    public static List<ScreenManifest> BuildCore26Manifests()
    {
        var list = new List<ScreenManifest>(26);
        list.AddRange(BuildFleetAndBillingManifests());
        list.AddRange(BuildSettlementTreasuryAndMasterManifests());
        return list;
    }

    public static List<ScreenManifest> BuildAllActiveManifests()
    {
        var combined = new List<ScreenManifest>(205);
        combined.AddRange(BuildCore26Manifests());
        combined.AddRange(BuildFleetExtendedManifests());
        combined.AddRange(BuildMasterExtendedManifests());
        combined.AddRange(BuildTreasuryExtendedManifests());
        combined.AddRange(BuildPayrollExtendedManifests());
        combined.AddRange(BuildWorkshopBillingFuelExtendedManifests());
        combined.AddRange(BuildCommercialExecutiveExtendedManifests());

        return combined
            .GroupBy(m => m.ScreenKey, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.First())
            .ToList();
    }

    private static List<ScreenManifest> BuildFleetAndBillingManifests() =>
    [
        CreateManifest(111, "FLEET", "Fleet.AssignmentOrderBrowser", "/fleet/assignment-orders",
            "Órdenes de Asignación", "Assignment Orders",
            "Gestiona la programación de viajes, asignación de tractor, remolque, operador y carta porte inicial.",
            "Manages trip dispatch scheduling, tractor, trailer, driver assignment, and initial waybill data.",
            "FLEET_DISPATCH_VIEW", ScreenSensitivityLevels.Internal,
            [
                Field("folio", "fleet.assignment.folio", "Folio de Orden", "Order Folio", "string", true, "REQUIRED", ScreenSensitivityLevels.Public, 1),
                Field("unitId", "fleet.assignment.unitId", "Unidad / Tractocamión", "Tractor Unit", "lookup", true, "REQUIRED;STATUS=AVAILABLE", ScreenSensitivityLevels.Internal, 2),
                Field("driverId", "fleet.assignment.driverId", "Operador Asignado", "Assigned Driver", "lookup", true, "REQUIRED;LICENSE_ACTIVE", ScreenSensitivityLevels.Pii, 3),
                Field("customerId", "fleet.assignment.customerId", "Cliente", "Customer", "lookup", true, "REQUIRED", ScreenSensitivityLevels.Internal, 4),
                Field("routeId", "fleet.assignment.routeId", "Ruta Operativa", "Operational Route", "lookup", true, "REQUIRED", ScreenSensitivityLevels.Internal, 5)
            ],
            [
                ActionSpec("view", "fleet.assignment.grid", "Consultar Órdenes", "View Orders", "VIEW", 1),
                ActionSpec("create", "fleet.assignment.btnCreate", "Nueva Orden de Asignación", "New Assignment Order", "CREATE", 2),
                ActionSpec("dispatch", "fleet.assignment.btnDispatch", "Despachar Viaje", "Dispatch Trip", "EXECUTE", 3)
            ],
            [
                Rule("FLEET_DISP_LICENSE", "Vigencia de Licencia Federal", "Federal License Validity",
                    "No se permite despachar una orden si la licencia del operador está vencida o suspendida.",
                    "Orders cannot be dispatched when the assigned driver's federal license is expired or suspended.",
                    "El operador seleccionado no cuenta con licencia federal vigente.")
            ]),

        CreateManifest(112, "FLEET", "Fleet.TripLogisticsBrowser", "/fleet/trip-logistics",
            "Torre de Control de Tráfico", "Traffic Control Tower",
            "Supervisa en tiempo real estatus de tránsito, llegadas a patio, incidencias en ruta y cumplimiento ETA.",
            "Monitors live transit statuses, yard arrivals, en-route incidents, and ETA compliance.",
            "FLEET_DISPATCH_VIEW", ScreenSensitivityLevels.Internal,
            [
                Field("tripStatus", "fleet.logistics.statusFilter", "Estatus de Tránsito", "Transit Status", "enum", false, null, ScreenSensitivityLevels.Public, 1),
                Field("originYard", "fleet.logistics.originYard", "Patio / Base Origen", "Origin Yard", "lookup", false, null, ScreenSensitivityLevels.Internal, 2),
                Field("etaWindow", "fleet.logistics.etaWindow", "Ventana ETA", "ETA Window", "date", false, null, ScreenSensitivityLevels.Internal, 3)
            ],
            [
                ActionSpec("view", "fleet.logistics.grid", "Monitorear Tráfico", "Monitor Traffic", "VIEW", 1),
                ActionSpec("updateStatus", "fleet.logistics.btnStatus", "Actualizar Estatus de Tramo", "Update Leg Status", "EXECUTE", 2)
            ],
            [
                Rule("FLEET_TOWER_POD", "Evidencia POD Previa al Cierre", "POD Required Before Closure",
                    "Todo viaje debe contar con registro de llegada y evidencia POD antes de marcarse como entregado.",
                    "Trips require arrival timestamps and POD confirmation prior to final delivery closure.",
                    "Falta registrar evidencia de entrega para cerrar el viaje.")
            ]),

        CreateManifest(113, "FLEET", "Fleet.VehicleTelemetryBrowser", "/fleet/telemetry",
            "Telemetría GPS & Geocercas", "GPS Telemetry & Geofences",
            "Integra posiciones AVL/GPS, eventos de geocerca, velocidad y alertas de desvío de ruta.",
            "Integrates AVL/GPS telemetry positions, geofence crossings, speed, and route deviation alerts.",
            "FLEET_DISPATCH_VIEW", ScreenSensitivityLevels.Internal,
            [
                Field("economicNumber", "fleet.telemetry.unitSearch", "No. Económico", "Unit Code", "string", false, null, ScreenSensitivityLevels.Public, 1),
                Field("geofenceId", "fleet.telemetry.geofence", "Geocerca", "Geofence", "lookup", false, null, ScreenSensitivityLevels.Internal, 2),
                Field("gpsCoordinates", "fleet.telemetry.coordinates", "Coordenadas GPS", "GPS Coordinates", "string", false, null, ScreenSensitivityLevels.Internal, 3)
            ],
            [
                ActionSpec("view", "fleet.telemetry.grid", "Consultar Posiciones", "View Positions", "VIEW", 1),
                ActionSpec("export", "fleet.telemetry.btnExport", "Exportar Bitácora AVL", "Export AVL Log", "EXPORT", 2)
            ],
            [
                Rule("FLEET_GPS_STALE", "Umbral de Señal GPS", "GPS Signal Threshold",
                    "Unidades sin reporte satelital mayor a 60 minutos en viaje activo generan alerta preventiva.",
                    "Active trip units without satellite ping for over 60 minutes trigger a preventive alert.",
                    "Unidad sin reporte GPS reciente.")
            ]),

        CreateManifest(121, "FLEET", "Fleet.UnitBrowser", "/fleet/units",
            "Tractocamiones & Unidades", "Tractors & Fleet Units",
            "Catálogo maestro de unidades motrices, placas, VIN, pólizas de seguro y proveedor de rastreo.",
            "Master catalog of powered units, license plates, VIN, insurance policies, and GPS providers.",
            "FLEET_MASTER_VIEW", ScreenSensitivityLevels.Internal,
            [
                Field("economicNumber", "fleet.units.economicNumber", "No. Económico", "Unit Number", "string", true, "REQUIRED;UNIQUE_COMPANY", ScreenSensitivityLevels.Public, 1),
                Field("plates", "fleet.units.plates", "Placas", "License Plates", "string", true, "REQUIRED", ScreenSensitivityLevels.Internal, 2),
                Field("vin", "fleet.units.vin", "Número de Serie (VIN)", "VIN (17 chars)", "string", true, "REQUIRED;LEN=17", ScreenSensitivityLevels.Internal, 3),
                Field("policyNumber", "fleet.units.policyNumber", "No. Póliza Seguro", "Insurance Policy", "string", false, null, ScreenSensitivityLevels.Pii, 4)
            ],
            [
                ActionSpec("view", "fleet.units.grid", "Listar Unidades", "List Units", "VIEW", 1),
                ActionSpec("create", "fleet.units.btnCreate", "Registrar Unidad", "Register Unit", "CREATE", 2),
                ActionSpec("update", "fleet.units.btnEdit", "Editar Unidad", "Edit Unit", "UPDATE", 3)
            ],
            [
                Rule("FLEET_UNIT_VIN", "Validación VIN 17 Caracteres", "17-Char VIN Validation",
                    "El número de serie VIN es obligatorio y único por unidad motriz activa en la empresa.",
                    "The 17-character VIN is mandatory and unique per active powered unit.",
                    "El VIN debe tener exactamente 17 caracteres alfanuméricos.")
            ]),

        CreateManifest(122, "FLEET", "Fleet.TrailerBrowser", "/fleet/trailers",
            "Remolques & Cajas", "Trailers & Containers",
            "Controla cajas secas, refrigeradas, plataformas y dollies con sus inspecciones físico-mecánicas.",
            "Controls dry vans, reefers, flatbeds, and dollies along with physical-mechanical inspections.",
            "FLEET_MASTER_VIEW", ScreenSensitivityLevels.Internal,
            [
                Field("trailerCode", "fleet.trailers.code", "No. Remolque", "Trailer Code", "string", true, "REQUIRED", ScreenSensitivityLevels.Public, 1),
                Field("trailerType", "fleet.trailers.type", "Configuración Vehicular", "Trailer Configuration", "enum", true, "REQUIRED", ScreenSensitivityLevels.Public, 2),
                Field("reeferSetpoint", "fleet.trailers.setpoint", "Temperatura Setpoint (°C)", "Temperature Setpoint", "decimal", false, null, ScreenSensitivityLevels.Internal, 3)
            ],
            [
                ActionSpec("view", "fleet.trailers.grid", "Consultar Remolques", "View Trailers", "VIEW", 1),
                ActionSpec("create", "fleet.trailers.btnCreate", "Registrar Remolque", "Register Trailer", "CREATE", 2)
            ],
            [
                Rule("FLEET_TRL_REEFER", "Monitoreo Cadena Fría", "Cold Chain Monitoring",
                    "Todo remolque refrigerado requiere definir temperatura objetivo antes de asignarse a carga perecedera.",
                    "Reefer trailers require a valid temperature setpoint before assignment to perishable freight.",
                    "Falta definir la temperatura objetivo del equipo refrigerado.")
            ]),

        CreateManifest(123, "FLEET", "Fleet.RouteBrowser", "/fleet/routes",
            "Rutas Operativas & Casetas", "Operational Routes & Tolls",
            "Administra rutas origen-destino, kilómetros autorizados, casetas IAVE y rendimiento esperado.",
            "Manages origin-destination routes, authorized kilometers, IAVE toll booths, and fuel benchmarks.",
            "FLEET_MASTER_VIEW", ScreenSensitivityLevels.Internal,
            [
                Field("routeCode", "fleet.routes.code", "Clave de Ruta", "Route Code", "string", true, "REQUIRED", ScreenSensitivityLevels.Public, 1),
                Field("originCity", "fleet.routes.origin", "Origen", "Origin", "string", true, "REQUIRED", ScreenSensitivityLevels.Public, 2),
                Field("destinationCity", "fleet.routes.destination", "Destino", "Destination", "string", true, "REQUIRED", ScreenSensitivityLevels.Public, 3),
                Field("authorizedKm", "fleet.routes.km", "Kilómetros Autorizados", "Authorized Km", "decimal", true, "MIN>0", ScreenSensitivityLevels.Internal, 4)
            ],
            [
                ActionSpec("view", "fleet.routes.grid", "Listar Rutas", "List Routes", "VIEW", 1),
                ActionSpec("create", "fleet.routes.btnCreate", "Crear Ruta", "Create Route", "CREATE", 2)
            ],
            [
                Rule("FLEET_ROUTE_KM", "Kilometraje Positivo Obligatorio", "Positive Distance Rule",
                    "Los kilómetros autorizados y peajes deben ser mayores a cero para calcular liquidación y costos.",
                    "Authorized distance must be positive to compute driver settlements and route costing.",
                    "El kilometraje autorizado debe ser mayor a cero.")
            ]),

        CreateManifest(211, "WORKSHOP", "Workshop.WorkOrderBrowser", "/workshop/work-orders",
            "Órdenes Preventivas y Correctivas", "Preventive & Corrective Work Orders",
            "Controla órdenes de servicio en taller, refacciones consumidas, mano de obra y liberación de unidad.",
            "Controls workshop maintenance orders, parts consumption, labor hours, and unit release.",
            "WORKSHOP_WO_VIEW", ScreenSensitivityLevels.Internal,
            [
                Field("workOrderFolio", "workshop.wo.folio", "Folio OT", "Work Order Folio", "string", true, "REQUIRED", ScreenSensitivityLevels.Public, 1),
                Field("unitId", "workshop.wo.unitId", "Unidad en Taller", "Workshop Unit", "lookup", true, "REQUIRED", ScreenSensitivityLevels.Internal, 2),
                Field("maintenanceType", "workshop.wo.type", "Tipo Mantenimiento", "Maintenance Type", "enum", true, "PREVENTIVE|CORRECTIVE", ScreenSensitivityLevels.Public, 3),
                Field("odometerKm", "workshop.wo.odometer", "Odómetro Actual", "Current Odometer", "number", true, "MIN>=0", ScreenSensitivityLevels.Internal, 4)
            ],
            [
                ActionSpec("view", "workshop.wo.grid", "Consultar OT", "View Work Orders", "VIEW", 1),
                ActionSpec("create", "workshop.wo.btnCreate", "Abrir Orden de Trabajo", "Open Work Order", "CREATE", 2),
                ActionSpec("close", "workshop.wo.btnClose", "Cerrar y Liberar Unidad", "Close & Release Unit", "EXECUTE", 3)
            ],
            [
                Rule("WO_ODOMETER_CHECK", "Coherencia de Odómetro", "Odometer Consistency",
                    "En una orden de mantenimiento en taller, el sistema bloquea el registro si el odómetro capturado es menor al último kilometraje histórico validado de la unidad.",
                    "On a workshop maintenance order, saving is blocked if the odometer reading is lower than the unit's last validated reading.",
                    "El odómetro ingresado es menor al último kilometraje registrado.")
            ]),

        CreateManifest(221, "WORKSHOP", "Workshop.PurchaseOrderBrowser", "/workshop/purchase-orders",
            "Órdenes de Compra de Refacciones", "Parts Purchase Orders",
            "Gestiona requisiciones, cotizaciones aprobadas, órdenes de compra a proveedores y entradas de almacén.",
            "Manages requisitions, approved quotes, vendor purchase orders, and warehouse receipts.",
            "WORKSHOP_INV_VIEW", ScreenSensitivityLevels.Internal,
            [
                Field("poFolio", "workshop.po.folio", "Folio OC", "PO Folio", "string", true, "REQUIRED", ScreenSensitivityLevels.Public, 1),
                Field("vendorId", "workshop.po.vendorId", "Proveedor", "Vendor", "lookup", true, "REQUIRED", ScreenSensitivityLevels.Internal, 2),
                Field("totalAmount", "workshop.po.total", "Importe Total", "Total Amount", "decimal", true, "MIN>0", ScreenSensitivityLevels.Internal, 3)
            ],
            [
                ActionSpec("view", "workshop.po.grid", "Consultar Compras", "View Purchase Orders", "VIEW", 1),
                ActionSpec("create", "workshop.po.btnCreate", "Generar Orden de Compra", "Create Purchase Order", "CREATE", 2),
                ActionSpec("approve", "workshop.po.btnApprove", "Autorizar Compra", "Approve Order", "EXECUTE", 3)
            ],
            [
                Rule("PO_APPROVAL_THRESH", "Autorización Escalonada de Compras", "Tiered PO Approval",
                    "Toda orden de compra requiere validación financiera previa antes de emitirse al proveedor.",
                    "Purchase orders require financial authorization before vendor issuance.",
                    "La orden excede el límite sin autorización ejecutiva.")
            ]),

        CreateManifest(222, "WORKSHOP", "Workshop.TireAssetBrowser", "/workshop/tires",
            "Ciclo de Vida de Llantas", "Tire Lifecycle Management",
            "Rastrea números de serie DOT/RFID, renovados, profundidad de piso y montaje por posición vehicular.",
            "Tracks DOT/RFID serials, retreads, tread depth, and wheel position mounting across fleet assets.",
            "WORKSHOP_INV_VIEW", ScreenSensitivityLevels.Internal,
            [
                Field("serialNumber", "workshop.tires.serial", "Serie / RFID Llanta", "Tire Serial / RFID", "string", true, "REQUIRED;UNIQUE", ScreenSensitivityLevels.Public, 1),
                Field("treadDepthMm", "workshop.tires.depth", "Profundidad (mm)", "Tread Depth (mm)", "decimal", true, "MIN>=0", ScreenSensitivityLevels.Internal, 2),
                Field("wheelPosition", "workshop.tires.position", "Posición Eje", "Axle Position", "string", false, null, ScreenSensitivityLevels.Internal, 3)
            ],
            [
                ActionSpec("view", "workshop.tires.grid", "Consultar Inventario", "View Tire Inventory", "VIEW", 1),
                ActionSpec("mount", "workshop.tires.btnMount", "Montar / Rotar Llanta", "Mount / Rotate Tire", "EXECUTE", 2)
            ],
            [
                Rule("TIRE_MIN_TREAD", "Profundidad Mínima Segura", "Minimum Safe Tread",
                    "Llantas con profundidad inferior a 3.0 mm en eje direccional deben enviarse a retiro o renovado.",
                    "Steer-axle tires below 3.0 mm tread depth must be pulled for retread or disposal.",
                    "La llanta no cumple profundidad mínima reglamentaria para montaje direccional.")
            ]),

        CreateManifest(311, "BILLING", "Billing.CfdiInvoiceBrowser", "/billing/invoices",
            "Facturas de Flete & Carta Porte 3.1", "Freight Invoices & Carta Porte 3.1",
            "Emisión, validación fiscal SAT CFDI 4.0 con Complemento Carta Porte 3.1 y timbrado ante PAC.",
            "SAT CFDI 4.0 freight invoicing with Carta Porte 3.1 supplement validation and PAC stamping.",
            "BILLING_VIEW", ScreenSensitivityLevels.Pii,
            [
                Field("customerRfc", "billing.cfdi.rfc", "RFC Receptor", "Customer RFC", "string", true, "REQUIRED;SAT_RFC", ScreenSensitivityLevels.Pii, 1),
                Field("cfdiUse", "billing.cfdi.uso", "Uso CFDI", "CFDI Usage", "enum", true, "REQUIRED", ScreenSensitivityLevels.Internal, 2),
                Field("fiscalRegime", "billing.cfdi.regimen", "Régimen Fiscal", "Tax Regime", "enum", true, "REQUIRED", ScreenSensitivityLevels.Internal, 3),
                Field("postalCode", "billing.cfdi.cp", "Código Postal Fiscal", "Tax Postal Code", "string", true, "LEN=5", ScreenSensitivityLevels.Pii, 4),
                Field("subtotal", "billing.cfdi.subtotal", "Subtotal Gravado", "Taxable Subtotal", "decimal", true, "MIN>0", ScreenSensitivityLevels.Internal, 5),
                Field("csdPassphrase", "billing.cfdi.csdSecret", "Clave Llave Privada CSD", "CSD Private Key Passphrase", "password", false, null, ScreenSensitivityLevels.Restricted, 6)
            ],
            [
                ActionSpec("view", "billing.cfdi.grid", "Consultar Facturas", "View Invoices", "VIEW", 1),
                ActionSpec("create", "billing.cfdi.btnCreate", "Nueva Factura CFDI", "New CFDI Invoice", "CREATE", 2),
                ActionSpec("stamp", "billing.cfdi.btnStamp", "Timbrar CFDI 4.0", "Stamp CFDI 4.0", "EXECUTE", 3)
            ],
            [
                Rule("SAT_CFDI_40_MATCH", "Coincidencia RFC, Razón Social y CP SAT", "SAT RFC & Postal Match",
                    "En CFDI 4.0 el RFC, nombre fiscal, régimen y código postal del receptor deben coincidir con la constancia SAT.",
                    "CFDI 4.0 requires exact match of customer RFC, legal name, tax regime, and postal code.",
                    "CFDI40147: El código postal o régimen fiscal no coincide con el padrón del receptor.")
            ]),

        CreateManifest(312, "BILLING", "Billing.PaymentComplementBrowser", "/billing/payment-complements",
            "Complementos de Pago REP 2.0", "Payment Complements REP 2.0",
            "Genera y timbra recibos electrónicos de pago (CFDI Tipo P) vinculados a depósitos bancarios.",
            "Generates and stamps electronic payment receipts (CFDI Type P) linked to bank deposits.",
            "BILLING_VIEW", ScreenSensitivityLevels.Pii,
            [
                Field("paymentDate", "billing.rep.paymentDate", "Fecha de Pago", "Payment Date", "date", true, "REQUIRED", ScreenSensitivityLevels.Internal, 1),
                Field("paymentForm", "billing.rep.paymentForm", "Forma de Pago SAT", "SAT Payment Form", "enum", true, "REQUIRED", ScreenSensitivityLevels.Internal, 2),
                Field("paidAmount", "billing.rep.amount", "Monto Pagado", "Paid Amount", "decimal", true, "MIN>0", ScreenSensitivityLevels.Internal, 3),
                Field("payerRfc", "billing.rep.payerRfc", "RFC Ordenante", "Payer RFC", "string", false, "SAT_RFC", ScreenSensitivityLevels.Pii, 4)
            ],
            [
                ActionSpec("view", "billing.rep.grid", "Consultar REP", "View Payment Complements", "VIEW", 1),
                ActionSpec("stamp", "billing.rep.btnStamp", "Timbrar REP 2.0", "Stamp REP 2.0", "EXECUTE", 2)
            ],
            [
                Rule("REP_BALANCE_CHECK", "Aplicación Exacta sobre Saldo Insoluto", "Unpaid Balance Validation",
                    "El importe aplicado en el REP 2.0 no puede exceder el saldo insoluto vigente de la factura PPD.",
                    "REP 2.0 applied payment cannot exceed the invoice's remaining unpaid balance.",
                    "El monto excede el saldo pendiente del documento relacionado.")
            ]),

        CreateManifest(313, "BILLING", "Billing.CreditNoteBrowser", "/billing/credit-notes",
            "Notas de Crédito & Ajustes", "Credit Notes & Adjustments",
            "Administra CFDI de egresos por descuentos, devoluciones o bonificaciones fiscales vinculadas.",
            "Manages outbound credit memo CFDIs for discounts, returns, and invoice adjustments.",
            "BILLING_VIEW", ScreenSensitivityLevels.Pii,
            [
                Field("relatedUuid", "billing.nc.uuid", "UUID Factura Origen", "Source Invoice UUID", "string", true, "REQUIRED;UUID", ScreenSensitivityLevels.Internal, 1),
                Field("relationType", "billing.nc.relationType", "Tipo Relación SAT", "SAT Relation Type", "enum", true, "01|03", ScreenSensitivityLevels.Internal, 2),
                Field("creditAmount", "billing.nc.amount", "Monto Nota de Crédito", "Credit Amount", "decimal", true, "MIN>0", ScreenSensitivityLevels.Internal, 3)
            ],
            [
                ActionSpec("view", "billing.nc.grid", "Consultar Notas", "View Credit Notes", "VIEW", 1),
                ActionSpec("create", "billing.nc.btnCreate", "Emitir Nota de Crédito", "Issue Credit Note", "CREATE", 2)
            ],
            [
                Rule("NC_UUID_LINK", "UUID Relacionado Obligatorio", "Mandatory Related UUID",
                    "Toda nota de crédito tipo Egreso debe referenciar el UUID timbrado de la factura afectada.",
                    "Every credit note must reference the stamped UUID of the underlying invoice.",
                    "Debe especificar el UUID del CFDI relacionado.")
            ]),

        CreateManifest(411, "FUEL", "Fuel.BulkStorageTankBrowser", "/fuel/tanks",
            "Tanques de Almacenamiento en Patio", "Yard Bulk Fuel Storage Tanks",
            "Control volumétrico de tanques de diésel en patio, recepciones de pipa y conciliación de inventario.",
            "Volumetric control of yard diesel tanks, tanker deliveries, and inventory reconciliation.",
            "FUEL_VIEW", ScreenSensitivityLevels.Internal,
            [
                Field("tankCode", "fuel.tanks.code", "Identificador Tanque", "Tank Code", "string", true, "REQUIRED", ScreenSensitivityLevels.Public, 1),
                Field("currentLiters", "fuel.tanks.liters", "Litros en Existencia", "Current Liters", "decimal", true, "MIN>=0", ScreenSensitivityLevels.Internal, 2),
                Field("capacityLiters", "fuel.tanks.capacity", "Capacidad Máxima (L)", "Max Capacity (L)", "decimal", true, "MIN>0", ScreenSensitivityLevels.Internal, 3)
            ],
            [
                ActionSpec("view", "fuel.tanks.grid", "Consultar Tanques", "View Tanks", "VIEW", 1),
                ActionSpec("receive", "fuel.tanks.btnReceive", "Registrar Carga de Pipa", "Record Tanker Delivery", "EXECUTE", 2)
            ],
            [
                Rule("FUEL_TANK_CAP", "Límite Físico de Capacidad", "Physical Tank Capacity Limit",
                    "La recepción volumétrica no puede superar la capacidad operativa disponible del tanque.",
                    "Fuel intake cannot exceed available physical storage capacity.",
                    "Los litros ingresados superan la capacidad disponible del tanque.")
            ]),

        CreateManifest(412, "FUEL", "Fuel.FuelDispatchBrowser", "/fuel/dispatch",
            "Despacho & Dispensarios", "Fuel Dispatch & Dispensers",
            "Registra cargas de diésel a unidades en patio o estación externa, vales y cálculo de rendimiento km/L.",
            "Records yard or external diesel fueling, vouchers, and km/L fuel efficiency metrics.",
            "FUEL_VIEW", ScreenSensitivityLevels.Internal,
            [
                Field("unitId", "fuel.dispatch.unitId", "Unidad Cargada", "Fueled Unit", "lookup", true, "REQUIRED", ScreenSensitivityLevels.Internal, 1),
                Field("liters", "fuel.dispatch.liters", "Litros Despachados", "Dispensed Liters", "decimal", true, "MIN>0", ScreenSensitivityLevels.Internal, 2),
                Field("odometer", "fuel.dispatch.odometer", "Odómetro al Despacho", "Odometer at Fueling", "number", true, "MIN>0", ScreenSensitivityLevels.Internal, 3)
            ],
            [
                ActionSpec("view", "fuel.dispatch.grid", "Consultar Despachos", "View Fueling", "VIEW", 1),
                ActionSpec("create", "fuel.dispatch.btnCreate", "Registrar Carga", "Record Fueling", "CREATE", 2)
            ],
            [
                Rule("FUEL_REND_ANOMALY", "Alerta de Rendimiento Fuera de Rango", "Fuel Yield Anomaly Check",
                    "Cargas con diferencia mayor a 15% respecto al estándar de ruta quedan marcadas para auditoría.",
                    "Fuelings deviating over 15% from route benchmark are flagged for audit.",
                    "Rendimiento fuera de tolerancia normativa de ruta.")
            ])
    ];
}
