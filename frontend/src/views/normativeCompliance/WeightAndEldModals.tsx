import React from 'react';
import type {
  CreateWeightDimensionAuditRequest,
  RegisterDriverDutyStatusRequest,
} from './types';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';

interface WeightAuditModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateWeightDimensionAuditRequest;
  setForm: React.Dispatch<React.SetStateAction<CreateWeightDimensionAuditRequest>>;
  onSubmit: (e: React.FormEvent) => void;
}

export const WeightAuditModal: React.FC<WeightAuditModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Auditoría de Báscula (NOM-012-SCT)</>}
      maxWidthClass="max-w-xl"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label={t('Unidad')}
            required
            value={form.economicNumber}
            onChange={(val) => setForm({ ...form, economicNumber: val })}
          />
          <VortexSelect
            label="Configuración SCT"
            value={form.configurationCode}
            onChange={(val) => setForm({ ...form, configurationCode: val })}
            options={[
              { value: 'T3-S2', label: 'T3-S2 (Articulado Sencillo)' },
              { value: 'T3-S3', label: 'T3-S3 (Articulado 3 Ejes)' },
              { value: 'T3-S2-R4', label: 'T3-S2-R4 (Full Doble Remolque)' },
              { value: 'C3', label: 'C3 (Camión Pesado 3 Ejes)' },
            ]}
          />
          <VortexSelect
            label="Clasificación Camino"
            value={form.roadClassification}
            onChange={(val) => setForm({ ...form, roadClassification: val })}
            options={[
              { value: 'ET', label: 'ET (Eje de Transporte)' },
              { value: 'A', label: 'A (Carretera Principal)' },
              { value: 'B', label: 'B (Carretera Secundaria)' },
              { value: 'C', label: 'C (Alimentador)' },
              { value: 'D', label: 'D (Brecha/Camino Rural)' },
            ]}
          />
          <VortexInput
            label="PBVM Límite Norma (kg)"
            type="number"
            required
            value={String(form.maximumAuthorizedWeightKg)}
            onChange={(val) => setForm({ ...form, maximumAuthorizedWeightKg: Number(val) })}
          />
          <VortexInput
            label="Peso Medido en Báscula (kg)"
            type="number"
            required
            value={String(form.actualGrossWeightKg)}
            onChange={(val) => setForm({ ...form, actualGrossWeightKg: Number(val) })}
          />
          <VortexInput
            label="Largo Total (m)"
            type="number"
            step="0.01"
            required
            value={String(form.totalLengthMeters)}
            onChange={(val) => setForm({ ...form, totalLengthMeters: Number(val) })}
          />
          <div className="col-span-2">
            <VortexCheckbox
              label="Cuenta con Autorización Expresa de Conectividad SICT para Doble Remolque"
              checked={form.hasConnectivityAuthorization}
              onChange={(checked) => setForm({ ...form, hasConnectivityAuthorization: checked })}
            />
          </div>
        </div>

        <div className="flex justify-end gap-3 pt-3 border-t">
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
          >
            Evaluar Báscula
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface EldLogModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: RegisterDriverDutyStatusRequest;
  setForm: React.Dispatch<React.SetStateAction<RegisterDriverDutyStatusRequest>>;
  onSubmit: (e: React.FormEvent) => void;
}

export const EldLogModal: React.FC<EldLogModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Registrar Evento de Bitácora (Horas de Servicio)</>}
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="space-y-3">
          <VortexInput
            label="Nombre Conductor"
            required
            value={form.operatorName}
            onChange={(val) => setForm({ ...form, operatorName: val })}
          />
          <VortexInput
            label={t('Unidad')}
            required
            value={form.economicNumber}
            onChange={(val) => setForm({ ...form, economicNumber: val })}
          />
          <VortexSelect
            label="Estatus de Servicio"
            value={form.dutyStatus}
            onChange={(val) => setForm({ ...form, dutyStatus: val })}
            options={[
              { value: 'DRIVING', label: 'Conduciendo (Driving)' },
              { value: 'ON_DUTY_NOT_DRIVING', label: 'En Servicio sin Conducir (On Duty)' },
              { value: 'SLEEPER_BERTH', label: 'Descanso en Camarote (Sleeper)' },
              { value: 'OFF_DUTY', label: 'Fuera de Servicio (Off Duty)' },
            ]}
          />
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Manejo Continuo (min)"
              type="number"
              required
              value={String(form.continuousDrivingMinutes)}
              onChange={(val) => setForm({ ...form, continuousDrivingMinutes: Number(val) })}
            />
            <VortexInput
              label="Acumulado 24h (min)"
              type="number"
              required
              value={String(form.accumulated24hDrivingMinutes)}
              onChange={(val) => setForm({ ...form, accumulated24hDrivingMinutes: Number(val) })}
            />
          </div>
          <VortexInput
            label="Ubicación GPS"
            value={form.locationName || ''}
            onChange={(val) => setForm({ ...form, locationName: val })}
          />
        </div>

        <div className="flex justify-end gap-3 pt-3 border-t">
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
          >
            Guardar Evento
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface AcknowledgeModalProps {
  isOpen: boolean;
  onClose: () => void;
  ackNotes: string;
  setAckNotes: (notes: string) => void;
  onConfirm: () => void;
}

export const AcknowledgeModal: React.FC<AcknowledgeModalProps> = ({
  isOpen,
  onClose,
  ackNotes,
  setAckNotes,
  onConfirm,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Atender Alerta de Bitácora Horas de Servicio</>}
      maxWidthClass="max-w-md"
    >
      <div className="space-y-4">
        <p className="text-xs text-[var(--vtx-textMuted)]">
          Registre las acciones preventivas tomadas por la Torre de Control (parada en parador seguro, relevo de operador, etc.).
        </p>

        <VortexTextarea
          label="Notas de Atención / Justificación"
          rows={3}
          value={ackNotes}
          onChange={setAckNotes}
        />

        <div className="flex justify-end gap-3 pt-3 border-t">
          <VortexButton
            variant="secondary"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            onClick={onConfirm}
          >
            Confirmar Atención
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};
