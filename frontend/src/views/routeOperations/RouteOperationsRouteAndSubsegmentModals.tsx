import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexCheckbox,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  CreateOperationalRouteRequest,
  CreateRouteSubSegmentRequest,
} from '../../types/modular-engine';

export interface RouteOperationsRouteAndSubsegmentModalsProps {
  showCreateRouteModal: boolean;
  setShowCreateRouteModal: (open: boolean) => void;
  newRouteForm: CreateOperationalRouteRequest;
  setNewRouteForm: React.Dispatch<React.SetStateAction<CreateOperationalRouteRequest>>;
  onCreateRoute: (e: React.FormEvent) => void;

  showSubsegmentModal: boolean;
  setShowSubsegmentModal: (open: boolean) => void;
  newSubsegmentForm: CreateRouteSubSegmentRequest;
  setNewSubsegmentForm: React.Dispatch<React.SetStateAction<CreateRouteSubSegmentRequest>>;
  onAddSubsegment: (e: React.FormEvent) => void;

  loading: boolean;
}

export const RouteOperationsRouteAndSubsegmentModals: React.FC<RouteOperationsRouteAndSubsegmentModalsProps> = ({
  showCreateRouteModal,
  setShowCreateRouteModal,
  newRouteForm,
  setNewRouteForm,
  onCreateRoute,
  showSubsegmentModal,
  setShowSubsegmentModal,
  newSubsegmentForm,
  setNewSubsegmentForm,
  onAddSubsegment,
  loading,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showCreateRouteModal && (
        <VortexModal
          isOpen={showCreateRouteModal}
          onClose={() => setShowCreateRouteModal(false)}
          title="Registrar Nueva Ruta Maestra"
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={onCreateRoute} className="space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Código de Ruta *</label>
                <VortexInput
                  required
                  value={newRouteForm.routeCode}
                  onChange={(val) => setNewRouteForm({ ...newRouteForm, routeCode: val })}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Clave Oficial SCT</label>
                <VortexInput
                  value={newRouteForm.sctAuthorizedRouteCode || ''}
                  onChange={(val) => setNewRouteForm({ ...newRouteForm, sctAuthorizedRouteCode: val })}
                  placeholder="ej. SCT-FED-085D"
                />
              </div>
            </div>

            <div>
              <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Nombre Descriptivo *</label>
              <VortexInput
                required
                value={newRouteForm.name}
                onChange={(val) => setNewRouteForm({ ...newRouteForm, name: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Localidad Origen *</label>
                <VortexInput
                  required
                  value={newRouteForm.originLocationName}
                  onChange={(val) => setNewRouteForm({ ...newRouteForm, originLocationName: val })}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Localidad Destino *</label>
                <VortexInput
                  required
                  value={newRouteForm.destinationLocationName}
                  onChange={(val) => setNewRouteForm({ ...newRouteForm, destinationLocationName: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-4 gap-4">
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Distancia (Km) *</label>
                <VortexInput
                  type="number"
                  step="0.1"
                  required
                  value={String(newRouteForm.distanceKm)}
                  onChange={(val) => setNewRouteForm({ ...newRouteForm, distanceKm: parseFloat(val) || 0 })}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Tiempo (Hrs) *</label>
                <VortexInput
                  type="number"
                  step="0.1"
                  required
                  value={String(newRouteForm.estimatedTransitHours)}
                  onChange={(val) => setNewRouteForm({ ...newRouteForm, estimatedTransitHours: parseFloat(val) || 0 })}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Peaje Estándar</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  value={String(newRouteForm.standardTollCost)}
                  onChange={(val) => setNewRouteForm({ ...newRouteForm, standardTollCost: parseFloat(val) || 0 })}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Peaje Full</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  value={String(newRouteForm.fullTollCost)}
                  onChange={(val) => setNewRouteForm({ ...newRouteForm, fullTollCost: parseFloat(val) || 0 })}
                />
              </div>
            </div>

            <div className="flex gap-6 pt-2">
              <VortexCheckbox
                label="Corredor Seguro Seguridad"
                checked={newRouteForm.isSecurityCorridor}
                onChange={(checked) => setNewRouteForm({ ...newRouteForm, isSecurityCorridor: checked })}
              />
              <VortexCheckbox
                label="Restricción Material Peligroso (Hazmat)"
                checked={newRouteForm.hasDangerousMaterialsRestriction}
                onChange={(checked) => setNewRouteForm({ ...newRouteForm, hasDangerousMaterialsRestriction: checked })}
              />
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)] mt-6">
              <VortexButton
                variant="ghost"
                type="button"
                onClick={() => setShowCreateRouteModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={loading} disabled={loading}
              >
                Guardar y Emitir Sello
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showSubsegmentModal && (
        <VortexModal
          isOpen={showSubsegmentModal}
          onClose={() => setShowSubsegmentModal(false)}
          title={t('Agregar Sub-Tramo Carretero')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onAddSubsegment} className="space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Secuencia *</label>
                <VortexInput
                  type="number"
                  required
                  value={String(newSubsegmentForm.sequenceOrder)}
                  onChange={(val) => setNewSubsegmentForm({ ...newSubsegmentForm, sequenceOrder: parseInt(val) || 1 })}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Código Tramo *</label>
                <VortexInput
                  required
                  value={newSubsegmentForm.segmentCode}
                  onChange={(val) => setNewSubsegmentForm({ ...newSubsegmentForm, segmentCode: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Punto Origen *</label>
                <VortexInput
                  required
                  value={newSubsegmentForm.originPointName}
                  onChange={(val) => setNewSubsegmentForm({ ...newSubsegmentForm, originPointName: val })}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Punto Destino *</label>
                <VortexInput
                  required
                  value={newSubsegmentForm.destinationPointName}
                  onChange={(val) => setNewSubsegmentForm({ ...newSubsegmentForm, destinationPointName: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-3 gap-4">
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Distancia (Km) *</label>
                <VortexInput
                  type="number"
                  step="0.1"
                  required
                  value={String(newSubsegmentForm.distanceKm)}
                  onChange={(val) => setNewSubsegmentForm({ ...newSubsegmentForm, distanceKm: parseFloat(val) || 0 })}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Minutos *</label>
                <VortexInput
                  type="number"
                  required
                  value={String(newSubsegmentForm.estimatedDurationMinutes)}
                  onChange={(val) => setNewSubsegmentForm({ ...newSubsegmentForm, estimatedDurationMinutes: parseInt(val) || 0 })}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Costo Caseta</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  value={String(newSubsegmentForm.tollCost)}
                  onChange={(val) => setNewSubsegmentForm({ ...newSubsegmentForm, tollCost: parseFloat(val) || 0 })}
                />
              </div>
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="ghost"
                type="button"
                onClick={() => setShowSubsegmentModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={loading} disabled={loading}
              >
                Agregar Tramo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
