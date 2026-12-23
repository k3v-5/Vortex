import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexButton,
  VortexSpinner, useVortexI18n,
} from '../../components/vortex';
import type {
  CreateBeneficiaryContactRequest,
  CreateBeneficiaryDocumentRequest,
} from '../../types/modular-engine';

interface BeneficiaryAddContactModalProps {
  tokens: any;
  isOpen: boolean;
  onClose: () => void;
  newContact: CreateBeneficiaryContactRequest;
  setNewContact: React.Dispatch<React.SetStateAction<CreateBeneficiaryContactRequest>>;
  onSubmit: (e: React.FormEvent) => Promise<void>;
  actionLoading: boolean;
}

export const BeneficiaryAddContactModal: React.FC<BeneficiaryAddContactModalProps> = ({
  tokens,
  isOpen,
  onClose,
  newContact,
  setNewContact,
  onSubmit,
  actionLoading,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      tokens={tokens}
      isOpen={isOpen}
      onClose={onClose}
      title="Registrar Contacto o Apoderado"
      subtitle={t('Directorio de enlaces comerciales, ejecutivos de cuenta y apoderados legales.')}
      maxWidthClass="max-w-xl"
    >
      <form onSubmit={onSubmit} className="space-y-3">
        <div>
          <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Nombre Completo *</label>
          <VortexInput
            required
            value={newContact.fullName}
            onChange={(v) => setNewContact({ ...newContact, fullName: v })}
          />
        </div>
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Puesto / Cargo *</label>
            <VortexInput
              required
              value={newContact.jobTitle}
              onChange={(v) => setNewContact({ ...newContact, jobTitle: v })}
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Departamento')}</label>
            <VortexSelect
              value={newContact.department}
              onChange={(v) => setNewContact({ ...newContact, department: v })}
              options={[
                { value: 'PAGOS', label: 'Pagos y Cobranza' },
                { value: 'VENTAS', label: 'Ventas / Comercial' },
                { value: 'OPERACIONES', label: 'Tráfico y Operaciones' },
                { value: 'DIRECCION', label: 'Dirección / Representación Legal' },
              ]}
            />
          </div>
        </div>
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Correo Electrónico *</label>
            <VortexInput
              type="email"
              required
              value={newContact.email}
              onChange={(v) => setNewContact({ ...newContact, email: v })}
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Teléfono Directo *</label>
            <VortexInput
              required
              value={newContact.phone}
              onChange={(v) => setNewContact({ ...newContact, phone: v })}
            />
          </div>
        </div>
        <div className="flex items-center gap-4 pt-1">
          <VortexCheckbox
            checked={newContact.isLegalRepresentative}
            onChange={(c) => setNewContact({ ...newContact, isLegalRepresentative: c })}
            label="Es Apoderado Legal"
          />
          <VortexCheckbox
            checked={newContact.receivesPaymentNotifications}
            onChange={(c) => setNewContact({ ...newContact, receivesPaymentNotifications: c })}
            label="Notificar Dispersiones"
          />
        </div>
        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="ghost" size="sm" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" size="sm" type="submit" disabled={actionLoading}>
            {actionLoading ? <VortexSpinner /> : 'Guardar Contacto'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface BeneficiaryAddDocModalProps {
  tokens: any;
  isOpen: boolean;
  onClose: () => void;
  newDocument: CreateBeneficiaryDocumentRequest;
  setNewDocument: React.Dispatch<React.SetStateAction<CreateBeneficiaryDocumentRequest>>;
  onSubmit: (e: React.FormEvent) => Promise<void>;
  actionLoading: boolean;
}

export const BeneficiaryAddDocModal: React.FC<BeneficiaryAddDocModalProps> = ({
  tokens,
  isOpen,
  onClose,
  newDocument,
  setNewDocument,
  onSubmit,
  actionLoading,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      tokens={tokens}
      isOpen={isOpen}
      onClose={onClose}
      title={t('Cargar Documento al Expediente')}
      subtitle={t('Adjuntar constancias fiscales, carátulas bancarias o contratos del beneficiario.')}
      maxWidthClass="max-w-xl"
    >
      <form onSubmit={onSubmit} className="space-y-3">
        <div>
          <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Tipo de Documento *</label>
          <VortexSelect
            value={newDocument.documentType}
            onChange={(v) => setNewDocument({ ...newDocument, documentType: v })}
            options={[
              { value: 'SAT_CONSTANCIA', label: 'Constancia de Situación Fiscal SAT' },
              { value: 'OPINION_32D', label: 'Opinión de Cumplimiento SAT 32-D' },
              { value: 'CARATULA_BANCARIA', label: 'Carátula de Estado de Cuenta Bancario' },
              { value: 'ACTA_CONSTITUTIVA', label: 'Acta Constitutiva y Poder Notarial' },
              { value: 'CONTRATO', label: 'Contrato de Servicios de Transporte' },
            ]}
          />
        </div>
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Folio / Referencia *</label>
            <VortexInput
              required
              placeholder="CSF-2026-001"
              value={newDocument.documentFolio}
              onChange={(v) => setNewDocument({ ...newDocument, documentFolio: v })}
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Nombre de Archivo *</label>
            <VortexInput
              required
              placeholder="constancia_sat.pdf"
              value={newDocument.fileName}
              onChange={(v) =>
                setNewDocument({ ...newDocument, fileName: v, filePath: `/storage/${v}` })
              }
            />
          </div>
        </div>
        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="ghost" size="sm" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" size="sm" type="submit" disabled={actionLoading}>
            {actionLoading ? <VortexSpinner /> : 'Adjuntar Documento'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
