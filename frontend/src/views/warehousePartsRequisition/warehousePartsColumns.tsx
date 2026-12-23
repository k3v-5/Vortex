import { useMemo } from 'react';
import { useVortexTheme } from '../../components/vortex';
import type { WarehouseRequisitionItem } from './types';
import {
  getPartCatalogColumns,
  getRequisitionColumns,
  getMovementColumns,
} from './warehouseCatalogAndRequisitionColumns';
import {
  getRecoveryColumns,
  getTransferColumns,
  getConsignmentColumns,
} from './warehouseOperationalColumns';

export {
  getPartCatalogColumns,
  getRequisitionColumns,
  getMovementColumns,
} from './warehouseCatalogAndRequisitionColumns';

export {
  getRecoveryColumns,
  getTransferColumns,
  getConsignmentColumns,
} from './warehouseOperationalColumns';

export interface UseWarehousePartsColumnsProps {
  handleApproveRequisition: (id: number) => void;
  setDetailModalItem: (item: { title: string; data: Record<string, any> }) => void;
}

export function useWarehousePartsColumns({
  handleApproveRequisition,
  setDetailModalItem,
}: UseWarehousePartsColumnsProps) {
  const { tokens } = useVortexTheme();

  const partCatalogColumns = useMemo(() => getPartCatalogColumns(tokens), [tokens]);

  const requisitionColumns = useMemo(
    () =>
      getRequisitionColumns(
        tokens,
        (id: number) => handleApproveRequisition(id),
        (row: WarehouseRequisitionItem) =>
          setDetailModalItem({
            title: `Requisición ${row.requisitionFolio}`,
            data: row,
          })
      ),
    [tokens, handleApproveRequisition, setDetailModalItem]
  );

  const movementColumns = useMemo(() => getMovementColumns(tokens), [tokens]);
  const recoveryColumns = useMemo(() => getRecoveryColumns(tokens), [tokens]);
  const transferColumns = useMemo(() => getTransferColumns(tokens), [tokens]);
  const consignmentColumns = useMemo(() => getConsignmentColumns(tokens), [tokens]);

  return {
    partCatalogColumns,
    requisitionColumns,
    movementColumns,
    recoveryColumns,
    transferColumns,
    consignmentColumns,
  };
}
