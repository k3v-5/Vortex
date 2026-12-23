import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  useVortexTheme, useVortexI18n,
} from '../../components/vortex';
import {
  CommercialCustomerIncidentDto,
  RegisterCommercialCustomerIncidentPayload,
  ResolveCommercialCustomerIncidentPayload,
} from '../../types/modular-engine';

interface IncidentModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: RegisterCommercialCustomerIncidentPayload;
  setForm: React.Dispatch<
    React.SetStateAction<RegisterCommercialCustomerIncidentPayload>
  >;
  onSubmit: (e: React.FormEvent) => void;
}

export const CommercialIncidentModal: React.FC<IncidentModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <VortexModal isOpen={isOpen} onClose={onClose} title="Reportar Incidencia con Cliente">
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Folio Incidencia
            </label>
            <VortexInput
              required
              value={form.incidentFolio}
              onChange={(val) => setForm({ ...form, incidentFolio: val })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              
              {t('Cliente')}
            </label>
            <VortexInput
              required
              value={form.customerName}
              onChange={(val) => setForm({ ...form, customerName: val })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              
              {t('ID Cliente')}
            </label>
            <VortexInput
              type="number"
              min={1}
              required
              value={String(form.customerId)}
              onChange={(val) => setForm({ ...form, customerId: Number(val) || 0 })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Folio Viaje Asociado
            </label>
            <VortexInput
              value={form.travelFolio}
              onChange={(val) => setForm({ ...form, travelFolio: val })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Monto Reclamado ($)
            </label>
            <VortexInput
              type="number"
              value={form.claimAmount}
              onChange={(val) => setForm({ ...form, claimAmount: parseFloat(val) || 0 })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              
              {t('Tipo de Incidencia')}
            </label>
            <VortexSelect
              value={form.incidentType}
              onChange={(val) => setForm({ ...form, incidentType: val })}
              options={[
                { value: 'MERMA_O_DANO', label: 'Merma o Daño de Mercancía' },
                { value: 'RETRASO_CRITICO', label: 'Retraso Crítico en Cita' },
                { value: 'DOCUMENTACION_ERRONEA', label: 'Documentación / Carta Porte Errónea' },
                { value: 'SINIESTRO', label: 'Siniestro / Accidente en Tránsito' },
              ]}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              
              {t('Severidad')}
            </label>
            <VortexSelect
              value={form.severity}
              onChange={(val) => setForm({ ...form, severity: val })}
              options={[
                { value: 'BAJA', label: 'Baja' },
                { value: 'MEDIA', label: 'Media' },
                { value: 'ALTA', label: 'Alta' },
              ]}
            />
          </div>
        </div>
        <div>
          <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
            Descripción de los Hechos
          </label>
          <VortexTextarea
            rows={3}
            required
            value={form.description}
            onChange={(val) => setForm({ ...form, description: val })}
          />
        </div>
        <div className="flex justify-end gap-2 pt-2">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            
            {t('Registrar Incidencia')}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface ResolveIncidentModalProps {
  isOpen: boolean;
  onClose: () => void;
  selectedIncident: CommercialCustomerIncidentDto | null;
  form: ResolveCommercialCustomerIncidentPayload;
  setForm: React.Dispatch<
    React.SetStateAction<ResolveCommercialCustomerIncidentPayload>
  >;
  onSubmit: (e: React.FormEvent) => void;
}

export const CommercialResolveIncidentModal: React.FC<ResolveIncidentModalProps> = ({
  isOpen,
  onClose,
  selectedIncident,
  form,
  setForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={`Resolución de Incidencia - ${selectedIncident?.incidentFolio || ''}`}
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div>
          <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
            Monto Indemnización Acordada ($)
          </label>
          <VortexInput
            type="number"
            value={form.indemnificationAgreedAmount}
            onChange={(val) =>
              setForm({ ...form, indemnificationAgreedAmount: parseFloat(val) || 0 })
            }
          />
        </div>
        <div>
          <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
            Estatus de Resolución
          </label>
          <VortexSelect
            value={form.status}
            onChange={(val) => setForm({ ...form, status: val })}
            options={[
              { value: 'CONCILIADO', label: 'Conciliado (Acuerdo Aceptado)' },
              { value: 'RECHAZADO', label: 'Rechazado (Improcedente)' },
              { value: 'EN_NEGOCIACION', label: 'En Negociación Continua' },
            ]}
          />
        </div>
        <div>
          <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
            Notas y Minuta de Acuerdo
          </label>
          <VortexTextarea
            rows={3}
            required
            value={form.resolutionNotes}
            onChange={(val) => setForm({ ...form, resolutionNotes: val })}
          />
        </div>
        <div className="flex justify-end gap-2 pt-2">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Cerrar Incidencia
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
