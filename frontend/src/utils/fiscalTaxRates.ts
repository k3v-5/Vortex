import { fetchWithAuth, getActiveCompanyId } from '../api/baseClient';

export interface FiscalTaxRates {
  ivaRate: number;
  freightRetentionRate: number;
  resicoRetentionRate: number;
  loadedFromServer: boolean;
}

interface TaxCatalogApiItem {
  taxDirection?: number;
  satTaxCode?: string;
  factorType?: string;
  percentage?: number;
  rateOrFee?: string;
  status?: string;
  taxKey?: string;
  longName?: string;
}

// Single fallback source aligned with Mexico SAT LIVA / LISR statutory rates when company catalog has not loaded yet.
const SAT_LIVA_BASELINE: Readonly<FiscalTaxRates> = Object.freeze({
  ivaRate: 0.16,
  freightRetentionRate: 0.04,
  resicoRetentionRate: 0.0125,
  loadedFromServer: false,
});

const ratesCache = new Map<number, FiscalTaxRates>();
const inFlightLoads = new Map<number, Promise<FiscalTaxRates>>();

function resolveCompanyKey(companyId?: number): number {
  const candidate = companyId && companyId > 0 ? companyId : getActiveCompanyId();
  return candidate && candidate > 0 ? candidate : 0;
}

function normalizeRateValue(raw?: number | string | null): number | null {
  if (raw === null || raw === undefined) return null;
  const parsed = typeof raw === 'number' ? raw : Number(String(raw).trim());
  if (!Number.isFinite(parsed) || parsed < 0) return null;
  return parsed > 1 ? parsed / 100 : parsed;
}

function parseTaxCatalogRates(items: TaxCatalogApiItem[]): FiscalTaxRates {
  let ivaRate = SAT_LIVA_BASELINE.ivaRate;
  let freightRetentionRate = SAT_LIVA_BASELINE.freightRetentionRate;
  let resicoRetentionRate = SAT_LIVA_BASELINE.resicoRetentionRate;
  let foundIva = false;
  let foundRet = false;
  let foundResico = false;

  for (const item of items) {
    const status = (item.status || '').toUpperCase();
    if (status === 'ELIMINADO' || status === 'INACTIVO') continue;

    const satCode = (item.satTaxCode || '').trim();
    const factor = (item.factorType || '').trim().toLowerCase();
    if (factor === 'exento') continue;

    const rate = normalizeRateValue(item.percentage ?? item.rateOrFee);
    if (rate === null || rate <= 0) continue;

    const label = `${item.taxKey || ''} ${item.longName || ''}`.toUpperCase();
    if (satCode === '001' && item.taxDirection === 2 && !foundResico && (label.includes('RESICO') || Math.abs(rate - 0.0125) < 0.0005)) {
      resicoRetentionRate = rate;
      foundResico = true;
      continue;
    }
    if (satCode !== '002') continue;

    if (item.taxDirection === 1 && !foundIva && (label.includes('16') || label.includes('IVA') || rate >= 0.08)) {
      ivaRate = rate;
      foundIva = true;
    } else if (item.taxDirection === 2 && !foundRet && (label.includes('FLETE') || label.includes('4') || rate <= 0.06)) {
      freightRetentionRate = rate;
      foundRet = true;
    }
  }

  return {
    ivaRate,
    freightRetentionRate,
    resicoRetentionRate,
    loadedFromServer: true,
  };
}

export function getCachedFiscalTaxRates(companyId?: number): FiscalTaxRates {
  const key = resolveCompanyKey(companyId);
  return ratesCache.get(key) ?? SAT_LIVA_BASELINE;
}

export async function loadFiscalTaxRates(companyId?: number): Promise<FiscalTaxRates> {
  const key = resolveCompanyKey(companyId);
  const cached = ratesCache.get(key);
  if (cached?.loadedFromServer) return cached;

  const existing = inFlightLoads.get(key);
  if (existing) return existing;

  const query = key > 0 ? `?companyId=${key}` : '';
  const promise = (async () => {
    try {
      const response = await fetchWithAuth(`/accounting/taxes/legacy${query}`);
      if (!response.ok) return SAT_LIVA_BASELINE;
      const data: unknown = await response.json();
      const items = Array.isArray(data) ? (data as TaxCatalogApiItem[]) : [];
      const resolved = items.length > 0 ? parseTaxCatalogRates(items) : { ...SAT_LIVA_BASELINE, loadedFromServer: true };
      ratesCache.set(key, resolved);
      return resolved;
    } catch {
      return SAT_LIVA_BASELINE;
    } finally {
      inFlightLoads.delete(key);
    }
  })();

  inFlightLoads.set(key, promise);
  return promise;
}

export function invalidateFiscalTaxRatesCache(companyId?: number): void {
  if (companyId !== undefined) {
    ratesCache.delete(resolveCompanyKey(companyId));
    return;
  }
  ratesCache.clear();
}

export function roundCurrency(value: number): number {
  return Math.round(value * 100) / 100;
}

export function computeVatAmount(subtotal: number, ivaRate?: number): number {
  const rate = ivaRate ?? getCachedFiscalTaxRates().ivaRate;
  return roundCurrency(subtotal * rate);
}

export function computeFreightRetentionAmount(subtotal: number, retentionRate?: number): number {
  const rate = retentionRate ?? getCachedFiscalTaxRates().freightRetentionRate;
  return roundCurrency(subtotal * rate);
}

export function computeResicoRetentionAmount(subtotal: number, resicoRate?: number): number {
  const rate = resicoRate ?? getCachedFiscalTaxRates().resicoRetentionRate;
  return roundCurrency(subtotal * rate);
}

export function splitGrossByVat(grossAmount: number, ivaRate?: number): { subtotal: number; vat: number } {
  const rate = ivaRate ?? getCachedFiscalTaxRates().ivaRate;
  const subtotal = roundCurrency(grossAmount / (1 + rate));
  const vat = roundCurrency(grossAmount - subtotal);
  return { subtotal, vat };
}

export function splitGrossByFreightNet(
  grossAmount: number,
  ivaRate?: number,
  retentionRate?: number
): { subtotal: number; vat: number; retention: number } {
  const rates = getCachedFiscalTaxRates();
  const effectiveIva = ivaRate ?? rates.ivaRate;
  const effectiveRet = retentionRate ?? rates.freightRetentionRate;
  const netFactor = 1 + effectiveIva - effectiveRet;
  const subtotal = roundCurrency(netFactor > 0 ? grossAmount / netFactor : grossAmount);
  const vat = roundCurrency(subtotal * effectiveIva);
  const retention = roundCurrency(subtotal * effectiveRet);
  return { subtotal, vat, retention };
}
