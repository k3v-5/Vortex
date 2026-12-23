import React from 'react';
import { AlertTriangle } from 'lucide-react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
  useVortexTheme, useVortexI18n,
} from '../../components/vortex';
import {
  RemoteEngineCutProtocolItem,
  CreateSecurityEscortPayload,
  RequestEngineCutPayload,
} from '../../types/modular-engine';
import {
  nightTravelOptions,
  escortTypeOptions,
  highRiskCorridorOptions,
  triggerReasonOptions,
  executionTypeOptions,
} from './types';

interface CreateEscortModalProps {
  isOpen: boolean;
  onClose: () => void;
  newEscort: CreateSecurityEscortPayload;
  setNewEscort: React.Dispatch<React.SetStateAction<CreateSecurityEscortPayload>>;
  onSubmit: (e: React.FormEvent) => Promise<void>;
  loading: boolean;
}

export const CreateEscortModal: React.FC<CreateEscortModalProps> = ({
  isOpen,
  onClose,
  newEscort,
  setNewEscort,
  onSubmit,
  loading,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Programar Misión de Custodia Patrimonial</>}
      maxWidthClass="max-w-2xl"
    >
      <form onSubmit={onSubmit} className="space-y-4 mt-4">
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Cliente Solicitante</label>
            <VortexInput
              value={newEscort.customerName}
              onChange={(val) => setNewEscort({ ...newEscort, customerName: String(val) })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Valor de la Carga ($ MXN)</label>
            <VortexInput
              type="number"
              step={0.01}
              value={newEscort.cargoValueMxn}
              onChange={(val) => setNewEscort({ ...newEscort, cargoValueMxn: Number(val) })}
            />
          </div>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Tracto</label>
            <VortexInput
              required
              value={newEscort.tractorEconomicNumber}
              onChange={(val) => setNewEscort({ ...newEscort, tractorEconomicNumber: String(val) })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>{t('Remolque')}</label>
            <VortexInput
              value={newEscort.trailerEconomicNumber}
              onChange={(val) => setNewEscort({ ...newEscort, trailerEconomicNumber: String(val) })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>¿Tránsito Nocturno?</label>
            <VortexSelect
              value={newEscort.isNightTravel ? 'YES' : 'NO'}
              options={nightTravelOptions}
              onChange={(val) => setNewEscort({ ...newEscort, isNightTravel: val === 'YES' })}
            />
          </div>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Modalidad de Custodia</label>
            <VortexSelect
              value={newEscort.escortType}
              options={escortTypeOptions}
              onChange={(val) => setNewEscort({ ...newEscort, escortType: String(val) })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Corredor de Alto Riesgo</label>
            <VortexSelect
              value={newEscort.highRiskCorridorName}
              options={highRiskCorridorOptions}
              onChange={(val) => setNewEscort({ ...newEscort, highRiskCorridorName: String(val) })}
            />
          </div>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Proveedor Seguridad</label>
            <VortexInput
              value={newEscort.securityVendorName}
              onChange={(val) => setNewEscort({ ...newEscort, securityVendorName: String(val) })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Oficial a Cargo</label>
            <VortexInput
              value={newEscort.leadOfficerName}
              onChange={(val) => setNewEscort({ ...newEscort, leadOfficerName: String(val) })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Teléfono Contacto</label>
            <VortexInput
              value={newEscort.leadOfficerPhone}
              onChange={(val) => setNewEscort({ ...newEscort, leadOfficerPhone: String(val) })}
            />
          </div>
        </div>

        <div className="flex justify-end gap-2 pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
          <VortexButton
            type="button"
            variant="ghost"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            type="submit"
            variant="primary"
            loading={loading} disabled={loading}
          >
            Programar Misión
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface RequestEngineCutModalProps {
  isOpen: boolean;
  onClose: () => void;
  newEngineCut: RequestEngineCutPayload;
  setNewEngineCut: React.Dispatch<React.SetStateAction<RequestEngineCutPayload>>;
  onSubmit: (e: React.FormEvent) => Promise<void>;
  loading: boolean;
}

export const RequestEngineCutModal: React.FC<RequestEngineCutModalProps> = ({
  isOpen,
  onClose,
  newEngineCut,
  setNewEngineCut,
  onSubmit,
  loading,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Ejecutar Protocolo de Paro de Motor Remoto IoT</>}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4 mt-4">
        <div>
          <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Unidad Tracto a Inmovilizar</label>
          <VortexInput
            required
            value={newEngineCut.tractorEconomicNumber}
            onChange={(val) => setNewEngineCut({ ...newEngineCut, tractorEconomicNumber: String(val) })}
          />
        </div>

        <div>
          <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Disparador de Alerta / Motivo</label>
          <VortexSelect
            value={newEngineCut.triggerReason}
            options={triggerReasonOptions}
            onChange={(val) => setNewEngineCut({ ...newEngineCut, triggerReason: String(val) })}
          />
        </div>

        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Velocidad Actual (km/h)</label>
            <VortexInput
              type="number"
              step={0.1}
              value={newEngineCut.currentSpeedKmH}
              onChange={(val) => setNewEngineCut({ ...newEngineCut, currentSpeedKmH: Number(val) })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Tipo de Ejecución</label>
            <VortexSelect
              value={newEngineCut.executionType}
              options={executionTypeOptions}
              onChange={(val) => setNewEngineCut({ ...newEngineCut, executionType: String(val) })}
            />
          </div>
        </div>

        <div>
          <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Ubicación Actual de Corte</label>
          <VortexInput
            value={newEngineCut.locationDescription}
            onChange={(val) => setNewEngineCut({ ...newEngineCut, locationDescription: String(val) })}
          />
        </div>

        <div className="p-3 bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)] rounded-xl text-xs text-[var(--vtx-semanticWarnText)]">
          <p className="font-semibold flex items-center gap-1">
            <AlertTriangle className="w-4 h-4 text-[var(--vtx-semanticWarnText)]" />
            Aviso de Seguridad Vial:
          </p>
          <p className="mt-1">
            En Transporte Estándar (SICT), la unidad debe circular a ≤ 30 km/h para evitar accidentes en autopista. En Logística Especializada (Seguridad), Jammer o SOS permite corte de emergencia inmediato.
          </p>
        </div>

        <div className="flex justify-end gap-2 pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
          <VortexButton
            type="button"
            variant="ghost"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            type="submit"
            variant="primary"
            loading={loading} disabled={loading}
          >
            Confirmar Paro Remoto
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface RestoreEngineCutModalProps {
  isOpen: boolean;
  onClose: () => void;
  selectedEngineCut: RemoteEngineCutProtocolItem | null;
  restoreReason: string;
  setRestoreReason: (reason: string) => void;
  onSubmit: (e: React.FormEvent) => Promise<void>;
  loading: boolean;
}

export const RestoreEngineCutModal: React.FC<RestoreEngineCutModalProps> = ({
  isOpen,
  onClose,
  selectedEngineCut,
  restoreReason,
  setRestoreReason,
  onSubmit,
  loading,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  if (!isOpen || !selectedEngineCut) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Restablecer Motor Tracto {selectedEngineCut.tractorEconomicNumber}</>}
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-4 mt-4">
        <div>
          <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Motivo de Desactivación del Bloqueo</label>
          <VortexTextarea
            rows={3}
            required
            value={restoreReason}
            onChange={(val) => setRestoreReason(String(val))}
          />
        </div>

        <div className="flex justify-end gap-2 pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
          <VortexButton
            type="button"
            variant="ghost"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            type="submit"
            variant="primary"
            loading={loading} disabled={loading}
          >
            Desactivar Bloqueo
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
