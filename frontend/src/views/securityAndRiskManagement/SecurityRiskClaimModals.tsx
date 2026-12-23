import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
  useVortexTheme, useVortexI18n,
} from '../../components/vortex';
import {
  AccidentClaimRecordItem,
  CreateAccidentClaimPayload,
  UpdateAccidentClaimStatusPayload,
} from '../../types/modular-engine';
import {
  incidentTypeOptions,
  severityOptions,
  companyAtFaultOptions,
  claimStatusOptions,
  equipmentStatusOptions,
} from './types';

interface CreateClaimModalProps {
  isOpen: boolean;
  onClose: () => void;
  newClaim: CreateAccidentClaimPayload;
  setNewClaim: React.Dispatch<React.SetStateAction<CreateAccidentClaimPayload>>;
  onSubmit: (e: React.FormEvent) => Promise<void>;
  loading: boolean;
}

export const CreateClaimModal: React.FC<CreateClaimModalProps> = ({
  isOpen,
  onClose,
  newClaim,
  setNewClaim,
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
      title={<>Registrar Reporte de Siniestro / Accidente</>}
      maxWidthClass="max-w-2xl"
    >
      <form onSubmit={onSubmit} className="space-y-4 mt-4">
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>No. Siniestro Aseguradora</label>
            <VortexInput
              required
              value={newClaim.insuranceClaimNumber}
              onChange={(val) => setNewClaim({ ...newClaim, insuranceClaimNumber: String(val) })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>{t('Compañía Aseguradora')}</label>
            <VortexInput
              required
              value={newClaim.insuranceCompany}
              onChange={(val) => setNewClaim({ ...newClaim, insuranceCompany: String(val) })}
            />
          </div>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Económico Tracto</label>
            <VortexInput
              required
              value={newClaim.tractorEconomicNumber}
              onChange={(val) => setNewClaim({ ...newClaim, tractorEconomicNumber: String(val) })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Económico Remolque</label>
            <VortexInput
              value={newClaim.trailer1EconomicNumber || ''}
              onChange={(val) => setNewClaim({ ...newClaim, trailer1EconomicNumber: String(val) })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>{t('Nombre Operador')}</label>
            <VortexInput
              required
              value={newClaim.operatorName}
              onChange={(val) => setNewClaim({ ...newClaim, operatorName: String(val) })}
            />
          </div>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Tipo de Siniestro</label>
            <VortexSelect
              value={newClaim.incidentType}
              options={incidentTypeOptions}
              onChange={(val) => setNewClaim({ ...newClaim, incidentType: String(val) })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>{t('Severidad')}</label>
            <VortexSelect
              value={newClaim.severity}
              options={severityOptions}
              onChange={(val) => setNewClaim({ ...newClaim, severity: String(val) })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>¿Culpa de la Empresa?</label>
            <VortexSelect
              value={newClaim.isCompanyAtFault ? 'YES' : 'NO'}
              options={companyAtFaultOptions}
              onChange={(val) => setNewClaim({ ...newClaim, isCompanyAtFault: val === 'YES' })}
            />
          </div>
        </div>

        <div>
          <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Lugar y Descripción del Hecho</label>
          <VortexInput
            required
            value={newClaim.locationDescription}
            onChange={(val) => setNewClaim({ ...newClaim, locationDescription: String(val) })}
          />
        </div>

        <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Grúa ($ MXN)</label>
            <VortexInput
              type="number"
              step={0.01}
              value={newClaim.towingCostMxn}
              onChange={(val) => setNewClaim({ ...newClaim, towingCostMxn: Number(val) })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Infracciones ($ MXN)</label>
            <VortexInput
              type="number"
              step={0.01}
              value={newClaim.trafficFinesCostMxn}
              onChange={(val) => setNewClaim({ ...newClaim, trafficFinesCostMxn: Number(val) })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Taller ($ MXN)</label>
            <VortexInput
              type="number"
              step={0.01}
              value={newClaim.maintenanceRepairCostMxn}
              onChange={(val) => setNewClaim({ ...newClaim, maintenanceRepairCostMxn: Number(val) })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Deducible ($ MXN)</label>
            <VortexInput
              type="number"
              step={0.01}
              value={newClaim.insuranceDeductibleCostMxn}
              onChange={(val) => setNewClaim({ ...newClaim, insuranceDeductibleCostMxn: Number(val) })}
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
            variant="danger"
            loading={loading} disabled={loading}
          >
            Guardar Siniestro
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface UpdateClaimStatusModalProps {
  isOpen: boolean;
  onClose: () => void;
  claim: AccidentClaimRecordItem | null;
  form: UpdateAccidentClaimStatusPayload;
  setForm: React.Dispatch<React.SetStateAction<UpdateAccidentClaimStatusPayload>>;
  onSubmit: (e: React.FormEvent) => Promise<void>;
  loading: boolean;
}

export const UpdateClaimStatusModal: React.FC<UpdateClaimStatusModalProps> = ({
  isOpen,
  onClose,
  claim,
  form,
  setForm,
  onSubmit,
  loading,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  if (!isOpen || !claim) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Actualizar Estatus Siniestro {claim.folio}</>}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4 mt-4">
        <div>
          <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Nuevo Estatus del Siniestro</label>
          <VortexSelect
            value={form.status}
            options={claimStatusOptions}
            onChange={(val) => setForm({ ...form, status: String(val) })}
          />
        </div>

        <div>
          <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Estatus Operativo del Tractocamión</label>
          <VortexSelect
            value={form.statusTractorEquipment}
            options={equipmentStatusOptions}
            onChange={(val) => setForm({ ...form, statusTractorEquipment: String(val) })}
          />
        </div>

        <div>
          <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Notas Periciales / Dictamen</label>
          <VortexTextarea
            rows={3}
            value={form.notes}
            onChange={(val) => setForm({ ...form, notes: String(val) })}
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
            variant="danger"
            loading={loading} disabled={loading}
          >
            Actualizar Estatus
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
