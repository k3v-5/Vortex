import React from 'react';
import { Search, Plus } from 'lucide-react';
import type { VortexThemeTokens, VortexDataGridColumn } from '../../components/vortex';
import {
  VortexBlockShell,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexSpinner,
  VortexEmptyState,
  VortexEnterpriseDataGrid,
 useVortexI18n, } from '../../components/vortex';
import type { CfdiCartaPorteDocumentDto } from '../../types/modular-engine';

interface DocumentsTabProps {
  tokens: VortexThemeTokens;
  documents: CfdiCartaPorteDocumentDto[];
  columns: VortexDataGridColumn<CfdiCartaPorteDocumentDto>[];
  loading: boolean;
  searchFilter: string;
  setSearchFilter: (val: string) => void;
  statusFilter: string;
  setStatusFilter: (val: string) => void;
  onOpenNewDoc: () => void;
}

export const CfdiCartaPorteDocumentsTab: React.FC<DocumentsTabProps> = ({
  tokens,
  documents,
  columns,
  loading,
  searchFilter,
  setSearchFilter,
  statusFilter,
  setStatusFilter,
  onOpenNewDoc,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell
      businessRulesKey="billing"
      blockId="blk-carta-porte-docs"
      title={t('Consola de Emisión y Timbrado Fiscal SAT')}
      tokens={tokens}
      headerExtra={
        <div className="flex flex-wrap items-center gap-2">
          <div className="w-56">
            <VortexInput
              tokens={tokens}
              type="text"
              size="xs"
              placeholder={t('Buscar folio, cliente, placas...')}
              value={searchFilter}
              onChange={(val) => setSearchFilter(val)}
              leadingIcon={Search}
            />
          </div>

          <VortexSelect
            tokens={tokens}
            size="xs"
            value={statusFilter}
            onChange={(val) => setStatusFilter(val)}
            className="w-36"
          >
            <option value="">{t('Todos los Estados')}</option>
            <option value="TIMBRADO">Timbrado</option>
            <option value="BORRADOR">{t('Borrador')}</option>
            <option value="CANCELADO">{t('Cancelado')}</option>
            <option value="RECHAZADO">{t('Rechazado')}</option>
          </VortexSelect>

          <VortexButton tokens={tokens} variant="primary" size="xs" icon={Plus} onClick={onOpenNewDoc}>
            Nuevo Comprobante
          </VortexButton>
        </div>
      }
    >
      {loading ? (
        <div className="p-8 flex justify-center">
          <VortexSpinner tokens={tokens} size="lg" />
        </div>
      ) : documents.length === 0 ? (
        <VortexEmptyState
          tokens={tokens}
          title="Sin documentos de Carta Porte"
          description="No se encontraron comprobantes fiscales emitidos para la empresa y filtros seleccionados."
        />
      ) : (
        <VortexEnterpriseDataGrid
          tokens={tokens}
          data={documents}
          columns={columns}
          rowKey="id"
        />
      )}
    </VortexBlockShell>
  );
};
