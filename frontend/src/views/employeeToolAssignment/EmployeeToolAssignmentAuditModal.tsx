import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import type { CreateVehicleAccessoryAuditRequest } from './employeeToolAssignmentTypes';

interface AuditModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  auditForm: CreateVehicleAccessoryAuditRequest;
  setAuditForm: React.Dispatch<React.SetStateAction<CreateVehicleAccessoryAuditRequest>>;
}

export function EmployeeToolAssignmentAuditModal({
  isOpen,
  onClose,
  onSubmit,
  auditForm,
  setAuditForm,
}: AuditModalProps) {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={t('Auditoría Física de Cabina y Patio')}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label={t('Económico Unidad')}
            value={auditForm.unitEco}
            onChange={(val) => setAuditForm({ ...auditForm, unitEco: val })}
            required
          />
          <VortexInput
            label={t('Operador')}
            value={auditForm.operatorFullName || ''}
            onChange={(val) => setAuditForm({ ...auditForm, operatorFullName: val })}
          />
        </div>

        <div className="space-y-2 border-t pt-3 text-xs font-semibold text-[var(--vtx-textSecondary)]">
          <span className="block text-sm font-bold text-[var(--vtx-textPrimary)] mb-2">Checklist de Equipamiento Físico</span>

          <div className="p-2 rounded bg-[var(--vtx-bgElevated)] border">
            <VortexCheckbox
              label="Extintor Vigente (Manómetro en verde)"
              checked={auditForm.hasExtinguisherValid}
              onChange={(checked) => setAuditForm({ ...auditForm, hasExtinguisherValid: checked })}
            />
          </div>

          <div className="p-2 rounded bg-[var(--vtx-bgElevated)] border">
            <VortexCheckbox
              label="Juego de Triángulos Reflejantes"
              checked={auditForm.hasReflectiveTriangles}
              onChange={(checked) => setAuditForm({ ...auditForm, hasReflectiveTriangles: checked })}
            />
          </div>

          <div className="p-2 rounded bg-[var(--vtx-bgElevated)] border">
            <VortexCheckbox
              label="Cables Pasacorriente Calibre Pesado"
              checked={auditForm.hasJumperCables}
              onChange={(checked) => setAuditForm({ ...auditForm, hasJumperCables: checked })}
            />
          </div>

          <div className="p-2 rounded bg-[var(--vtx-bgElevated)] border">
            <VortexCheckbox
              label="Gata Hidráulica 20T/30T"
              checked={auditForm.hasHydraulicJack}
              onChange={(checked) => setAuditForm({ ...auditForm, hasHydraulicJack: checked })}
            />
          </div>

          <div className="p-2 rounded bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)]">
            <VortexCheckbox
              label="Candado Satelital GPS (Enlace Activo)"
              checked={auditForm.hasSatellitePadlockGps}
              onChange={(checked) => setAuditForm({ ...auditForm, hasSatellitePadlockGps: checked })}
            />
          </div>

          <div className="p-2 rounded bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)]">
            <VortexCheckbox
              label="Kit contra Fugas y Derrames"
              checked={auditForm.hasHazmatSpillKit}
              onChange={(checked) => setAuditForm({ ...auditForm, hasHazmatSpillKit: checked })}
            />
          </div>
        </div>

        <VortexInput
          label="Inspector Responsable"
          value={auditForm.inspectorFullName}
          onChange={(val) => setAuditForm({ ...auditForm, inspectorFullName: val })}
          required
        />

        <div className="flex justify-end gap-3 pt-4 border-t">
          <VortexButton
            variant="secondary"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            type="submit"
          >
            Guardar Auditoría
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}
