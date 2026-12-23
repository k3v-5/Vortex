import { useDealerTransitOperations } from './useDealerTransitOperations';
import { usePricingAgreementOperations } from './usePricingAgreementOperations';

export function useDealerNetworkOperations(
  selectedCompanyId: number,
  loadData: () => Promise<void>,
  setError?: (err: string | null) => void
) {
  const transitOps = useDealerTransitOperations(selectedCompanyId, loadData, setError);
  const pricingOps = usePricingAgreementOperations(selectedCompanyId, loadData, setError);

  return {
    ...transitOps,
    ...pricingOps,
  };
}

export { useDealerTransitOperations, usePricingAgreementOperations };
