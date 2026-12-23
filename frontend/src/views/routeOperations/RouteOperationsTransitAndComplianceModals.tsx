import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  CreateRouteTransitTimeMatrixRequest,
  CreateRouteSafetyRestrictionRequest,
  VerifyRouteComplianceRequest,
  RouteTelemetryComplianceResultDto,
} from '../../types/modular-engine';

export interface RouteOperationsTransitAndComplianceModalsProps {
  showTransitModal: boolean;
  setShowTransitModal: (open: boolean) => void;
  newTransitForm: CreateRouteTransitTimeMatrixRequest;
  setNewTransitForm: React.Dispatch<React.SetStateAction<CreateRouteTransitTimeMatrixRequest>>;
  onAddTransitTime: (e: React.FormEvent) => void;

  showRestrictionModal: boolean;
  setShowRestrictionModal: (open: boolean) => void;
  newRestrictionForm: CreateRouteSafetyRestrictionRequest;
  setNewRestrictionForm: React.Dispatch<React.SetStateAction<CreateRouteSafetyRestrictionRequest>>;
  onAddRestriction: (e: React.FormEvent) => void;

  showComplianceModal: boolean;
  setShowComplianceModal: (open: boolean) => void;
  complianceForm: VerifyRouteComplianceRequest;
  setComplianceForm: React.Dispatch<React.SetStateAction<VerifyRouteComplianceRequest>>;
  onVerifyCompliance: (e: React.FormEvent) => void;
  complianceResult: RouteTelemetryComplianceResultDto | null;

  loading: boolean;
}

export const RouteOperationsTransitAndComplianceModals: React.FC<RouteOperationsTransitAndComplianceModalsProps> = ({
  showTransitModal,
  setShowTransitModal,
  newTransitForm,
  setNewTransitForm,
  onAddTransitTime,
  showRestrictionModal,
  setShowRestrictionModal,
  newRestrictionForm,
  setNewRestrictionForm,
  onAddRestriction,
  showComplianceModal,
  setShowComplianceModal,
  complianceForm,
  setComplianceForm,
  onVerifyCompliance,
  complianceResult,
  loading,
}) => {
  const { t } = useVortexI18n();
  const vehicleConfigOptions = [
    { value: 'SingleTrailerTracto', label: 'Tractocamión Sencillo (T3-S2/S3)' },
    { value: 'FullDobleArticulado', label: 'Full Doble Articulado (T3-S2-R4)' },
    { value: 'Torthon', label: 'Camión Torthon (C3)' },
    { value: 'ReeferExpedited', label: 'Refrigerado Expedited' },
  ];

  const cargoTypeOptions = [
    { value: 'GeneralCargo', label: 'Carga General' },
    { value: 'HighValuePharmaceutical', label: 'Farmacéutico / Alto Valor' },
    { value: 'HazmatHazardous', label: 'Materiales Peligrosos' },
    { value: 'EmptyRepositioning', label: 'Reposición Vacío' },
  ];

  const severityOptions = [
    { value: 'Informational', label: 'Informativa' },
    { value: 'Warning', label: 'Advertencia Operativa' },
    { value: 'StrictBlocking', label: 'Bloqueo Estricto de Despacho' },
  ];

  return (
    <>
      {showTransitModal && (
        <VortexModal
          isOpen={showTransitModal}
          onClose={() => setShowTransitModal(false)}
          title={t('Agregar Matriz de Tiempos Horas de Servicio')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onAddTransitTime} className="space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Configuración Vehicular *</label>
                <VortexSelect
                  value={newTransitForm.vehicleConfigurationType}
                  onChange={(val) => setNewTransitForm({ ...newTransitForm, vehicleConfigurationType: val })}
                  options={vehicleConfigOptions}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Tipo de Carga *</label>
                <VortexSelect
                  value={newTransitForm.cargoType}
                  onChange={(val) => setNewTransitForm({ ...newTransitForm, cargoType: val })}
                  options={cargoTypeOptions}
                />
              </div>
            </div>

            <div className="grid grid-cols-3 gap-4">
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Mínimo (Hrs) *</label>
                <VortexInput
                  type="number"
                  step="0.5"
                  required
                  value={String(newTransitForm.minTransitHours)}
                  onChange={(val) => setNewTransitForm({ ...newTransitForm, minTransitHours: parseFloat(val) || 0 })}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Máximo (Hrs) *</label>
                <VortexInput
                  type="number"
                  step="0.5"
                  required
                  value={String(newTransitForm.maxTransitHours)}
                  onChange={(val) => setNewTransitForm({ ...newTransitForm, maxTransitHours: parseFloat(val) || 0 })}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Velocidad Máx Carretera</label>
                <VortexInput
                  type="number"
                  required
                  value={String(newTransitForm.maxSpeedHighwayKmH)}
                  onChange={(val) => setNewTransitForm({ ...newTransitForm, maxSpeedHighwayKmH: parseFloat(val) || 80 })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Manejo Continuo Máx (Hrs) *</label>
                <VortexInput
                  type="number"
                  step="0.5"
                  required
                  value={String(newTransitForm.maxContinuousDrivingHours)}
                  onChange={(val) => setNewTransitForm({ ...newTransitForm, maxContinuousDrivingHours: parseFloat(val) || 5 })}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Descanso Obligatorio (Min) *</label>
                <VortexInput
                  type="number"
                  required
                  value={String(newTransitForm.mandatoryRestMinutes)}
                  onChange={(val) => setNewTransitForm({ ...newTransitForm, mandatoryRestMinutes: parseInt(val) || 30 })}
                />
              </div>
            </div>

            <div className="pt-2">
              <VortexCheckbox
                label="Permitir Conducción Nocturna (22:00 a 05:00 hrs)"
                checked={newTransitForm.nightDrivingAllowed}
                onChange={(checked) => setNewTransitForm({ ...newTransitForm, nightDrivingAllowed: checked })}
              />
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="ghost"
                type="button"
                onClick={() => setShowTransitModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={loading} disabled={loading}
              >
                Guardar Matriz
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showRestrictionModal && (
        <VortexModal
          isOpen={showRestrictionModal}
          onClose={() => setShowRestrictionModal(false)}
          title={t('Agregar Restricción de Seguridad Vial')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onAddRestriction} className="space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Código *</label>
                <VortexInput
                  required
                  value={newRestrictionForm.restrictionCode}
                  onChange={(val) => setNewRestrictionForm({ ...newRestrictionForm, restrictionCode: val })}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Severidad *</label>
                <VortexSelect
                  value={newRestrictionForm.severityLevel}
                  onChange={(val) => setNewRestrictionForm({ ...newRestrictionForm, severityLevel: val })}
                  options={severityOptions}
                />
              </div>
            </div>

            <div>
              <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Descripción de la Restricción *</label>
              <VortexTextarea
                required
                rows={3}
                value={newRestrictionForm.description}
                onChange={(val) => setNewRestrictionForm({ ...newRestrictionForm, description: val })}
              />
            </div>

            <div className="flex gap-4 pt-2">
              <VortexCheckbox
                label="Requiere Escolta de Seguridad"
                checked={newRestrictionForm.requiresSecurityEscort}
                onChange={(checked) => setNewRestrictionForm({ ...newRestrictionForm, requiresSecurityEscort: checked })}
              />
              <VortexCheckbox
                label="Custodia Armada Obligatoria"
                checked={newRestrictionForm.requiresArmedConvoy}
                onChange={(checked) => setNewRestrictionForm({ ...newRestrictionForm, requiresArmedConvoy: checked })}
              />
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="ghost"
                type="button"
                onClick={() => setShowRestrictionModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={loading} disabled={loading}
              >
                Guardar Restricción
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showComplianceModal && (
        <VortexModal
          isOpen={showComplianceModal}
          onClose={() => setShowComplianceModal(false)}
          title={t('Monitoreo en Tiempo Real y Cumplimiento de Ruta')}
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={onVerifyCompliance} className="space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Desviación GPS (Metros) *</label>
                <VortexInput
                  type="number"
                  step="1"
                  required
                  value={String(complianceForm.deviationMeters)}
                  onChange={(val) => setComplianceForm({ ...complianceForm, deviationMeters: parseFloat(val) || 0 })}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Velocidad Actual (Km/h) *</label>
                <VortexInput
                  type="number"
                  step="0.1"
                  required
                  value={String(complianceForm.currentSpeedKmH)}
                  onChange={(val) => setComplianceForm({ ...complianceForm, currentSpeedKmH: parseFloat(val) || 0 })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Hora de Circulación (HH:mm) *</label>
                <VortexInput
                  required
                  value={complianceForm.currentTime}
                  onChange={(val) => setComplianceForm({ ...complianceForm, currentTime: val })}
                />
              </div>
              <div className="flex items-center pt-5">
                <VortexCheckbox
                  label="Cuenta con Escolta Armada"
                  checked={complianceForm.hasArmedEscort}
                  onChange={(checked) => setComplianceForm({ ...complianceForm, hasArmedEscort: checked })}
                />
              </div>
            </div>

            <VortexButton
              type="submit"
              variant="primary"
              className="w-full mt-2"
              loading={loading} disabled={loading}
            >
              Analizar Cumplimiento Normativo (Horas de Servicio & Seguridad)
            </VortexButton>

            {complianceResult && (
              <div
                className={`mt-4 p-4 rounded-lg border text-xs ${
                  complianceResult.isCompliant
                    ? 'bg-[var(--vtx-semanticOkBg)] border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]'
                    : 'bg-[var(--vtx-semanticCritBg)] border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)]'
                }`}
              >
                <div className="font-bold text-sm mb-1">
                  {complianceResult.isCompliant ? 'RUTA EN TOTAL CUMPLIMIENTO' : 'ALERTA DE INCUMPLIMIENTO DE RUTA'}
                </div>
                <p className="mt-1">{complianceResult.message}</p>
                <div className="grid grid-cols-2 gap-2 mt-3 pt-2 border-t border-[var(--vtx-borderDefault)] font-mono text-[11px]">
                  <div>Geocerca: {complianceResult.isGeofenceCompliant ? 'En Trayectoria' : 'Fuera de Ruta'}</div>
                  <div>Velocidad: {complianceResult.isSpeedCompliant ? 'Conforme' : 'Exceso'}</div>
                  <div>Horario: {complianceResult.isScheduleCompliant ? 'Permitido' : 'Restringido'}</div>
                  <div>Acción: {complianceResult.actionRequired}</div>
                </div>
              </div>
            )}

            <div className="flex justify-end pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="ghost"
                type="button"
                onClick={() => setShowComplianceModal(false)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
