import React from 'react';
import { PlusCircle } from 'lucide-react';
import {
  VortexModal,
  VortexInput,
  VortexTextarea,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import { CreateTripTrackingMasterRequest } from '../../types/modular-engine';

export interface TripTrackingCreateModalProps {
  isOpen: boolean;
  onClose: () => void;
  createForm: CreateTripTrackingMasterRequest;
  setCreateForm: React.Dispatch<React.SetStateAction<CreateTripTrackingMasterRequest>>;
  onSubmit: (e: React.FormEvent) => void;
  loading: boolean;
}

export const TripTrackingCreateModal: React.FC<TripTrackingCreateModalProps> = ({
  isOpen,
  onClose,
  createForm,
  setCreateForm,
  onSubmit,
  loading,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={
        <div className="flex items-center gap-2">
          <PlusCircle className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
          <span>Apertura de Bitácora de Seguimiento de Viaje</span>
        </div>
      }
      maxWidthClass="max-w-2xl"
    >
      <form onSubmit={onSubmit} className="space-y-4 mt-4 text-xs">
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-medium opacity-80 mb-1">
              Folio Orden Asignación
            </label>
            <VortexInput
              required
              value={createForm.assignmentOrderFolio}
              onChange={(v) =>
                setCreateForm((prev) => ({ ...prev, assignmentOrderFolio: v }))
              }
            />
          </div>
          <div>
            <label className="block text-xs font-medium opacity-80 mb-1">{t('Nombre Operador')}</label>
            <VortexInput
              required
              value={createForm.employeeFullName}
              onChange={(v) =>
                setCreateForm((prev) => ({ ...prev, employeeFullName: v }))
              }
            />
          </div>
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-medium opacity-80 mb-1">Económico Tracto</label>
            <VortexInput
              required
              value={createForm.vehicleEconomicNumber}
              onChange={(v) =>
                setCreateForm((prev) => ({ ...prev, vehicleEconomicNumber: v }))
              }
            />
          </div>
          <div>
            <label className="block text-xs font-medium opacity-80 mb-1">Económico Remolque</label>
            <VortexInput
              value={createForm.trailerEconomicNumber}
              onChange={(v) =>
                setCreateForm((prev) => ({ ...prev, trailerEconomicNumber: v }))
              }
            />
          </div>
        </div>

        <div className="grid grid-cols-3 gap-3">
          <div>
            <label className="block text-xs font-medium opacity-80 mb-1">{t('Ciudad Origen')}</label>
            <VortexInput
              required
              value={createForm.originCity}
              onChange={(v) => setCreateForm((prev) => ({ ...prev, originCity: v }))}
            />
          </div>
          <div>
            <label className="block text-xs font-medium opacity-80 mb-1">{t('Ciudad Destino')}</label>
            <VortexInput
              required
              value={createForm.destinationCity}
              onChange={(v) =>
                setCreateForm((prev) => ({ ...prev, destinationCity: v }))
              }
            />
          </div>
          <div>
            <label className="block text-xs font-medium opacity-80 mb-1">{t('Distancia Total (km)')}</label>
            <VortexInput
              type="number"
              required
              value={String(createForm.totalDistanceKm)}
              onChange={(v) =>
                setCreateForm((prev) => ({ ...prev, totalDistanceKm: Number(v) }))
              }
            />
          </div>
        </div>

        <div>
          <label className="block text-xs font-medium opacity-80 mb-1">Observaciones Iniciales</label>
          <VortexTextarea
            rows={2}
            value={createForm.observations}
            onChange={(v) => setCreateForm((prev) => ({ ...prev, observations: v }))}
          />
        </div>

        <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
          <VortexButton
            type="button"
            variant="secondary"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            type="submit"
            variant="primary"
            loading={loading} disabled={loading}
          >
            Registrar e Iniciar Tracking
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
