import { useEffect, useState } from 'react';
import {
  type FiscalTaxRates,
  getCachedFiscalTaxRates,
  loadFiscalTaxRates,
} from '../utils/fiscalTaxRates';

export function useFiscalTaxRates(companyId?: number): FiscalTaxRates {
  const [rates, setRates] = useState<FiscalTaxRates>(() => getCachedFiscalTaxRates(companyId));

  useEffect(() => {
    let active = true;
    loadFiscalTaxRates(companyId).then((loaded) => {
      if (active) setRates(loaded);
    });
    return () => {
      active = false;
    };
  }, [companyId]);

  return rates;
}
