import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import type {
  CreateRetentionPolicyRequest,
  CreateDigitalAttachmentRequest,
} from '../../types/modular-engine';

interface RetentionPolicyModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateRetentionPolicyRequest;
  setForm: React.Dispatch<React.SetStateAction<CreateRetentionPolicyRequest>>;
  onSubmit: (e: React.FormEvent) => Promise<void>;
}

export const RetentionPolicyModal: React.FC<RetentionPolicyModalProps> = ({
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
      title={<>Configuración de Retención y Disposición Legal</>}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Código de Regla"
            required
            placeholder="RET-LEG-10"
            value={form.policyCode}
            onChange={(val) => setForm({ ...form, policyCode: val })}
          />
          <VortexSelect
            label="Disposición Final"
            required
            value={form.finalDispositionMethod}
            onChange={(val) => setForm({ ...form, finalDispositionMethod: val })}
            options={[
              { value: 'DestruccionSegura', label: 'Destrucción Segura' },
              { value: 'ArchivoHistoricoPermanente', label: 'Archivo Histórico Permanente' },
              { value: 'DigitalizacionPermanente', label: 'Digitalización Permanente' },
              { value: 'Reciclaje', label: 'Reciclaje' },
            ]}
          />
        </div>

        <VortexInput
          label="Nombre del Parámetro"
          required
          placeholder="Retención Fiscal y Seguridad 10 Años"
          value={form.policyName}
          onChange={(val) => setForm({ ...form, policyName: val })}
        />

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Años Archivo Activo"
            type="number"
            required
            min={1}
            value={form.activeArchiveYears}
            onChange={(val) => setForm({ ...form, activeArchiveYears: Number(val) })}
          />
          <VortexInput
            label="Años Archivo Inactivo"
            type="number"
            min={0}
            value={form.inactiveArchiveYears}
            onChange={(val) => setForm({ ...form, inactiveArchiveYears: Number(val) })}
          />
        </div>

        <VortexInput
          label="Fundamento Legal"
          value={form.legalBasis}
          onChange={(val) => setForm({ ...form, legalBasis: val })}
        />

        <div className="flex justify-end gap-3 pt-3 border-t">
          <VortexButton type="button" variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="primary">
            Guardar Regla de Retención
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface AttachmentModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateDigitalAttachmentRequest;
  setForm: React.Dispatch<React.SetStateAction<CreateDigitalAttachmentRequest>>;
  onSubmit: (e: React.FormEvent) => Promise<void>;
}

export const AttachmentModal: React.FC<AttachmentModalProps> = ({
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
      title={<>Adjuntar Documento al Expediente Digital</>}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexSelect
            label="Tipo de Entidad"
            required
            value={form.entityType}
            onChange={(val) => setForm({ ...form, entityType: val })}
            options={[
              { value: 'UNIDAD', label: 'Unidad Tracto' },
              { value: 'REMOLQUE', label: 'Remolque / Caja' },
              { value: 'CONTENEDOR', label: 'Contenedor' },
              { value: 'GARANTIA', label: 'Garantía Refacción' },
              { value: 'TRABAJADOR', label: 'Operador' },
            ]}
          />
          <VortexInput
            label="No. Económico / ID"
            required
            placeholder="TR-102"
            value={form.entityId}
            onChange={(val) => setForm({ ...form, entityId: val })}
          />
        </div>

        <VortexInput
          label="Nombre / Tipo del Documento"
          required
          placeholder="Póliza de Seguro de Daños a Terceros"
          value={form.documentTypeName}
          onChange={(val) => setForm({ ...form, documentTypeName: val })}
        />

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="No. Póliza"
            placeholder="POL-AXA-2026-991"
            value={form.policyNumber}
            onChange={(val) => setForm({ ...form, policyNumber: val })}
          />
          <VortexInput
            label="Vigencia (Expiración)"
            type="date"
            value={form.expirationDate || ''}
            onChange={(val) => setForm({ ...form, expirationDate: val })}
          />
        </div>

        <VortexInput
          label="Nombre Archivo Digital"
          required
          placeholder="Poliza_Seguro_TR102_2026.pdf"
          value={form.fileName}
          onChange={(val) => setForm({ ...form, fileName: val })}
        />

        <div className="flex justify-end gap-3 pt-3 border-t">
          <VortexButton type="button" variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="primary">
            Guardar en Expediente
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
