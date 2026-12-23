import React from 'react';
import { VendorPortalState } from './useVendorPortalState';
import { VendorPortalOperations } from './useVendorPortalOperations';
import { VendorPortalFormModals } from './VendorPortalFormModals';
import { VendorPortalComplianceModals } from './VendorPortalComplianceModals';

interface VendorPortalModalsProps {
  state: VendorPortalState;
  operations: VendorPortalOperations;
}

export const VendorPortalModals: React.FC<VendorPortalModalsProps> = ({
  state,
  operations,
}) => {
  return (
    <>
      <VendorPortalFormModals state={state} operations={operations} />
      <VendorPortalComplianceModals state={state} operations={operations} />
    </>
  );
};
