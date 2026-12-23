import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import type {
  EstimateDeliveryDatePayload,
  CreateVolumetricParameterPayload,
  CreateDeliveryLocationQualityPayload,
} from '../../types/modular-engine';

interface EstimateModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: EstimateDeliveryDatePayload;
  onChange: (form: EstimateDeliveryDatePayload) => void;
  onSubmit: (e: React.FormEvent) => Promise<void>;
}

export function EstimateModal({ isOpen, onClose, form, onChange, onSubmit }: EstimateModalProps) {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={t('Estimar Fecha y Ventana SLA de Entrega')}
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Folio de la Orden"
            required
            placeholder="Ej. ORD-2026-9081"
            value={form.orderFolio}
            onChange={(val) => onChange({ ...form, orderFolio: val })}
            className="font-mono"
          />
          <VortexInput
            label={t('Cliente')}
            required
            placeholder="Ej. Trans-Mex Logistics"
            value={form.clientName}
            onChange={(val) => onChange({ ...form, clientName: val })}
          />
        </div>

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Cita Contractual Comprometida"
            type="datetime-local"
            required
            value={form.contractualScheduledDate}
            onChange={(val) => onChange({ ...form, contractualScheduledDate: val })}
          />
          <VortexInput
            label="Fecha Estimada por Telemetría"
            type="datetime-local"
            required
            value={form.estimatedDeliveryDateUtc}
            onChange={(val) => onChange({ ...form, estimatedDeliveryDateUtc: val })}
          />
        </div>

        <VortexInput
          label="Índice de Confianza Metrológica (%)"
          type="number"
          min="0"
          max="100"
          value={form.confidencePercentage}
          onChange={(val) => onChange({ ...form, confidencePercentage: Number(val) || 0 })}
        />

        <VortexInput
          label="Notas de Aseguramiento de Calidad"
          placeholder={t('Ej. Monitoreo satelital activo y verificación en casetas')}
          value={form.qualityAssuranceNotes}
          onChange={(val) => onChange({ ...form, qualityAssuranceNotes: val })}
        />

        <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Calcular SLA
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}

interface VolumetricModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateVolumetricParameterPayload;
  onChange: (form: CreateVolumetricParameterPayload) => void;
  onSubmit: (e: React.FormEvent) => Promise<void>;
}

export function VolumetricModal({ isOpen, onClose, form, onChange, onSubmit }: VolumetricModalProps) {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title="Registrar Parámetro Volumétrico de Tanque"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Código de Parámetro"
            required
            placeholder="Ej. VOL-TANK-01"
            value={form.parameterCode}
            onChange={(val) => onChange({ ...form, parameterCode: val })}
            className="font-mono"
          />
          <VortexSelect
            label="Tipo de Combustible / Fluido"
            value={form.fluidType}
            onChange={(val) => onChange({ ...form, fluidType: val })}
            options={[
              { value: 'DIESEL_ULSD', label: 'Diésel Industrial ULSD' },
              { value: 'GASOLINA_REGULAR', label: 'Gasolina Regular (Magna)' },
              { value: 'GASOLINA_PREMIUM', label: 'Gasolina Premium' },
              { value: 'TURBOSINA_JET_A1', label: 'Turbosina Jet A-1' },
              { value: 'GRADO_ALIMENTICIO', label: 'Líquidos Grado Alimenticio' },
            ]}
          />
        </div>

        <VortexInput
          label="Equipo / Descripción del Tanque"
          required
          value={form.tankEquipmentType}
          onChange={(val) => onChange({ ...form, tankEquipmentType: val })}
        />

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Capacidad Bruta (Litros)"
            type="number"
            required
            value={form.maxGrossCapacityLiters}
            onChange={(val) => onChange({ ...form, maxGrossCapacityLiters: Number(val) || 0 })}
          />
          <VortexInput
            label="Tolerancia de Expansión Térmica (%)"
            type="number"
            step="0.01"
            required
            value={form.expansionTolerancePercentage}
            onChange={(val) => onChange({ ...form, expansionTolerancePercentage: Number(val) || 0 })}
          />
        </div>

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Folio Certificado Calibración"
            required
            placeholder={t('Ej. CERT-EMA-2026-90')}
            value={form.calibrationCertificateFolio}
            onChange={(val) => onChange({ ...form, calibrationCertificateFolio: val })}
            className="font-mono"
          />
          <VortexInput
            label="Laboratorio Metrológico"
            value={form.accreditedLabName}
            onChange={(val) => onChange({ ...form, accreditedLabName: val })}
          />
        </div>

        <VortexCheckbox
          label="Sistema de Recuperación de Vapores Activo (NOM-005)"
          checked={form.vaporRecoverySystemRequired}
          onChange={(checked) => onChange({ ...form, vaporRecoverySystemRequired: checked })}
        />

        <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Guardar Parámetro
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}

interface LocationModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateDeliveryLocationQualityPayload;
  onChange: (form: CreateDeliveryLocationQualityPayload) => void;
  onSubmit: (e: React.FormEvent) => Promise<void>;
}

export function LocationModal({ isOpen, onClose, form, onChange, onSubmit }: LocationModalProps) {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title="Registrar Localidad y Geocerca de Entrega Homologada"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Código de Localidad"
            required
            placeholder="Ej. LOC-CEDIS-GDL"
            value={form.locationCode}
            onChange={(val) => onChange({ ...form, locationCode: val })}
            className="font-mono"
          />
          <VortexInput
            label="Nombre de la Localidad"
            required
            placeholder={t('Ej. CEDIS Guadalajara Central')}
            value={form.locationName}
            onChange={(val) => onChange({ ...form, locationName: val })}
          />
        </div>

        <VortexInput
          label="Dirección Georreferenciada Completa"
          required
          placeholder={t('Ej. Calzada González Gallo 1200, Sector Reforma, Guadalajara, JAL')}
          value={form.fullAddress}
          onChange={(val) => onChange({ ...form, fullAddress: val })}
        />

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Latitud"
            type="number"
            step="0.000001"
            value={form.latitude}
            onChange={(val) => onChange({ ...form, latitude: Number(val) || 0 })}
            className="font-mono"
          />
          <VortexInput
            label="Longitud"
            type="number"
            step="0.000001"
            value={form.longitude}
            onChange={(val) => onChange({ ...form, longitude: Number(val) || 0 })}
            className="font-mono"
          />
        </div>

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Radio de Geocerca (Metros)"
            type="number"
            value={form.geofenceRadiusMeters}
            onChange={(val) => onChange({ ...form, geofenceRadiusMeters: Number(val) || 0 })}
            className="font-mono"
          />
          <VortexInput
            label="SLA de Descarga Estándar (Minutos)"
            type="number"
            value={form.standardUnloadingTimeMinutesSla}
            onChange={(val) => onChange({ ...form, standardUnloadingTimeMinutesSla: Number(val) || 0 })}
          />
        </div>

        <VortexInput
          label="Protocolos Especiales de Acceso / EPP"
          value={form.specialEntryProtocols}
          onChange={(val) => onChange({ ...form, specialEntryProtocols: val })}
        />

        <VortexCheckbox
          label="Exigir EPP Completo y Protocolo de Seguridad en Garita"
          checked={form.requiresSafetyPpeGear}
          onChange={(checked) => onChange({ ...form, requiresSafetyPpeGear: checked })}
        />

        <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Guardar Localidad
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}
