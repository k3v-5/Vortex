import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import {
  HighwaySegmentDto,
  GeographicLocalityDto,
  CreateOrUpdateHighwaySegmentPayload,
} from '../../types/modular-engine';

export interface RouteHighwaySegmentModalProps {
  isOpen: boolean;
  onClose: () => void;
  editingSegment: HighwaySegmentDto | null;
  segmentForm: CreateOrUpdateHighwaySegmentPayload;
  setSegmentForm: React.Dispatch<React.SetStateAction<CreateOrUpdateHighwaySegmentPayload>>;
  localities: GeographicLocalityDto[];
  onSubmit: (e: React.FormEvent) => void;
}

export const RouteHighwaySegmentModal: React.FC<RouteHighwaySegmentModalProps> = ({
  isOpen,
  onClose,
  editingSegment,
  segmentForm,
  setSegmentForm,
  localities,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={editingSegment ? 'Editar Tramo Carretero' : 'Nuevo Tramo Carretero'}
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
          <VortexInput
            label="Código del Tramo *"
            type="text"
            required
            value={segmentForm.segmentCode}
            onChange={(val) => setSegmentForm({ ...segmentForm, segmentCode: val })}
          />
          <VortexInput
            label="Nombre Descriptivo *"
            type="text"
            required
            value={segmentForm.segmentName}
            onChange={(val) => setSegmentForm({ ...segmentForm, segmentName: val })}
          />
        </div>

        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
          <VortexSelect
            label="Localidad Origen *"
            value={String(segmentForm.originLocalityId)}
            onChange={(val) => setSegmentForm({ ...segmentForm, originLocalityId: Number(val) })}
            options={localities.map((loc) => ({
              value: String(loc.id),
              label: `${loc.name} (${loc.state})`,
            }))}
          />
          <VortexSelect
            label="Localidad Destino *"
            value={String(segmentForm.destinationLocalityId)}
            onChange={(val) => setSegmentForm({ ...segmentForm, destinationLocalityId: Number(val) })}
            options={localities.map((loc) => ({
              value: String(loc.id),
              label: `${loc.name} (${loc.state})`,
            }))}
          />
        </div>

        <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
          <VortexInput
            label="Distancia (km) *"
            type="number"
            step="0.1"
            required
            value={String(segmentForm.distanceKm)}
            onChange={(val) => setSegmentForm({ ...segmentForm, distanceKm: Number(val) })}
          />
          <VortexInput
            label="Horas Sencillo *"
            type="number"
            step="0.1"
            required
            value={String(segmentForm.standardTransitHours)}
            onChange={(val) => setSegmentForm({ ...segmentForm, standardTransitHours: Number(val) })}
          />
          <VortexInput
            label="Costo Peaje (MXN)"
            type="number"
            step="0.01"
            value={String(segmentForm.estimatedTollCostMxn || 0)}
            onChange={(val) => setSegmentForm({ ...segmentForm, estimatedTollCostMxn: Number(val) })}
          />
        </div>

        <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderDefault)] space-y-2">
          <VortexCheckbox
            label="Ruta Crítica de Alto Riesgo (Monitoreo satelital cada 5 minutos)"
            checked={segmentForm.isCriticalRoute}
            onChange={(checked) => setSegmentForm({ ...segmentForm, isCriticalRoute: checked })}
          />
          <VortexCheckbox
            label="Certificado para Materiales Peligrosos (Hazmat SCT)"
            checked={segmentForm.isHazmatCertified}
            onChange={(checked) => setSegmentForm({ ...segmentForm, isHazmatCertified: checked })}
          />
          <VortexCheckbox
            label="Desvío por Vía Libre (Omitir casetas de peaje)"
            checked={segmentForm.avoidTollBooths}
            onChange={(checked) => setSegmentForm({ ...segmentForm, avoidTollBooths: checked })}
          />
        </div>

        <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="ghost" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Guardar Tramo
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
