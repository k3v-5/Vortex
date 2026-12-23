import React from 'react';
import {
  VortexButton,
  VortexValidatedInput,
  VortexModal,
  VortexSelect,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import { LookupPicker } from '../../components/modular/LookupPicker';
import type { LookupItem } from '../../types/modular-engine';
import type { IncidentFormState, ChecklistFormState } from './types';

interface OperationsExcellenceIncidentAndChecklistModalsProps {
  companyId: number;
  isSubmitting: boolean;
  modalError?: string | null;
  onClearError?: () => void;
  isNewIncidentModalOpen: boolean;
  setIsNewIncidentModalOpen: (open: boolean) => void;
  incidentForm: IncidentFormState;
  setIncidentForm: React.Dispatch<React.SetStateAction<IncidentFormState>>;
  handleCreateIncident: () => void;
  isNewChecklistModalOpen: boolean;
  setIsNewChecklistModalOpen: (open: boolean) => void;
  checklistForm: ChecklistFormState;
  setChecklistForm: React.Dispatch<React.SetStateAction<ChecklistFormState>>;
  handleCreateChecklist: () => void;
}

export const OperationsExcellenceIncidentAndChecklistModals: React.FC<
  OperationsExcellenceIncidentAndChecklistModalsProps
> = ({
  companyId,
  isSubmitting,
  modalError,
  onClearError,
  isNewIncidentModalOpen,
  setIsNewIncidentModalOpen,
  incidentForm,
  setIncidentForm,
  handleCreateIncident,
  isNewChecklistModalOpen,
  setIsNewChecklistModalOpen,
  checklistForm,
  setChecklistForm,
  handleCreateChecklist,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={isNewIncidentModalOpen}
        onClose={() => setIsNewIncidentModalOpen(false)}
        title="Reportar Incidencia Operativa o Siniestro"
        errorMessage={modalError}
        onClearError={onClearError}
      >
        <div className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Folio de Incidencia"
              value={incidentForm.incidentFolio}
              onChange={(val) => setIncidentForm({ ...incidentForm, incidentFolio: val })}
              placeholder={t('INC-2026-XXXX (Automático)')}
              ruleType="REQUIRED"
            />
            <div>
              <label className="block text-xs font-semibold text-[color:var(--vtx-textSecondary)] mb-1">
                
                {t('Tipo de Incidencia')}
              </label>
              <VortexSelect
                value={incidentForm.incidentType}
                onChange={(val) => setIncidentForm({ ...incidentForm, incidentType: val })}
              >
                <option value="MECANICA">Falla Mecánica</option>
                <option value="ELECTRICA">Falla Eléctrica</option>
                <option value="SINIESTRO">Siniestro / Choque</option>
                <option value="ROBO_TENTATIVA">Tentativa de Robo / Seguridad</option>
                <option value="DEMORA_CARGA">Demora en Instalaciones de Cliente</option>
              </VortexSelect>
            </div>
          </div>

          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-xs font-semibold text-[color:var(--vtx-textSecondary)] mb-1">
                Nivel de Severidad
              </label>
              <VortexSelect
                value={incidentForm.severityLevel}
                onChange={(val) => setIncidentForm({ ...incidentForm, severityLevel: val })}
              >
                <option value="BAJA">{t('Baja')}</option>
                <option value="MEDIA">{t('Media')}</option>
                <option value="ALTA">{t('Alta')}</option>
                <option value="CRITICA">{t('Crítica')}</option>
              </VortexSelect>
            </div>
            <VortexValidatedInput
              label="Costo Estimado de Daño (MXN)"
              value={incidentForm.estimatedDamageCostMxn}
              onChange={(val) => setIncidentForm({ ...incidentForm, estimatedDamageCostMxn: val })}
              ruleType="DECIMAL"
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <LookupPicker
              lookupKey="unidades-tracto"
              label="Tractor Económico"
              companyId={companyId}
              value={incidentForm.tractorEconomicNumber}
              placeholder="Seleccionar tractor..."
              onSelect={(item: LookupItem | null) =>
                setIncidentForm({ ...incidentForm, tractorEconomicNumber: item ? (item.code || item.description || item.id) : '' })
              }
            />
            <LookupPicker
              lookupKey="remolques"
              label="Remolque Económico"
              companyId={companyId}
              value={incidentForm.trailerEconomicNumber}
              placeholder="Seleccionar remolque..."
              onSelect={(item: LookupItem | null) =>
                setIncidentForm({ ...incidentForm, trailerEconomicNumber: item ? (item.code || item.description || item.id) : '' })
              }
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <LookupPicker
              lookupKey="operadores"
              label={t('Operador Asignado')}
              companyId={companyId}
              value={incidentForm.operatorName}
              placeholder={t('Seleccionar operador...')}
              onSelect={(item: LookupItem | null) =>
                setIncidentForm({ ...incidentForm, operatorName: item ? (item.description || item.code || item.id) : '' })
              }
            />
            <VortexValidatedInput
              label="Corredor / Tramo Carretero"
              value={incidentForm.locationCorridor}
              onChange={(val) => setIncidentForm({ ...incidentForm, locationCorridor: val })}
              ruleType="REQUIRED"
            />
          </div>

          <VortexValidatedInput
            label="Descripción del Suceso"
            value={incidentForm.description}
            onChange={(val) => setIncidentForm({ ...incidentForm, description: val })}
            placeholder={t('Detalle de los hechos, causas y condiciones climatológicas o mecánicas')}
            ruleType="REQUIRED"
          />

          <VortexValidatedInput
            label="Acción Inmediata Implementada"
            value={incidentForm.immediateActionTaken}
            onChange={(val) => setIncidentForm({ ...incidentForm, immediateActionTaken: val })}
            placeholder={t('Envío de auxilio vial, grúa, transbordo de carga o peritaje')}
            ruleType="REQUIRED"
          />

          <div className="flex justify-end gap-3 pt-3">
            <VortexButton variant="ghost" onClick={() => setIsNewIncidentModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={handleCreateIncident} loading={isSubmitting} disabled={isSubmitting}>
              
              {t('Registrar Incidencia')}
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={isNewChecklistModalOpen}
        onClose={() => setIsNewChecklistModalOpen(false)}
        title="Nuevo Checklist de Inspección Físico-Mecánica"
        errorMessage={modalError}
        onClearError={onClearError}
      >
        <div className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Folio Checklist"
              value={checklistForm.checklistFolio}
              onChange={(val) => setChecklistForm({ ...checklistForm, checklistFolio: val })}
              placeholder={t('CHK-2026-XXXX (Automático)')}
              ruleType="REQUIRED"
            />
            <LookupPicker
              lookupKey="unidades-tracto"
              label="Tractor Económico"
              companyId={companyId}
              value={checklistForm.tractorEconomicNumber}
              placeholder="Seleccionar tractor..."
              onSelect={(item: LookupItem | null) =>
                setChecklistForm({ ...checklistForm, tractorEconomicNumber: item ? (item.code || item.description || item.id) : '' })
              }
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Inspector Certificado"
              value={checklistForm.inspectorName}
              onChange={(val) => setChecklistForm({ ...checklistForm, inspectorName: val })}
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label={t('Odómetro Actual (km)')}
              value={checklistForm.currentOdometerKm}
              onChange={(val) => setChecklistForm({ ...checklistForm, currentOdometerKm: val })}
              ruleType="DECIMAL"
            />
          </div>

          <div className="bg-[color:var(--vtx-bgElevated)]/60 p-3 rounded-lg border border-[color:var(--vtx-borderDefault)]/60 space-y-2">
            <h4 className="text-xs font-semibold text-[color:var(--vtx-textSecondary)] uppercase tracking-wider">
              Puntos Críticos de Seguridad
            </h4>
            <div className="grid grid-cols-2 gap-3 text-sm">
              <VortexCheckbox
                checked={checklistForm.allTiresApproved}
                onChange={(chk) => setChecklistForm({ ...checklistForm, allTiresApproved: chk })}
                label="Neumáticos y Presión"
              />
              <VortexCheckbox
                checked={checklistForm.brakesSystemApproved}
                onChange={(chk) => setChecklistForm({ ...checklistForm, brakesSystemApproved: chk })}
                label="Sistema de Frenos & Aire"
              />
              <VortexCheckbox
                checked={checklistForm.lightsElectricalApproved}
                onChange={(chk) => setChecklistForm({ ...checklistForm, lightsElectricalApproved: chk })}
                label="Luces e Instalación Eléctrica"
              />
              <VortexCheckbox
                checked={checklistForm.documentationCompleteApproved}
                onChange={(chk) => setChecklistForm({ ...checklistForm, documentationCompleteApproved: chk })}
                label="Documentación SCT & Póliza"
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Defectos Críticos Detectados"
              value={checklistForm.criticalDefectsCount}
              onChange={(val) => setChecklistForm({ ...checklistForm, criticalDefectsCount: val })}
              ruleType="DECIMAL"
            />
            <div>
              <label className="block text-xs font-semibold text-[color:var(--vtx-textSecondary)] mb-1">
                Dictamen General
              </label>
              <VortexSelect
                value={checklistForm.overallAssessment}
                onChange={(val) => setChecklistForm({ ...checklistForm, overallAssessment: val })}
              >
                <option value="APROBADO">Aprobado para Viaje</option>
                <option value="APROBADO_CON_OBSERVACIONES">Aprobado con Observaciones</option>
                <option value="RECHAZADO">Rechazado (No Apto para Salida)</option>
              </VortexSelect>
            </div>
          </div>

          <VortexValidatedInput
            label="Observaciones y Dictamen Técnico"
            value={checklistForm.observations}
            onChange={(val) => setChecklistForm({ ...checklistForm, observations: val })}
            ruleType="REQUIRED"
          />

          <div className="flex justify-end gap-3 pt-3">
            <VortexButton variant="ghost" onClick={() => setIsNewChecklistModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={handleCreateChecklist} loading={isSubmitting} disabled={isSubmitting}>
              Certificar Checklist
            </VortexButton>
          </div>
        </div>
      </VortexModal>
    </>
  );
};
