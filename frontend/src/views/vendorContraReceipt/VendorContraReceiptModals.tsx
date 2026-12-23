import React from 'react';
import { VendorContraReceiptState } from './useVendorContraReceiptState';
import { VendorContraReceiptOperations } from './useVendorContraReceiptOperations';
import { VendorContraReceiptFormModals } from './VendorContraReceiptFormModals';
import { VendorContraReceiptTaxAndBatchModals } from './VendorContraReceiptTaxAndBatchModals';

interface VendorContraReceiptModalsProps {
  state: VendorContraReceiptState;
  operations: VendorContraReceiptOperations;
}

export const VendorContraReceiptModals: React.FC<VendorContraReceiptModalsProps> = ({
  state,
  operations,
}) => {
  return (
    <>
      <VendorContraReceiptFormModals state={state} operations={operations} />
      <VendorContraReceiptTaxAndBatchModals state={state} operations={operations} />
    </>
  );
};
