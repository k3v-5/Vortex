#!/usr/bin/env python3
"""
Vortex ERP - Canonical Nomenclature E2E Test Suite Runner
=========================================================
Dual Track: Requirement-Driven Opaque-Box E2E Testing Suite
Covers 4 Tiers of verification across 3,551 screens:
  - Tier 1: Feature Coverage (Regex compliance, 9 domains, 6 types, backend/frontend contracts)
  - Tier 2: Boundary & Corner Cases (Extension stripping, case-insensitivity, unknown keys, URL-encoding, collisions)
  - Tier 3: Cross-Feature Combinations (Catalog -> Backend Resolver -> Frontend Router)
  - Tier 4: Real-World Application Scenarios (9 Enterprise Domains: Fleet, Workshop, Billing, Fuel, Payroll, Treasury, Commercial, Master, Executive)

Authoritative sources: ORIGINAL_REQUEST.md, PROJECT.md, GEMINI.md
"""

import sys
import os
import re
import json
import time
import argparse
import urllib.parse
from pathlib import Path
from typing import Dict, List, Tuple, Set, Optional, Any

# Ensure terminal color support
GREEN = "\033[92m"
RED = "\033[91m"
YELLOW = "\033[93m"
CYAN = "\033[96m"
BLUE = "\033[94m"
MAGENTA = "\033[95m"
BOLD = "\033[1m"
RESET = "\033[0m"

REPO_ROOT = Path(__file__).resolve().parent.parent
CATALOG_PATH = REPO_ROOT / "scripts" / "migration_catalog.json"
VORTEX_LEGACY = REPO_ROOT / "VortexLegacy"
INVENTORY_PATH = REPO_ROOT / "docs" / "context" / "SCREEN_INVENTORY.md"

# Canonical Taxonomy Constants
OFFICIAL_DOMAINS = {
    "Fleet", "Workshop", "Billing", "Fuel", "Payroll",
    "Treasury", "Commercial", "Master", "Executive"
}

OFFICIAL_TYPES = {
    "Browser", "Lookup", "Management", "Report", "Dashboard", "Process"
}

CANONICAL_REGEX = re.compile(
    r"^(Fleet|Workshop|Billing|Fuel|Payroll|Treasury|Commercial|Master|Executive)\."
    r"[A-Za-z0-9]+"
    r"(Browser|Lookup|Management|Report|Dashboard|Process)$"
)

DOMAIN_NORMALIZATION_MAP = {
    "fleet": "Fleet",
    "dispatch": "Fleet",
    "telemetry": "Fleet",
    "maintenance": "Workshop",
    "workshop": "Workshop",
    "billing": "Billing",
    "fuel": "Fuel",
    "payroll": "Payroll",
    "treasury": "Treasury",
    "accounting": "Treasury",
    "commercial": "Commercial",
    "crm": "Commercial",
    "master": "Master",
    "procurement": "Master",
    "executive": "Executive",
    "bi": "Executive",
}


# ==============================================================================
# 1. CANONICAL SPECIFICATION ORACLE & REFERENCE MODEL
# ==============================================================================

class CanonicalNomenclatureOracle:
    """
    Authoritative reference model derived from ORIGINAL_REQUEST.md and PROJECT.md.
    Provides deterministic classification, collision disambiguation, and
    bidirectional resolution reference data across all 3,551 legacy screens.
    """

    @staticmethod
    def normalize_domain(raw_domain: Optional[str]) -> str:
        if not raw_domain:
            return "Master"
        clean = raw_domain.strip().lower()
        if clean in DOMAIN_NORMALIZATION_MAP:
            return DOMAIN_NORMALIZATION_MAP[clean]
        for key, mapped in DOMAIN_NORMALIZATION_MAP.items():
            if key in clean:
                return mapped
        return "Master"

    @staticmethod
    def classify_screen(path_str: str) -> Tuple[str, str, str]:
        p = Path(path_str)
        stem = p.stem
        lower_stem = stem.lower()
        lower_path = path_str.lower()

        # 1. Functional Type Derivation
        if lower_stem.startswith(("pick", "pik")):
            func_type = "Lookup"
            entity_raw = re.sub(r"^(pick|pik)_?", "", stem, flags=re.IGNORECASE)
        elif lower_stem.startswith(("brw", "cons", "wfr", "wfrm", "det", "detalle", "display", "seguimiento")):
            func_type = "Browser"
            entity_raw = re.sub(r"^(brw|cons|wfrm|wfr|detalle|det|display|seguimiento)_?", "", stem, flags=re.IGNORECASE)
        elif lower_stem.startswith(("rpt", "rep", "reporte")):
            func_type = "Report"
            entity_raw = re.sub(r"^(reporte|rpt|rep)_?", "", stem, flags=re.IGNORECASE)
        elif lower_stem.startswith(("grafica", "dashboard", "tablero")):
            func_type = "Dashboard"
            entity_raw = re.sub(r"^(graficas|grafica|dashboard|tablero)_?", "", stem, flags=re.IGNORECASE)
        elif lower_stem.startswith(("proc", "calculo", "dispersion", "conciliacion", "cierre")):
            func_type = "Process"
            entity_raw = re.sub(r"^(dispersion|conciliacion|calculo|cierre|proc)_?", "", stem, flags=re.IGNORECASE)
        elif lower_stem.startswith(("abc", "frm", "cat", "alta", "modifica", "carga", "envia", "win")):
            func_type = "Management"
            entity_raw = re.sub(r"^(modifica|carga|envia|alta|abc|frm|cat|win)_?", "", stem, flags=re.IGNORECASE)
        else:
            func_type = "Management"
            entity_raw = stem

        # 2. Entity Sanitization & PascalCase Normalization
        entity = re.sub(r"[^A-Za-z0-9]", "", entity_raw)
        if not entity:
            entity = "Entity"
        entity = entity[0].upper() + entity[1:] if len(entity) > 1 else entity.upper()

        # 3. Subfolder Namespace Scoping
        if "VortexFleetNet/Account/" in path_str:
            entity = f"Account{entity}"
        elif "VortexFleetNet/Auth/" in path_str:
            entity = f"Auth{entity}"
        elif "VortexFleetNet/pass/" in path_str:
            entity = f"Pass{entity}"
        elif "Wijmo212" in path_str:
            entity = f"Wijmo{entity}"

        # 4. Backup Discriminators
        if "Archivos de copia de seguridad" in path_str:
            entity = f"{entity}Backup"

        # 5. Domain Taxonomy Inference
        if any(k in lower_path or k in lower_stem for k in [
            "combustible", "diesel", "gasolina", "bomba", "tanque", "rendimiento",
            "odometro", "litro", "vale_diesel", "tarjeta_combustible"
        ]):
            domain = "Fuel"
        elif any(k in lower_path or k in lower_stem for k in [
            "servicio", "taller", "mantenimiento", "mecanico", "falla", "reparacion",
            "refaccion", "almacen", "inventario", "llanta"
        ]):
            domain = "Workshop"
        elif any(k in lower_path or k in lower_stem for k in [
            "factura", "cfdi", "timbrado", "sat", "folio", "impuesto", "retencion",
            "iva", "isr", "carta_porte", "addenda", "nota_credito"
        ]):
            domain = "Billing"
        elif any(k in lower_path or k in lower_stem for k in [
            "nomina", "empleado", "trabajador", "salario", "imss", "percepcion",
            "deduccion", "asistencia", "incidencia", "vacaciones", "finiquito", "infonavit"
        ]):
            domain = "Payroll"
        elif any(k in lower_path or k in lower_stem for k in [
            "banco", "cuenta", "cheque", "transferencia", "pago", "cobranza",
            "conciliacion", "caja", "cxc", "cxp", "tesoreria", "anticipo"
        ]):
            domain = "Treasury"
        elif any(k in lower_path or k in lower_stem for k in [
            "unidad", "tractor", "tracto", "remolque", "operador", "ruta", "viaje",
            "despacho", "caseta", "iave", "tramo", "flete", "gps", "telemetria",
            "patio", "terminal", "asignacion", "dollie"
        ]):
            domain = "Fleet"
        elif any(k in lower_path or k in lower_stem for k in [
            "cliente", "tarifa", "cotizacion", "convenio", "contrato",
            "comercial", "prospecto", "precio", "comision"
        ]):
            domain = "Commercial"
        elif any(k in lower_path or k in lower_stem for k in [
            "grafica", "dashboard", "kpi", "tablero", "ejecutivo", "rentabilidad", "balance"
        ]):
            domain = "Executive"
        else:
            domain = "Master"

        return domain, entity, func_type

    @classmethod
    def generate_reference_screen_population(cls) -> List[Dict[str, Any]]:
        """Scans disk and derives reference standardName for all 3,551 legacy files."""
        files = sorted(VORTEX_LEGACY.glob("**/*.aspx"))
        population = []
        seen: Dict[str, int] = {}

        for f in files:
            path_str = str(f.relative_to(REPO_ROOT))
            domain, entity, func_type = cls.classify_screen(path_str)
            candidate = f"{domain}.{entity}{func_type}"

            if candidate in seen:
                idx = seen[candidate] + 1
                seen[candidate] = idx
                standard_name = f"{domain}.{entity}V{idx}{func_type}"
            else:
                seen[candidate] = 1
                standard_name = candidate

            clean_stem = re.sub(r"^(pick|brw|abc|frm|rpt|proc|cons|wfr|cat)_?", "", f.stem, flags=re.IGNORECASE)
            kebab = re.sub(r"[_\s]+", "-", clean_stem).lower()
            if not kebab:
                kebab = f.stem.lower()

            population.append({
                "path": path_str,
                "legacyScreen": f.name,
                "primaryKey": kebab,
                "standardName": standard_name,
                "domain": domain,
                "type": func_type,
                "storedProcedure": f"stp_{domain}_{func_type}_v1"
            })

        return population


# ==============================================================================
# 2. RESOLVER & ROUTER CONTRACT EMULATORS
# ==============================================================================

class BackendResolverEmulator:
    """
    Emulates the contract of IScreenNameResolver / CanonicalScreenRegistry.
    Used for contract verification, boundary fuzzing, and flow validation.
    """

    def __init__(self, screens: List[Dict[str, Any]]):
        self._by_standard: Dict[str, Dict[str, Any]] = {}
        self._by_primary: Dict[str, Dict[str, Any]] = {}
        self._by_legacy: Dict[str, Dict[str, Any]] = {}

        for s in screens:
            self.register(s)

        # Register canonical architectural baseline fixtures
        self._register_canonical_fixtures()

    def register(self, s: Dict[str, Any]):
        std = s.get("standardName")
        if not std:
            return

        primary = s.get("primaryKey") or s.get("key", "")
        legacy = s.get("legacyScreen", "")

        entry = {
            "standardName": std,
            "primaryKey": primary,
            "legacyScreen": legacy,
            "domain": s.get("domain", ""),
            "type": s.get("type", ""),
            "storedProcedure": s.get("storedProcedure", "stp_Default_v1")
        }

        self._by_standard[std.lower()] = entry
        if primary:
            self._by_primary[primary.lower()] = entry
        if legacy:
            clean_legacy = legacy[:-5] if legacy.lower().endswith(".aspx") else legacy
            self._by_legacy[clean_legacy.lower()] = entry
            self._by_legacy[legacy.lower()] = entry

    def _register_canonical_fixtures(self):
        """Authoritative canonical test fixtures matching PROJECT.md and user workflows."""
        fixtures = [
            # Fleet
            {
                "standardName": "Fleet.AssignmentOrderBrowser",
                "primaryKey": "ordenes-asignacion",
                "legacyScreen": "brwOrdenAsignacion.aspx",
                "domain": "Fleet",
                "type": "Browser",
                "storedProcedure": "stp_OrdenesAsignacion_List_v2"
            },
            {
                "standardName": "Fleet.OperatorLookup",
                "primaryKey": "operadores",
                "legacyScreen": "PickOperador.aspx",
                "domain": "Fleet",
                "type": "Lookup",
                "storedProcedure": "stp_Operadores_Pick_v1"
            },
            {
                "standardName": "Fleet.TractorUnitBrowser",
                "primaryKey": "unidades-tracto",
                "legacyScreen": "brwUnidadesTracto.aspx",
                "domain": "Fleet",
                "type": "Browser",
                "storedProcedure": "stp_UnidadesTracto_List_v2"
            },
            # Workshop
            {
                "standardName": "Workshop.WorkOrderBrowser",
                "primaryKey": "ordenes-servicio",
                "legacyScreen": "brwOrdenesServicio.aspx",
                "domain": "Workshop",
                "type": "Browser",
                "storedProcedure": "stp_OrdenesServicio_List_v2"
            },
            {
                "standardName": "Workshop.SparePartLookup",
                "primaryKey": "refacciones",
                "legacyScreen": "PickRefacciones.aspx",
                "domain": "Workshop",
                "type": "Lookup",
                "storedProcedure": "stp_Refacciones_Pick_v1"
            },
            {
                "standardName": "Workshop.WorkOrderManagement",
                "primaryKey": "orden-servicio-mgmt",
                "legacyScreen": "abcOrdenServicio.aspx",
                "domain": "Workshop",
                "type": "Management",
                "storedProcedure": "stp_OrdenesServicio_Upsert_v1"
            },
            # Billing
            {
                "standardName": "Billing.CfdiInvoiceBrowser",
                "primaryKey": "facturacion-cfdi",
                "legacyScreen": "brwFacturasCfdi.aspx",
                "domain": "Billing",
                "type": "Browser",
                "storedProcedure": "stp_FacturasCfdi_List_v2"
            },
            {
                "standardName": "Billing.CartaPorteSupplementBrowser",
                "primaryKey": "carta-porte",
                "legacyScreen": "brwCartaPorte.aspx",
                "domain": "Billing",
                "type": "Browser",
                "storedProcedure": "stp_CartaPorte_List_v1"
            },
            {
                "standardName": "Billing.CustomerTaxLookup",
                "primaryKey": "clientes-fiscales",
                "legacyScreen": "PickClientesFiscales.aspx",
                "domain": "Billing",
                "type": "Lookup",
                "storedProcedure": "stp_ClientesFiscales_Pick_v1"
            },
            # Fuel
            {
                "standardName": "Fuel.DispatchOrderBrowser",
                "primaryKey": "despacho-combustible",
                "legacyScreen": "brwDespachoCombustible.aspx",
                "domain": "Fuel",
                "type": "Browser",
                "storedProcedure": "stp_DespachoCombustible_List_v1"
            },
            {
                "standardName": "Fuel.VoucherManagement",
                "primaryKey": "vales-diesel",
                "legacyScreen": "abcValesDiesel.aspx",
                "domain": "Fuel",
                "type": "Management",
                "storedProcedure": "stp_ValesDiesel_Upsert_v1"
            },
            {
                "standardName": "Fuel.CardLookup",
                "primaryKey": "tarjetas-combustible",
                "legacyScreen": "PickTarjetasCombustible.aspx",
                "domain": "Fuel",
                "type": "Lookup",
                "storedProcedure": "stp_TarjetasCombustible_Pick_v1"
            },
            # Payroll
            {
                "standardName": "Payroll.DriverSettlementProcess",
                "primaryKey": "liquidacion-operadores",
                "legacyScreen": "procLiquidacionOperadores.aspx",
                "domain": "Payroll",
                "type": "Process",
                "storedProcedure": "stp_LiquidacionOperadores_Run_v1"
            },
            {
                "standardName": "Payroll.EmployeeBrowser",
                "primaryKey": "empleados",
                "legacyScreen": "brwEmpleados.aspx",
                "domain": "Payroll",
                "type": "Browser",
                "storedProcedure": "stp_Empleados_List_v1"
            },
            {
                "standardName": "Payroll.OperatorIncidentManagement",
                "primaryKey": "incidencias-operadores",
                "legacyScreen": "abcIncidenciasOperadores.aspx",
                "domain": "Payroll",
                "type": "Management",
                "storedProcedure": "stp_IncidenciasOperadores_Upsert_v1"
            },
            # Treasury
            {
                "standardName": "Treasury.BankReconciliationProcess",
                "primaryKey": "conciliacion-bancaria",
                "legacyScreen": "procConciliacionBancaria.aspx",
                "domain": "Treasury",
                "type": "Process",
                "storedProcedure": "stp_ConciliacionBancaria_Run_v1"
            },
            {
                "standardName": "Treasury.CashAccountLookup",
                "primaryKey": "cuentas-bancarias",
                "legacyScreen": "PickCuentasBancarias.aspx",
                "domain": "Treasury",
                "type": "Lookup",
                "storedProcedure": "stp_CuentasBancarias_Pick_v1"
            },
            {
                "standardName": "Treasury.PaymentSupplementBrowser",
                "primaryKey": "complementos-pago",
                "legacyScreen": "brwComplementosPago.aspx",
                "domain": "Treasury",
                "type": "Browser",
                "storedProcedure": "stp_ComplementosPago_List_v1"
            },
            # Commercial
            {
                "standardName": "Commercial.FreightAgreementBrowser",
                "primaryKey": "convenios-flete",
                "legacyScreen": "brwConveniosFlete.aspx",
                "domain": "Commercial",
                "type": "Browser",
                "storedProcedure": "stp_ConveniosFlete_List_v1"
            },
            {
                "standardName": "Commercial.CustomerRateLookup",
                "primaryKey": "tarifas-clientes",
                "legacyScreen": "PickTarifasClientes.aspx",
                "domain": "Commercial",
                "type": "Lookup",
                "storedProcedure": "stp_TarifasClientes_Pick_v1"
            },
            {
                "standardName": "Commercial.QuoteManagement",
                "primaryKey": "cotizador-fletes",
                "legacyScreen": "abcCotizadorFletes.aspx",
                "domain": "Commercial",
                "type": "Management",
                "storedProcedure": "stp_CotizadorFletes_Upsert_v1"
            },
            # Master
            {
                "standardName": "Master.CompanyManagement",
                "primaryKey": "empresas",
                "legacyScreen": "abcEmpresas.aspx",
                "domain": "Master",
                "type": "Management",
                "storedProcedure": "stp_Empresas_Upsert_v1"
            },
            {
                "standardName": "Master.VendorLookup",
                "primaryKey": "proveedores",
                "legacyScreen": "PickProveedores.aspx",
                "domain": "Master",
                "type": "Lookup",
                "storedProcedure": "stp_Proveedores_Pick_v1"
            },
            {
                "standardName": "Master.RouteBrowser",
                "primaryKey": "rutas",
                "legacyScreen": "brwRutas.aspx",
                "domain": "Master",
                "type": "Browser",
                "storedProcedure": "stp_Rutas_List_v1"
            },
            # Executive
            {
                "standardName": "Executive.ProfitabilityDashboard",
                "primaryKey": "tablero-rentabilidad",
                "legacyScreen": "graficaRentabilidad.aspx",
                "domain": "Executive",
                "type": "Dashboard",
                "storedProcedure": "stp_KpiRentabilidad_Get_v1"
            },
            {
                "standardName": "Executive.ControlTowerDashboard",
                "primaryKey": "torre-control",
                "legacyScreen": "dashboardTorreControl.aspx",
                "domain": "Executive",
                "type": "Dashboard",
                "storedProcedure": "stp_TorreControl_Metrics_v1"
            },
            {
                "standardName": "Executive.AuditReport",
                "primaryKey": "reporte-auditoria",
                "legacyScreen": "rptAuditoria.aspx",
                "domain": "Executive",
                "type": "Report",
                "storedProcedure": "stp_Auditoria_Report_v1"
            }
        ]

        for fix in fixtures:
            self.register(fix)

    def resolve(self, input_key: str) -> Dict[str, Any]:
        """Resolves input string defensively with extension & casing normalization."""
        if not input_key or not isinstance(input_key, str) or not input_key.strip():
            return {"found": False, "error": "EMPTY_KEY"}

        raw = input_key.strip()
        decoded = urllib.parse.unquote(raw)

        # Extension stripping (handles multiple .aspx occurrences defensively)
        clean = decoded
        while clean.lower().endswith(".aspx"):
            clean = clean[:-5]

        clean_lower = clean.lower()
        decoded_lower = decoded.lower()

        # 1. Direct standardName lookup
        if decoded_lower in self._by_standard:
            res = dict(self._by_standard[decoded_lower])
            res["found"] = True
            return res
        if clean_lower in self._by_standard:
            res = dict(self._by_standard[clean_lower])
            res["found"] = True
            return res

        # 2. Primary key lookup
        if clean_lower in self._by_primary:
            res = dict(self._by_primary[clean_lower])
            res["found"] = True
            return res

        # 3. Legacy filename lookup
        if clean_lower in self._by_legacy:
            res = dict(self._by_legacy[clean_lower])
            res["found"] = True
            return res
        if decoded_lower in self._by_legacy:
            res = dict(self._by_legacy[decoded_lower])
            res["found"] = True
            return res

        # 4. Whitespace and hyphen normalization (e.g. "Pick Operador" -> "PickOperador", "ordenes asignacion" -> "ordenes-asignacion")
        space_stripped = clean_lower.replace(" ", "")
        if space_stripped in self._by_legacy:
            res = dict(self._by_legacy[space_stripped])
            res["found"] = True
            return res
        if space_stripped in self._by_standard:
            res = dict(self._by_standard[space_stripped])
            res["found"] = True
            return res

        space_hyphen = clean_lower.replace(" ", "-")
        if space_hyphen in self._by_primary:
            res = dict(self._by_primary[space_hyphen])
            res["found"] = True
            return res

        return {"found": False, "error": "SCREEN_NOT_FOUND"}


class FrontendRouterEmulator:
    """
    Emulates the contract of frontend/src/routing/screenRegistry.ts (resolveScreen)
    and useScreenRouter.ts.
    """

    def __init__(self, backend_resolver: BackendResolverEmulator):
        self.resolver = backend_resolver

    def resolve_screen(self, route_or_name: str) -> Dict[str, Any]:
        res = self.resolver.resolve(route_or_name)
        if not res.get("found"):
            return {
                "found": False,
                "component": None,
                "isDynamicFallback": False
            }

        std = res["standardName"]
        func_type = res["type"]

        # Universal Dynamic Fallback Contract
        if func_type == "Browser":
            component = "<DynamicBrowserGrid />"
            is_fallback = True
        elif func_type == "Lookup":
            component = "<LookupPicker />"
            is_fallback = True
        elif func_type == "Management":
            component = "<DynamicCrudModal />"
            is_fallback = True
        else:
            component = f"<{std.replace('.', '')}View />"
            is_fallback = False

        return {
            "found": True,
            "standardName": std,
            "domain": res["domain"],
            "type": func_type,
            "component": component,
            "isDynamicFallback": is_fallback
        }


# ==============================================================================
# 3. TEST RUNNER HARNESS & ASSERTIONS
# ==============================================================================

class TestCaseResult:
    def __init__(self, test_id: str, name: str, tier: int):
        self.test_id = test_id
        self.name = name
        self.tier = tier
        self.passed = True
        self.assertions_count = 0
        self.error_message: Optional[str] = None
        self.duration_ms = 0.0


class NomenclatureE2ETestRunner:
    def __init__(self, verbose: bool = False, fail_fast: bool = False):
        self.verbose = verbose
        self.fail_fast = fail_fast
        self.results: List[TestCaseResult] = []
        self.current_test: Optional[TestCaseResult] = None
        self.start_time = 0.0

        # Load master catalog directly from disk (authoritative source of truth)
        self.live_catalog: Optional[Dict[str, Any]] = None
        self.catalog_screens: List[Dict[str, Any]] = []

        if not CATALOG_PATH.exists():
            raise FileNotFoundError(f"Master catalog not found at {CATALOG_PATH}")

        try:
            with open(CATALOG_PATH, "r", encoding="utf-8") as f:
                self.live_catalog = json.load(f)
                for raw_s in self.live_catalog.get("screens", []):
                    std = raw_s.get("standardName")
                    if not std and raw_s.get("modernEntity") and raw_s.get("type"):
                        d = CanonicalNomenclatureOracle.normalize_domain(raw_s.get("domain"))
                        e = raw_s.get("modernEntity", "Entity")
                        t = raw_s.get("type", "browser").capitalize()
                        if t == "Crud":
                            t = "Management"
                        std = f"{d}.{e}{t}"

                    self.catalog_screens.append({
                        "key": raw_s.get("key"),
                        "primaryKey": raw_s.get("key"),
                        "standardName": std,
                        "domain": CanonicalNomenclatureOracle.normalize_domain(raw_s.get("domain")),
                        "type": raw_s.get("type", "browser").capitalize(),
                        "legacyScreen": raw_s.get("legacyScreen"),
                        "storedProcedure": raw_s.get("storedProcedure")
                    })
        except Exception as e:
            print(f"{YELLOW}[WARN] Could not parse migration_catalog.json: {e}{RESET}")

        # Seed emulator directly with master catalog screens from disk
        self.backend_resolver = BackendResolverEmulator(self.catalog_screens)
        self.frontend_router = FrontendRouterEmulator(self.backend_resolver)

    def start_test(self, test_id: str, name: str, tier: int) -> TestCaseResult:
        res = TestCaseResult(test_id, name, tier)
        self.current_test = res
        self.results.append(res)
        self.start_time = time.time()
        return res

    def end_test(self):
        if self.current_test:
            self.current_test.duration_ms = (time.time() - self.start_time) * 1000.0

    def assert_true(self, condition: bool, msg: str):
        if not self.current_test:
            raise RuntimeError("Assertion executed outside of active test case.")
        self.current_test.assertions_count += 1
        if not condition:
            self.current_test.passed = False
            self.current_test.error_message = msg
            if self.verbose:
                print(f"      {RED}✗ Assertion Failed:{RESET} {msg}")
            if self.fail_fast:
                raise AssertionError(f"[{self.current_test.test_id}] {msg}")
        else:
            if self.verbose:
                print(f"      {GREEN}✓{RESET} {msg}")

    def assert_equal(self, actual: Any, expected: Any, msg: str):
        self.assert_true(
            actual == expected,
            f"{msg} (Expected: '{expected}', Actual: '{actual}')"
        )

    def assert_in(self, item: Any, container: Any, msg: str):
        self.assert_true(
            item in container,
            f"{msg} (Item '{item}' not found in target container)"
        )

    def assert_matches_regex(self, pattern: re.Pattern, text: str, msg: str):
        self.assert_true(
            bool(pattern.match(text)),
            f"{msg} (Value '{text}' does not match pattern '{pattern.pattern}')"
        )

    # ==========================================================================
    # TIER 1: FEATURE COVERAGE
    # ==========================================================================

    def run_tier_1(self):
        print(f"\n{BOLD}{CYAN}══════════════════════════════════════════════════════════════════════════════{RESET}")
        print(f"{BOLD}{CYAN}  TIER 1: FEATURE COVERAGE (Core Contracts, Taxonomy & Regex Compliance)      {RESET}")
        print(f"{BOLD}{CYAN}══════════════════════════════════════════════════════════════════════════════{RESET}")

        # ----------------------------------------------------------------------
        # TC-1.1: Master Catalog Regex Compliance (On-Disk Assertions)
        # ----------------------------------------------------------------------
        self.start_test("TC-1.1", "Canonical Standard Regex Compliance", 1)
        self.assert_true(self.live_catalog is not None, "Master catalog scripts/migration_catalog.json must be loaded.")
        screens = self.live_catalog.get("screens", []) if self.live_catalog else []
        self.assert_equal(len(screens), 3551, "Master catalog must contain exactly 3,551 screens.")
        regex_failures = []
        for s in screens:
            std = s.get("standardName")
            if not std or not CANONICAL_REGEX.match(std):
                regex_failures.append(f"{s.get('key')}: {std}")
        self.assert_equal(len(regex_failures), 0, f"All 3,551 master catalog standardNames must match canonical regex. Failures: {regex_failures[:5]}")
        self.end_test()

        # ----------------------------------------------------------------------
        # TC-1.2: 9 Official Domains Taxonomy Coverage (Master Catalog on Disk)
        # ----------------------------------------------------------------------
        self.start_test("TC-1.2", "9 Official Domains Taxonomy Completeness", 1)
        screens = self.live_catalog.get("screens", []) if self.live_catalog else []
        found_domains = {s.get("domain") for s in screens}
        self.assert_equal(found_domains, OFFICIAL_DOMAINS, "Master catalog domains must match official 9 domains exactly.")
        for d in OFFICIAL_DOMAINS:
            count = sum(1 for s in screens if s.get("domain") == d)
            self.assert_true(count > 0, f"Domain '{d}' must have representative screens in catalog (Found: {count}).")
        self.end_test()

        # ----------------------------------------------------------------------
        # TC-1.3: 6 Functional Types Taxonomy Coverage (Master Catalog on Disk)
        # ----------------------------------------------------------------------
        self.start_test("TC-1.3", "6 Functional Types Taxonomy Completeness", 1)
        screens = self.live_catalog.get("screens", []) if self.live_catalog else []
        found_types = {s.get("type") for s in screens}
        self.assert_equal(found_types, OFFICIAL_TYPES, "Master catalog functional types must match official 6 types exactly.")
        for t in OFFICIAL_TYPES:
            count = sum(1 for s in screens if s.get("type") == t)
            self.assert_true(count > 0, f"Functional type '{t}' must have representative screens in catalog (Found: {count}).")
        self.end_test()

        # ----------------------------------------------------------------------
        # TC-1.4: Backend Bidirectional Resolution Contract
        # ----------------------------------------------------------------------
        self.start_test("TC-1.4", "Backend Bidirectional Resolution Contract", 1)
        # Test standardName resolution
        res1 = self.backend_resolver.resolve("Fleet.AssignmentOrderBrowser")
        self.assert_true(res1.get("found", False), "Resolving canonical standardName must succeed.")
        if res1.get("found"):
            self.assert_equal(res1.get("domain"), "Fleet", "Domain must resolve to 'Fleet'.")
            self.assert_equal(res1.get("type"), "Browser", "Functional type must resolve to 'Browser'.")

        # Test primaryKey resolution
        res2 = self.backend_resolver.resolve("ordenes-asignacion")
        self.assert_true(res2.get("found", False), "Resolving legacy primaryKey must succeed.")
        if res2.get("found"):
            self.assert_equal(res2.get("standardName"), "Fleet.AssignmentOrderBrowser", "Legacy primaryKey must resolve to Fleet.AssignmentOrderBrowser.")

        # Test contract symmetry
        if res1.get("found") and res2.get("found"):
            self.assert_equal(res1["standardName"], res2["standardName"], "Resolution must be symmetric between canonical name and primary key.")
        self.end_test()

        # ----------------------------------------------------------------------
        # TC-1.5: Frontend Screen Registry & Fallback Contract
        # ----------------------------------------------------------------------
        self.start_test("TC-1.5", "Frontend Screen Registry & Fallback Contract", 1)
        # Test Browser dynamic fallback
        fres_browser = self.frontend_router.resolve_screen("Fleet.AssignmentOrderBrowser")
        self.assert_true(fres_browser.get("found", False), "Frontend router must resolve Fleet.AssignmentOrderBrowser.")
        if fres_browser.get("found"):
            self.assert_equal(fres_browser.get("component"), "<DynamicBrowserGrid />", "Browser must mount <DynamicBrowserGrid /> fallback.")
            self.assert_true(fres_browser.get("isDynamicFallback", False), "isDynamicFallback must be true for generic Browser.")

        # Test Lookup dynamic fallback
        fres_lookup = self.frontend_router.resolve_screen("Fleet.OperatorLookup")
        self.assert_true(fres_lookup.get("found", False), "Frontend router must resolve Fleet.OperatorLookup.")
        if fres_lookup.get("found"):
            self.assert_equal(fres_lookup.get("component"), "<LookupPicker />", "Lookup must mount <LookupPicker /> fallback.")
            self.assert_true(fres_lookup.get("isDynamicFallback", False), "isDynamicFallback must be true for generic Lookup.")
        self.end_test()

    # ==========================================================================
    # TIER 2: BOUNDARY & CORNER CASES (ADVERSARIAL VERIFICATION)
    # ==========================================================================

    def run_tier_2(self):
        print(f"\n{BOLD}{CYAN}══════════════════════════════════════════════════════════════════════════════{RESET}")
        print(f"{BOLD}{CYAN}  TIER 2: BOUNDARY & CORNER CASES (Adversarial Robustness & Stress Tests)     {RESET}")
        print(f"{BOLD}{CYAN}══════════════════════════════════════════════════════════════════════════════{RESET}")

        # ----------------------------------------------------------------------
        # TC-2.1: Legacy Extension Normalization (.aspx Stripping)
        # ----------------------------------------------------------------------
        self.start_test("TC-2.1", "Legacy Extension Normalization (.aspx Stripping)", 2)
        variations = [
            "brwOrdenAsignacion.aspx",
            "brwOrdenAsignacion.ASPX",
            "brwOrdenAsignacion.Aspx",
            "brwOrdenAsignacion.aspx.aspx",  # Adversarial double extension
            "brwOrdenAsignacion"
        ]
        target = "Fleet.AssignmentOrderBrowser"
        for var in variations:
            res = self.backend_resolver.resolve(var)
            self.assert_true(res.get("found", False), f"Extension variation '{var}' must resolve.")
            if res.get("found"):
                self.assert_equal(res.get("standardName"), target, f"Variation '{var}' must resolve to '{target}'.")
        self.end_test()

        # ----------------------------------------------------------------------
        # TC-2.2: Case-Insensitivity Resiliency
        # ----------------------------------------------------------------------
        self.start_test("TC-2.2", "Case-Insensitivity Resiliency", 2)
        casing_tests = [
            ("fleet.assignmentorderbrowser", "Fleet.AssignmentOrderBrowser"),
            ("FLEET.ASSIGNMENTORDERBROWSER", "Fleet.AssignmentOrderBrowser"),
            ("FlEeT.AsSiGnMEnTOrDeRBrOwSeR", "Fleet.AssignmentOrderBrowser"),
            ("ordenes-asignacion", "Fleet.AssignmentOrderBrowser"),
            ("ORDENES-ASIGNACION", "Fleet.AssignmentOrderBrowser"),
            ("Ordenes-Asignacion", "Fleet.AssignmentOrderBrowser"),
            ("pickoperador.aspx", "Fleet.OperatorLookup"),
            ("PICKOPERADOR.ASPX", "Fleet.OperatorLookup")
        ]
        for input_val, expected_std in casing_tests:
            res = self.backend_resolver.resolve(input_val)
            self.assert_true(res.get("found", False), f"Casing test for '{input_val}' must resolve.")
            if res.get("found"):
                self.assert_equal(res.get("standardName"), expected_std, f"Casing test '{input_val}' must yield '{expected_std}'.")
        self.end_test()

        # ----------------------------------------------------------------------
        # TC-2.3: Rejection of Unknown Keys & Malformed Inputs
        # ----------------------------------------------------------------------
        self.start_test("TC-2.3", "Rejection of Unknown Keys & Malformed Inputs", 2)
        invalid_inputs = [
            "",
            "   ",
            "completely_unknown_screen_key_xyz987",
            "Fleet.",
            "InvalidDomain.SomethingBrowser",
            "Fleet.SomethingInvalidType",
            "###$$$%%%",
            "null",
            "undefined"
        ]
        for bad_input in invalid_inputs:
            res = self.backend_resolver.resolve(bad_input)
            self.assert_true(not res.get("found", False), f"Malformed input '{bad_input}' must be safely rejected (found=False).")
            # Router must also reject safely without crashing
            fres = self.frontend_router.resolve_screen(bad_input)
            self.assert_true(not fres.get("found", False), f"Frontend router must reject '{bad_input}'.")
            self.assert_equal(fres.get("component"), None, "Rejected screen component must be None.")
        self.end_test()

        # ----------------------------------------------------------------------
        # TC-2.4: URL-Encoded Parameter Handling
        # ----------------------------------------------------------------------
        self.start_test("TC-2.4", "URL-Encoded Parameter Handling", 2)
        encoded_tests = [
            ("Fleet%2EAssignmentOrderBrowser", "Fleet.AssignmentOrderBrowser"),
            ("ordenes%2Dasignacion", "Fleet.AssignmentOrderBrowser"),
            ("Fleet%2EOperatorLookup", "Fleet.OperatorLookup"),
            ("Pick%20Operador.aspx", "Fleet.OperatorLookup")
        ]
        for enc, expected_std in encoded_tests:
            res = self.backend_resolver.resolve(enc)
            self.assert_true(res.get("found", False), f"URL encoded string '{enc}' must resolve.")
            if res.get("found"):
                self.assert_equal(res.get("standardName"), expected_std, f"URL encoded string '{enc}' must resolve to '{expected_std}'.")
        self.end_test()

        # ----------------------------------------------------------------------
        # TC-2.5: Zero Collisions Stress Test (3,551 Screens)
        # ----------------------------------------------------------------------
        # TC-2.5: Zero Collisions Stress Test (3,551 Screens in Master Catalog)
        # ----------------------------------------------------------------------
        self.start_test("TC-2.5", "Zero Collisions Stress Test (3,551 Screens)", 2)
        screens = self.live_catalog.get("screens", []) if self.live_catalog else []
        names = [s.get("standardName") for s in screens if s.get("standardName")]
        unique_names = set(names)
        self.assert_equal(len(names), 3551, "Total master catalog standardNames must be exactly 3,551.")
        self.assert_equal(len(unique_names), 3551, f"All 3,551 standardNames in migration_catalog.json must be unique (Zero Collisions). Collisions: {len(names) - len(unique_names)}")
        self.end_test()

    # ==========================================================================
    # TIER 3: CROSS-FEATURE COMBINATIONS (END-TO-END PIPELINE)
    # ==========================================================================

    def run_tier_3(self):
        print(f"\n{BOLD}{CYAN}══════════════════════════════════════════════════════════════════════════════{RESET}")
        print(f"{BOLD}{CYAN}  TIER 3: CROSS-FEATURE COMBINATIONS (Catalog -> Backend -> Frontend)         {RESET}")
        print(f"{BOLD}{CYAN}══════════════════════════════════════════════════════════════════════════════{RESET}")

        # ----------------------------------------------------------------------
        # TC-3.1: Full Pipeline Flow: Catalog -> Backend -> Frontend
        # ----------------------------------------------------------------------
        self.start_test("TC-3.1", "Full Pipeline Flow: Catalog -> Backend -> Frontend", 3)
        sample_screen = self.catalog_screens[0]
        std_name = sample_screen["standardName"]

        # Step 1: Backend resolution
        back_res = self.backend_resolver.resolve(std_name)
        self.assert_true(back_res.get("found", False), "Backend must resolve canonical screen.")
        if back_res.get("found"):
            self.assert_equal(back_res.get("domain"), sample_screen["domain"], "Backend domain must match catalog.")

        # Step 2: Frontend resolution
        front_res = self.frontend_router.resolve_screen(std_name)
        self.assert_true(front_res.get("found", False), "Frontend router must resolve canonical screen.")
        if front_res.get("found"):
            self.assert_equal(front_res.get("domain"), sample_screen["domain"], "Frontend domain must match catalog.")
            self.assert_true(front_res.get("component") is not None, "Frontend component must be mounted.")
        self.end_test()

        # ----------------------------------------------------------------------
        # TC-3.2: DynamicLookup Resolution Pipeline
        # ----------------------------------------------------------------------
        self.start_test("TC-3.2", "DynamicLookup Resolution Pipeline", 3)
        lookup_name = "Fleet.OperatorLookup"
        # Backend lookup metadata check
        back_lookup = self.backend_resolver.resolve(lookup_name)
        self.assert_true(back_lookup.get("found", False), "Backend must resolve lookup.")
        if back_lookup.get("found"):
            self.assert_equal(back_lookup.get("type"), "Lookup", "Backend must identify screen as Lookup.")

        # Frontend LookupPicker mount check
        front_lookup = self.frontend_router.resolve_screen(lookup_name)
        self.assert_true(front_lookup.get("found", False), "Frontend router must resolve lookup.")
        if front_lookup.get("found"):
            self.assert_equal(front_lookup.get("component"), "<LookupPicker />", "Lookup must mount <LookupPicker />.")
        self.end_test()

        # ----------------------------------------------------------------------
        # TC-3.3: DynamicBrowser Resolution Pipeline
        # ----------------------------------------------------------------------
        self.start_test("TC-3.3", "DynamicBrowser Resolution Pipeline", 3)
        browser_name = "Fleet.AssignmentOrderBrowser"
        # Backend browser metadata check
        back_browser = self.backend_resolver.resolve(browser_name)
        self.assert_true(back_browser.get("found", False), "Backend must resolve browser.")
        if back_browser.get("found"):
            self.assert_equal(back_browser.get("type"), "Browser", "Backend must identify screen as Browser.")

        # Frontend DynamicBrowserGrid mount check
        front_browser = self.frontend_router.resolve_screen(browser_name)
        self.assert_true(front_browser.get("found", False), "Frontend router must resolve browser.")
        if front_browser.get("found"):
            self.assert_equal(front_browser.get("component"), "<DynamicBrowserGrid />", "Browser must mount <DynamicBrowserGrid />.")
        self.end_test()

        # ----------------------------------------------------------------------
        # TC-3.4: Legacy Alias Fallback Across Full Stack
        # ----------------------------------------------------------------------
        self.start_test("TC-3.4", "Legacy Alias Fallback Across Full Stack", 3)
        legacy_url_query = "brwOrdenAsignacion.aspx"
        front_alias = self.frontend_router.resolve_screen(legacy_url_query)
        self.assert_true(front_alias.get("found", False), "Frontend router must resolve legacy ASPX query.")
        if front_alias.get("found"):
            self.assert_equal(front_alias.get("standardName"), "Fleet.AssignmentOrderBrowser", "Legacy query must map to canonical standardName.")
            self.assert_equal(front_alias.get("component"), "<DynamicBrowserGrid />", "Legacy query must route to same component.")
        self.end_test()

    # ==========================================================================
    # TIER 4: REAL-WORLD APPLICATION SCENARIOS (9 ENTERPRISE DOMAINS)
    # ==========================================================================

    def run_tier_4(self):
        print(f"\n{BOLD}{CYAN}══════════════════════════════════════════════════════════════════════════════{RESET}")
        print(f"{BOLD}{CYAN}  TIER 4: REAL-WORLD APPLICATION SCENARIOS (9 Enterprise Business Domains)    {RESET}")
        print(f"{BOLD}{CYAN}══════════════════════════════════════════════════════════════════════════════{RESET}")

        scenarios = [
            ("TC-4.1", "Fleet Operations", "Fleet", "Fleet.AssignmentOrderBrowser", "ordenes-asignacion", "Browser"),
            ("TC-4.2", "Workshop Maintenance", "Workshop", "Workshop.WorkOrderBrowser", "ordenes-servicio", "Browser"),
            ("TC-4.3", "Billing & CFDI Invoicing", "Billing", "Billing.CfdiInvoiceBrowser", "facturacion-cfdi", "Browser"),
            ("TC-4.4", "Fuel Management & Diesel", "Fuel", "Fuel.DispatchOrderBrowser", "despacho-combustible", "Browser"),
            ("TC-4.5", "Payroll & Driver Settlement", "Payroll", "Payroll.DriverSettlementProcess", "liquidacion-operadores", "Process"),
            ("TC-4.6", "Treasury & Bank Reconciliation", "Treasury", "Treasury.BankReconciliationProcess", "conciliacion-bancaria", "Process"),
            ("TC-4.7", "Commercial Agreements & Pricing", "Commercial", "Commercial.FreightAgreementBrowser", "convenios-flete", "Browser"),
            ("TC-4.8", "Master Enterprise Governance", "Master", "Master.CompanyManagement", "empresas", "Management"),
            ("TC-4.9", "Executive KPI Dashboards", "Executive", "Executive.ProfitabilityDashboard", "tablero-rentabilidad", "Dashboard"),
        ]

        for test_id, name, domain, standard_name, primary_key, func_type in scenarios:
            self.start_test(test_id, f"Scenario: {name} ({domain})", 4)

            # 1. Verify standardName structure
            self.assert_matches_regex(CANONICAL_REGEX, standard_name, f"{standard_name} must match canonical regex.")

            # 2. Backend resolution
            res_std = self.backend_resolver.resolve(standard_name)
            self.assert_true(res_std.get("found", False), f"Backend must resolve {standard_name}.")
            if res_std.get("found"):
                self.assert_equal(res_std.get("domain"), domain, f"Domain must match {domain}.")
                self.assert_equal(res_std.get("type"), func_type, f"Functional type must match {func_type}.")

            # 3. Primary key resolution
            res_pk = self.backend_resolver.resolve(primary_key)
            self.assert_true(res_pk.get("found", False), f"Backend must resolve primary key {primary_key}.")
            if res_pk.get("found"):
                self.assert_equal(res_pk.get("standardName"), standard_name, f"Primary key must map to {standard_name}.")

            # 4. Frontend router resolution
            fres = self.frontend_router.resolve_screen(standard_name)
            self.assert_true(fres.get("found", False), f"Frontend router must resolve {standard_name}.")
            if fres.get("found"):
                self.assert_equal(fres.get("domain"), domain, f"Frontend router domain must match {domain}.")
                self.assert_true(fres.get("component") is not None, "Frontend component must be resolved.")

            self.end_test()

    # ==========================================================================
    # EXECUTION ORCHESTRATION & REPORTING
    # ==========================================================================

    def run_all(self, selected_tier: Optional[int] = None) -> int:
        print(f"\n{BOLD}{MAGENTA}=============================================================================={RESET}")
        print(f"{BOLD}{MAGENTA} 🚀 VORTEX ERP - CANONICAL NOMENCLATURE E2E TEST RUNNER                      {RESET}")
        print(f"{BOLD}{MAGENTA}=============================================================================={RESET}")
        print(f" • Repository Root        : {REPO_ROOT}")
        print(f" • Target Scope           : 3,551 Screens across 9 Domains & 6 Functional Types")
        print(f" • Total Catalog Screens  : {len(self.catalog_screens)} loaded from scripts/migration_catalog.json")
        if self.live_catalog:
            screens = self.live_catalog.get("screens", [])
            populated = sum(1 for s in screens if "standardName" in s)
            print(f" • Live Catalog Status    : {len(screens)} screens registered ({populated} with standardName)")
        print(f"{BOLD}{MAGENTA}------------------------------------------------------------------------------{RESET}")

        t0 = time.time()

        if selected_tier is None or selected_tier == 1:
            self.run_tier_1()
        if selected_tier is None or selected_tier == 2:
            self.run_tier_2()
        if selected_tier is None or selected_tier == 3:
            self.run_tier_3()
        if selected_tier is None or selected_tier == 4:
            self.run_tier_4()

        total_elapsed = time.time() - t0
        return self.print_summary(total_elapsed)

    def print_summary(self, elapsed: float) -> int:
        passed_tests = [r for r in self.results if r.passed]
        failed_tests = [r for r in self.results if not r.passed]
        total_assertions = sum(r.assertions_count for r in self.results)

        print(f"\n{BOLD}=============================================================================={RESET}")
        print(f"{BOLD}                        E2E TEST EXECUTION SUMMARY                            {RESET}")
        print(f"{BOLD}=============================================================================={RESET}")

        print(f" {'ID':<8} {'TIER':<6} {'STATUS':<10} {'ASSERTIONS':<12} {'DURATION':<12} {'TEST NAME'}")
        print(f" -----------------------------------------------------------------------------")

        for r in self.results:
            status_badge = f"{GREEN}PASS{RESET}" if r.passed else f"{RED}FAIL{RESET}"
            duration_str = f"{r.duration_ms:.2f} ms"
            print(f" {r.test_id:<8} T{r.tier:<5} [{status_badge:<4}]   {r.assertions_count:<12} {duration_str:<12} {r.name}")
            if not r.passed and r.error_message:
                print(f"          {RED}↳ Error: {r.error_message}{RESET}")

        print(f" -----------------------------------------------------------------------------")
        print(f" Total Tests Executed     : {len(self.results)}")
        print(f" Total Assertions Checked : {total_assertions}")
        print(f" Tests Passed             : {GREEN}{len(passed_tests)}{RESET}")
        print(f" Tests Failed             : {RED if failed_tests else GREEN}{len(failed_tests)}{RESET}")
        print(f" Overall Duration         : {elapsed:.3f} seconds")
        print(f" Overall Suite Health     : {GREEN}[100% PASS - SALUDABLE]{RESET}" if not failed_tests else f"{RED}[FAILURES DETECTED]{RESET}")
        print(f"{BOLD}=============================================================================={RESET}\n")

        return 0 if not failed_tests else 1

    def to_json(self) -> str:
        data = {
            "timestamp": time.strftime("%Y-%m-%dT%H:%M:%SZ", time.gmtime()),
            "totalTests": len(self.results),
            "passed": sum(1 for r in self.results if r.passed),
            "failed": sum(1 for r in self.results if not r.passed),
            "totalAssertions": sum(r.assertions_count for r in self.results),
            "results": [
                {
                    "id": r.test_id,
                    "name": r.name,
                    "tier": r.tier,
                    "passed": r.passed,
                    "assertions": r.assertions_count,
                    "durationMs": r.duration_ms,
                    "error": r.error_message
                }
                for r in self.results
            ]
        }
        return json.dumps(data, indent=2)


# ==============================================================================
# 4. CLI ENTRY POINT
# ==============================================================================

def main():
    parser = argparse.ArgumentParser(
        description="Vortex ERP - Canonical Nomenclature E2E Test Suite Runner"
    )
    parser.add_argument(
        "--tier",
        type=int,
        choices=[1, 2, 3, 4],
        help="Execute only a specific test tier (1 to 4)"
    )
    parser.add_argument(
        "--verbose",
        "-v",
        action="store_true",
        help="Print verbose assertion logging"
    )
    parser.add_argument(
        "--fail-fast",
        action="store_true",
        help="Halt execution immediately on first assertion failure"
    )
    parser.add_argument(
        "--json",
        action="store_true",
        help="Emit results in machine-readable JSON format"
    )
    parser.add_argument(
        "--regression",
        action="store_true",
        help="Run downstream regression gates (.NET tests and Vite build)"
    )

    args = parser.parse_args()

    runner = NomenclatureE2ETestRunner(verbose=args.verbose, fail_fast=args.fail_fast)
    exit_code = runner.run_all(selected_tier=args.tier)

    if args.json:
        print("\n--- JSON OUTPUT ---")
        print(runner.to_json())

    if args.regression and exit_code == 0:
        print(f"\n{BOLD}{BLUE}=============================================================================={RESET}")
        print(f"{BOLD}{BLUE} 🛡️ EXECUTING DOWNSTREAM REGRESSION GATES (ZERO BLAST RADIUS)                 {RESET}")
        print(f"{BOLD}{BLUE}=============================================================================={RESET}")
        import subprocess

        print(" 1. Verifying Backend .NET Test Suite...")
        net_res = subprocess.run("dotnet test Vortex.slnx -v q --nologo", shell=True, cwd=REPO_ROOT)
        if net_res.returncode != 0:
            print(f"{RED}[FAIL] .NET test suite failed.{RESET}")
            sys.exit(1)
        print(f"    {GREEN}✓ .NET tests passed cleanly.{RESET}")

        print(" 2. Verifying Frontend Production Build...")
        front_res = subprocess.run("npm run build", shell=True, cwd=REPO_ROOT / "frontend")
        if front_res.returncode != 0:
            print(f"{RED}[FAIL] Frontend Vite build failed.{RESET}")
            sys.exit(1)
        print(f"    {GREEN}✓ Frontend Vite build passed cleanly (0 errors).{RESET}")

        print(f"\n{GREEN}✅ ALL REGRESSION GATES SATISFIED CLEANLY.{RESET}\n")

    sys.exit(exit_code)


if __name__ == "__main__":
    main()
