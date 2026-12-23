import React from 'react';
import type { useWarehousePartsForms } from './useWarehousePartsForms';
import type { useWarehousePartsOperations } from './useWarehousePartsOperations';
import { WarehousePartsCatalogAndRequisitionModals } from './WarehousePartsCatalogAndRequisitionModals';
import { WarehousePartsOperationalModals } from './WarehousePartsOperationalModals';

interface WarehousePartsModalsProps {
  forms: ReturnType<typeof useWarehousePartsForms>;
  ops: ReturnType<typeof useWarehousePartsOperations>;
}

export const WarehousePartsModals: React.FC<WarehousePartsModalsProps> = ({ forms, ops }) => {
  return (
    <>
      <WarehousePartsCatalogAndRequisitionModals forms={forms} ops={ops} />
      <WarehousePartsOperationalModals forms={forms} ops={ops} />
    </>
  );
};
