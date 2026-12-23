import { ScreenBusinessRules, getLocalizedRule } from './types';
import { DOMAIN_RULES } from './domainRulesCatalog';

export function getBusinessRulesForScreen(
  screenKey: string,
  explicitDomain?: string,
  explicitTitle?: string,
  language: 'es' | 'en' = 'es'
): ScreenBusinessRules {
  const cleanKey = (screenKey || '').trim().toLowerCase();

  // 1. Direct screen-specific mappings
  if (
    cleanKey.includes('assignment') ||
    cleanKey.includes('asignacion') ||
    cleanKey.includes('fleet') ||
    cleanKey.includes('dispatch') ||
    cleanKey.includes('trip-logistics') ||
    cleanKey.includes('trip-tracking') ||
    cleanKey.includes('shipping-order')
  ) {
    return {
      screenKey: cleanKey || 'fleet-dispatch',
      moduleName: explicitTitle || (language === 'es' ? 'Operaciones de Despacho y Asignación de Flota' : 'Fleet Dispatch & Assignment Operations'),
      domain: language === 'es' ? 'Operaciones de Flota' : 'Fleet Operations',
      governingPolicySummary:
        language === 'es'
          ? 'Gobierna las asignaciones de vehículos, validación de licencias de operadores, inspecciones físico-mecánicas pre-viaje y aislamiento de flota multiempresa.'
          : 'Governs vehicle assignments, operator license validation, mechanical pre-trip checks, and multi-company fleet isolation.',
      rules: DOMAIN_RULES.Fleet.map((r) => getLocalizedRule(r, language)),
    };
  }

  if (
    cleanKey.includes('work-order') ||
    cleanKey.includes('orden-servicio') ||
    cleanKey.includes('mantenimiento') ||
    cleanKey.includes('workshop') ||
    cleanKey.includes('taller') ||
    cleanKey.includes('preventive')
  ) {
    return {
      screenKey: cleanKey || 'workshop-management',
      moduleName: explicitTitle || (language === 'es' ? 'Gestión de Taller y Mantenimiento' : 'Workshop & Maintenance Management'),
      domain: language === 'es' ? 'Taller y Mantenimiento' : 'Workshop & Maintenance',
      governingPolicySummary:
        language === 'es'
          ? 'Controla el flujo de órdenes de trabajo, umbrales de presupuesto ($15,000 MXN), validación de odómetro y trazabilidad de refacciones.'
          : 'Controls maintenance work order workflows, budget authorization thresholds ($15,000 MXN), odometer checks, and parts traceability.',
      rules: DOMAIN_RULES.Workshop.map((r) => getLocalizedRule(r, language)),
    };
  }

  if (
    cleanKey.includes('billing') ||
    cleanKey.includes('factura') ||
    cleanKey.includes('carta-porte') ||
    cleanKey.includes('cfdi') ||
    cleanKey.includes('invoic')
  ) {
    return {
      screenKey: cleanKey || 'billing-cfdi',
      moduleName: explicitTitle || (language === 'es' ? 'Facturación, CFDI 4.0 y Carta Porte 3.1' : 'Billing, CFDI 4.0 & Carta Porte 3.1'),
      domain: language === 'es' ? 'Facturación y Carta Porte' : 'Billing & Invoicing',
      governingPolicySummary:
        language === 'es'
          ? 'Aplica normativas mandatorias SAT CFDI 4.0, complemento Carta Porte 3.1 y precisión decimal en cálculos fiscales.'
          : 'Enforces mandatory SAT CFDI 4.0 rules, Carta Porte 3.1 digital waybill supplements, and bank decimal precision.',
      rules: DOMAIN_RULES.Billing.map((r) => getLocalizedRule(r, language)),
    };
  }

  if (
    cleanKey.includes('fuel') ||
    cleanKey.includes('diesel') ||
    cleanKey.includes('combustible')
  ) {
    return {
      screenKey: cleanKey || 'fuel-management',
      moduleName: explicitTitle || (language === 'es' ? 'Gobernanza de Consumo de Combustible y Diésel' : 'Fuel & Diesel Consumption Governance'),
      domain: language === 'es' ? 'Combustible y Diésel' : 'Fuel & Diesel',
      governingPolicySummary:
        language === 'es'
          ? 'Audita el rendimiento de diésel en ruta (km/L) con tolerancias de +/-8%, límites en tarjetas de combustible y controles volumétricos de tanques.'
          : 'Audits highway diesel yield (km/L) with +/-8% variance thresholds, fuel card limits, and bulk tank volumetric controls.',
      rules: DOMAIN_RULES.Fuel.map((r) => getLocalizedRule(r, language)),
    };
  }

  if (
    cleanKey.includes('payroll') ||
    cleanKey.includes('nomina') ||
    cleanKey.includes('employee') ||
    cleanKey.includes('trabajador') ||
    cleanKey.includes('imss')
  ) {
    return {
      screenKey: cleanKey || 'payroll-management',
      moduleName: explicitTitle || (language === 'es' ? 'Capital Humano y Nómina de Operadores' : 'Human Capital & Operator Payroll'),
      domain: language === 'es' ? 'Capital Humano y Nómina' : 'Human Resources & Payroll',
      governingPolicySummary:
        language === 'es'
          ? 'Administra topes de SBC ante el IMSS (25 UMAs), conciliación de liquidaciones de viajes y timbrado CFDI de nómina 1.2.'
          : 'Manages IMSS Base Quotation Salary caps (25 UMAs), driver trip settlement reconciliation, and CFDI payroll 1.2 stamping.',
      rules: DOMAIN_RULES.Payroll.map((r) => getLocalizedRule(r, language)),
    };
  }

  if (
    cleanKey.includes('treasury') ||
    cleanKey.includes('tesoreria') ||
    cleanKey.includes('bank') ||
    cleanKey.includes('banco') ||
    cleanKey.includes('payable') ||
    cleanKey.includes('cxp')
  ) {
    return {
      screenKey: cleanKey || 'treasury-banking',
      moduleName: explicitTitle || (language === 'es' ? 'Tesorería, Bancos y Gestión de Flujo de Efectivo' : 'Treasury, Banking & Cash Management'),
      domain: language === 'es' ? 'Tesorería y Pagos' : 'Treasury & Payments',
      governingPolicySummary:
        language === 'es'
          ? 'Aplica conciliación bancaria automatizada 1:1, validación de contra-recibos de proveedores y doble firma en transferencias > $50,000 MXN.'
          : 'Enforces 1:1 automated bank statement reconciliation, supplier contra-receipts, and dual authorization for transfers > $50,000 MXN.',
      rules: DOMAIN_RULES.Treasury.map((r) => getLocalizedRule(r, language)),
    };
  }

  if (
    cleanKey.includes('credit') ||
    cleanKey.includes('cobranza') ||
    cleanKey.includes('cxc') ||
    cleanKey.includes('pricing') ||
    cleanKey.includes('commercial') ||
    cleanKey.includes('convenio')
  ) {
    return {
      screenKey: cleanKey || 'commercial-credit',
      moduleName: explicitTitle || (language === 'es' ? 'Tarifas Comerciales y Gestión de Crédito' : 'Commercial Pricing & Credit Management'),
      domain: language === 'es' ? 'Comercial y Tarifas' : 'Commercial & Credit',
      governingPolicySummary:
        language === 'es'
          ? 'Gobierna la suspensión por morosidad (>45 días), fórmulas dinámicas de recargo por combustible e indexación tarifaria.'
          : 'Governs customer credit stops for overdue accounts (>45 days), dynamic fuel surcharge formulas, and agreed tariff schedules.',
      rules: DOMAIN_RULES.Commercial.map((r) => getLocalizedRule(r, language)),
    };
  }

  // 2. Domain-based fallback
  const domainKey = explicitDomain || 'Master';
  const matchingDomainRules = DOMAIN_RULES[domainKey] || DOMAIN_RULES.Master;

  const fallbackDomain = language === 'es'
    ? (domainKey === 'Master' ? 'Gobernanza Maestra' : domainKey === 'Executive' ? 'Dirección Ejecutiva e Indicadores' : domainKey)
    : domainKey;

  return {
    screenKey: cleanKey || 'operational-module',
    moduleName: explicitTitle || (language === 'es' ? 'Gobernanza Operativa Empresarial' : 'Enterprise Operational Governance'),
    domain: fallbackDomain,
    governingPolicySummary:
      language === 'es'
        ? 'Gobierna la seguridad operativa, separación fiscal multiempresa, validación determinista de entradas y bitácora de auditoría.'
        : 'Governs operational data security, multi-company fiscal separation, deterministic input validation, and audit logging.',
    rules: matchingDomainRules.map((r) => getLocalizedRule(r, language)),
  };
}
