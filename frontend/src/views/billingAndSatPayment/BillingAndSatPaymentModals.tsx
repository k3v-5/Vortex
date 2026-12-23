import { BillingSatNoteConceptModals } from './BillingSatNoteConceptModals';
import { BillingSatPolicyCancelModals } from './BillingSatPolicyCancelModals';
import type { useBillingAndSatPaymentOperations } from './useBillingAndSatPaymentOperations';

interface BillingAndSatPaymentModalsProps {
  ops: ReturnType<typeof useBillingAndSatPaymentOperations>;
}

export const BillingAndSatPaymentModals: React.FC<BillingAndSatPaymentModalsProps> = ({ ops }) => {
  return (
    <>
      <BillingSatNoteConceptModals ops={ops} />
      <BillingSatPolicyCancelModals ops={ops} />
    </>
  );
};
