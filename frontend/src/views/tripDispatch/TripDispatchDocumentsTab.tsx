import React from 'react';
import {
  VortexDataTable,
  VortexDataTableColumn,
  VortexStatusBadge, useVortexI18n,
} from '../../components/vortex';
import { DispatchDocumentRequirementDto } from '../../types/modular-engine';

interface TripDispatchDocumentsTabProps {
  requirements: DispatchDocumentRequirementDto[];
}

export const TripDispatchDocumentsTab: React.FC<TripDispatchDocumentsTabProps> = ({
  requirements,
}) => {
  const { t } = useVortexI18n();
  const requirementsColumns: VortexDataTableColumn<DispatchDocumentRequirementDto>[] = [
    {
      header: 'Documento',
      render: (req) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{req.documentName}</span>,
    },
    {
      header: 'Tipo',
      render: (req) => (
        <span className="text-xs font-mono text-[var(--vtx-semanticCryoText)]">Tipo #{req.documentType}</span>
      ),
    },
    {
      header: 'Descripción',
      render: (req) => <span className="text-xs text-[var(--vtx-textSecondary)]">{req.description}</span>,
    },
    {
      header: 'Obligatorio',
      align: 'center',
      render: (req) => (
        <VortexStatusBadge status={req.isMandatory ? 'inactive' : 'neutral'}>
          {req.isMandatory ? 'Mandatorio' : 'Opcional'}
        </VortexStatusBadge>
      ),
    },
    {
      header: 'Formatos',
      align: 'center',
      render: (req) => (
        <span className="text-xs font-mono text-[var(--vtx-textMuted)]">{req.fileExtensionAllowed}</span>
      ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: () => <VortexStatusBadge status="active">{t('Activo')}</VortexStatusBadge>,
    },
  ];

  return (
    <div className="bg-[var(--vtx-bgSurface)] rounded-b-xl border border-[var(--vtx-borderDefault)] p-5 shadow-sm space-y-4">
      <div className="flex items-center justify-between">
        <div>
          <h3 className="font-bold text-[var(--vtx-textPrimary)] text-base">
            Matriz de Requisitos Documentales por Empresa
          </h3>
          <p className="text-xs text-[var(--vtx-textMuted)]">Expediente mandatorio previo a la liberación en caseta</p>
        </div>
      </div>

      <VortexDataTable
        columns={requirementsColumns}
        data={requirements}
        emptyMessage="No hay requisitos documentales configurados."
      />
    </div>
  );
};
