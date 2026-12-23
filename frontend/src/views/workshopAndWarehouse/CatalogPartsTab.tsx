import React from 'react';
import { VortexBlockShell, VortexDataTable, useVortexI18n } from '../../components/vortex';
import type { CatalogPartProductItemDto } from './types';
import { catalogPartColumns } from './workshopAndWarehouseColumns';

interface CatalogPartsTabProps {
  catalogParts: CatalogPartProductItemDto[];
  searchTerm: string;
}

export const CatalogPartsTab: React.FC<CatalogPartsTabProps> = ({
  catalogParts,
  searchTerm,
}) => {
  const { t } = useVortexI18n();
  const filteredParts = React.useMemo(() => {
    const term = searchTerm.toLowerCase();
    return catalogParts.filter(
      (p) =>
        p.partCode.toLowerCase().includes(term) ||
        p.partName.toLowerCase().includes(term) ||
        p.brandName.toLowerCase().includes(term)
    );
  }, [catalogParts, searchTerm]);

  return (
    <VortexBlockShell title={t('Catálogo Maestro de Refacciones, SKU y Existencias de Taller')}>
      <VortexDataTable
        data={filteredParts}
        columns={catalogPartColumns}
        emptyMessage="No se han registrado refacciones en el catálogo maestro."
      />
    </VortexBlockShell>
  );
};
