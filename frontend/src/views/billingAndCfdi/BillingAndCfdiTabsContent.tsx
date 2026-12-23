import React from 'react';
import { VortexDataTable } from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import type {
  CfdiBillingDocumentSummaryDto,
  CfdiCartaPorteSupplementDto,
  CfdiCancellationRequestDto,
  CfdiRetentionPaymentSummaryDto,
  CfdiCatalogUsoDto,
} from '../../types/modular-engine';
import type { BillingAndCfdiTab } from './types';

interface BillingAndCfdiTabsContentProps {
  activeTab: BillingAndCfdiTab;
  loading: boolean;
  documents: CfdiBillingDocumentSummaryDto[];
  cartaPorteList: CfdiCartaPorteSupplementDto[];
  cancellationsList: CfdiCancellationRequestDto[];
  retentionsList: CfdiRetentionPaymentSummaryDto[];
  usoCfdiList: CfdiCatalogUsoDto[];
  cfdiColumns: VortexDataTableColumn<CfdiBillingDocumentSummaryDto>[];
  cartaPorteColumns: VortexDataTableColumn<CfdiCartaPorteSupplementDto>[];
  cancellationColumns: VortexDataTableColumn<CfdiCancellationRequestDto>[];
  retentionColumns: VortexDataTableColumn<CfdiRetentionPaymentSummaryDto>[];
  usoCfdiColumns: VortexDataTableColumn<CfdiCatalogUsoDto>[];
}

export const BillingAndCfdiTabsContent: React.FC<BillingAndCfdiTabsContentProps> = ({
  activeTab,
  loading,
  documents,
  cartaPorteList,
  cancellationsList,
  retentionsList,
  usoCfdiList,
  cfdiColumns,
  cartaPorteColumns,
  cancellationColumns,
  retentionColumns,
  usoCfdiColumns,
}) => {
  return (
    <div className="mt-6">
      {activeTab === 'cfdis' && (
        <VortexDataTable
          columns={cfdiColumns}
          data={documents}
          emptyMessage={
            loading
              ? 'Cargando comprobantes...'
              : 'No se encontraron comprobantes fiscales registrados.'
          }
        />
      )}

      {activeTab === 'carta-porte' && (
        <VortexDataTable
          columns={cartaPorteColumns}
          data={cartaPorteList}
          emptyMessage="No se encontraron complementos Carta Porte registrados."
        />
      )}

      {activeTab === 'cancelaciones' && (
        <VortexDataTable
          columns={cancellationColumns}
          data={cancellationsList}
          emptyMessage="No hay solicitudes de cancelación activas."
        />
      )}

      {activeTab === 'retenciones' && (
        <VortexDataTable
          columns={retentionColumns}
          data={retentionsList}
          emptyMessage="No se encontraron retenciones fiscales registradas."
        />
      )}

      {activeTab === 'uso-cfdi' && (
        <VortexDataTable
          columns={usoCfdiColumns}
          data={usoCfdiList}
          emptyMessage="No se encontraron registros en el catálogo de Uso CFDI."
        />
      )}
    </div>
  );
};
