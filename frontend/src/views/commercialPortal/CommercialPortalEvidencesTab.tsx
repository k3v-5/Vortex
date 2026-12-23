import React from 'react';
import { DeliveryEvidenceDto } from '../../types/modular-engine';
import {
  VortexBlockShell,
  VortexDataTable,
  VortexDataTableColumn,
  VortexEmptyState,
 useVortexI18n, } from '../../components/vortex';

interface CommercialPortalEvidencesTabProps {
  evidences: DeliveryEvidenceDto[];
  columns: VortexDataTableColumn<DeliveryEvidenceDto>[];
}

export const CommercialPortalEvidencesTab: React.FC<CommercialPortalEvidencesTabProps> = ({
  evidences,
  columns,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell
      title={t('Bóveda Digital de Evidencias de Entrega (e-POD)')}
      subtitle={t('Acuses firmados, sellos de recibido, fotos de entrega y firma criptográfica Control para timbrado y cobro')}
    >
      {evidences.length === 0 ? (
        <VortexEmptyState
          title="No se encontraron evidencias de entrega"
          description="No hay registros de acuses o remisiones registradas para esta cuenta."
        />
      ) : (
        <VortexDataTable
          columns={columns}
          data={evidences}
          emptyMessage="No se encontraron evidencias de entrega."
        />
      )}
    </VortexBlockShell>
  );
};
