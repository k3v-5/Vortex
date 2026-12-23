import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import {
  CreateEmployeeTerminationRequest,
  CreateEmployeeTerminationCauseRequest,
  EmployeeTerminationCauseDto,
} from '../../types/modular-engine';

interface CreateTerminationRequestModalProps {
  isOpen: boolean;
  onClose: () => void;
  requestForm: CreateEmployeeTerminationRequest;
  setRequestForm: React.Dispatch<React.SetStateAction<CreateEmployeeTerminationRequest>>;
  causes: EmployeeTerminationCauseDto[];
  onSubmit: (e: React.FormEvent) => void;
  tokens: any;
}

export const CreateTerminationRequestModal: React.FC<CreateTerminationRequestModalProps> = ({
  isOpen,
  onClose,
  requestForm,
  setRequestForm,
  causes,
  onSubmit,
  tokens,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Registrar Solicitud Formal de Baja</>}
      maxWidthClass="max-w-xl"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-sm">
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Código Empleado</label>
            <VortexInput
              required
              value={requestForm.employeeCode}
              onChange={(val) => setRequestForm({ ...requestForm, employeeCode: String(val) })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>{t('Nombre Completo')}</label>
            <VortexInput
              required
              value={requestForm.employeeFullName}
              onChange={(val) => setRequestForm({ ...requestForm, employeeFullName: String(val) })}
            />
          </div>
        </div>
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>{t('Departamento')}</label>
            <VortexInput
              required
              value={requestForm.departmentName}
              onChange={(val) => setRequestForm({ ...requestForm, departmentName: String(val) })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>{t('Puesto')}</label>
            <VortexInput
              required
              value={requestForm.positionTitle}
              onChange={(val) => setRequestForm({ ...requestForm, positionTitle: String(val) })}
            />
          </div>
        </div>
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Fecha Ingreso</label>
            <VortexInput
              type="date"
              required
              value={requestForm.hireDate}
              onChange={(val) => setRequestForm({ ...requestForm, hireDate: String(val) })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Fecha Baja</label>
            <VortexInput
              type="date"
              required
              value={requestForm.terminationDate}
              onChange={(val) => setRequestForm({ ...requestForm, terminationDate: String(val) })}
            />
          </div>
        </div>
        <div>
          <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Causa de Baja</label>
          <VortexSelect
            value={requestForm.terminationCauseId}
            options={causes.map((c) => ({ value: c.id, label: `${c.code} - ${c.description}` }))}
            onChange={(val) => setRequestForm({ ...requestForm, terminationCauseId: Number(val) })}
          />
        </div>
        <div>
          <VortexCheckbox
            label="Activos de la empresa devueltos conforme a checklist (unidad, celular, herramientas, credencial)"
            checked={requestForm.assetsReturned}
            onChange={(checked) => setRequestForm({ ...requestForm, assetsReturned: checked })}
          />
        </div>
        <div>
          <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Notas de Entrega de Equipo</label>
          <VortexTextarea
            rows={2}
            value={requestForm.assetsChecklistNotes}
            onChange={(val) => setRequestForm({ ...requestForm, assetsChecklistNotes: String(val) })}
          />
        </div>
        <div className="flex justify-end gap-2 pt-3 border-t" style={{ borderColor: tokens.borderDefault }}>
          <VortexButton type="button" variant="ghost" onClick={onClose}>{t('Cancelar')}</VortexButton>
          <VortexButton type="submit" variant="primary">Registrar Solicitud</VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface CreateTerminationCauseModalProps {
  isOpen: boolean;
  onClose: () => void;
  causeForm: CreateEmployeeTerminationCauseRequest;
  setCauseForm: React.Dispatch<React.SetStateAction<CreateEmployeeTerminationCauseRequest>>;
  onSubmit: (e: React.FormEvent) => void;
  tokens: any;
}

export const CreateTerminationCauseModal: React.FC<CreateTerminationCauseModalProps> = ({
  isOpen,
  onClose,
  causeForm,
  setCauseForm,
  onSubmit,
  tokens,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Crear Causa de Baja LFT</>}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-sm">
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Código (Ej. MUTUO_ACU)</label>
            <VortexInput
              required
              value={causeForm.code}
              onChange={(val) => setCauseForm({ ...causeForm, code: String(val).toUpperCase() })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Fundamento Legal LFT</label>
            <VortexInput
              required
              placeholder={t('Ej. Art. 53 Fracc. I LFT')}
              value={causeForm.legalBasisLft}
              onChange={(val) => setCauseForm({ ...causeForm, legalBasisLft: String(val) })}
            />
          </div>
        </div>
        <div>
          <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>{t('Descripción')}</label>
          <VortexInput
            required
            value={causeForm.description}
            onChange={(val) => setCauseForm({ ...causeForm, description: String(val) })}
          />
        </div>
        <div className="space-y-2 pt-2">
          <VortexCheckbox
            label="Es Renuncia Voluntaria (proporcionales sin indemnización constitucional)"
            checked={causeForm.isVoluntaryResignation}
            onChange={(checked) => setCauseForm({ ...causeForm, isVoluntaryResignation: checked })}
          />
          <VortexCheckbox
            label="Aplica Indemnización Constitucional (90 días Art. 48 + 20 días/año Art. 50)"
            checked={causeForm.requiresSeveranceIndemnity}
            onChange={(checked) => setCauseForm({ ...causeForm, requiresSeveranceIndemnity: checked })}
          />
          <VortexCheckbox
            label="Aplica Prima de Antigüedad Art. 162 sin importar antigüedad de 15 años"
            checked={causeForm.requiresSeniorityPremium}
            onChange={(checked) => setCauseForm({ ...causeForm, requiresSeniorityPremium: checked })}
          />
        </div>
        <div className="flex justify-end gap-2 pt-3 border-t" style={{ borderColor: tokens.borderDefault }}>
          <VortexButton type="button" variant="ghost" onClick={onClose}>{t('Cancelar')}</VortexButton>
          <VortexButton type="submit" variant="primary">Crear Causa</VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
