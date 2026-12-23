import React from 'react';
import {
  ValidateProofDocumentPayload,
  ConfigureClientRequirementPayload,
  ManageAttachmentGroupPayload,
  DeliveryProofDocumentDto,
} from '../../types/modular-engine';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';

interface PodDocumentControlActionModalsProps {
  showValidateModal: boolean;
  setShowValidateModal: (val: boolean) => void;
  validateForm: ValidateProofDocumentPayload;
  setValidateForm: React.Dispatch<React.SetStateAction<ValidateProofDocumentPayload>>;
  selectedProof: DeliveryProofDocumentDto | null;
  onValidateProof: (e: React.FormEvent) => Promise<void>;

  showRequirementModal: boolean;
  setShowRequirementModal: (val: boolean) => void;
  reqForm: ConfigureClientRequirementPayload;
  setReqForm: React.Dispatch<React.SetStateAction<ConfigureClientRequirementPayload>>;
  onConfigureRequirement: (e: React.FormEvent) => Promise<void>;

  showGroupModal: boolean;
  setShowGroupModal: (val: boolean) => void;
  groupForm: ManageAttachmentGroupPayload;
  setGroupForm: React.Dispatch<React.SetStateAction<ManageAttachmentGroupPayload>>;
  onManageGroup: (e: React.FormEvent) => Promise<void>;
}

export const PodDocumentControlActionModals: React.FC<PodDocumentControlActionModalsProps> = ({
  showValidateModal,
  setShowValidateModal,
  validateForm,
  setValidateForm,
  selectedProof,
  onValidateProof,
  showRequirementModal,
  setShowRequirementModal,
  reqForm,
  setReqForm,
  onConfigureRequirement,
  showGroupModal,
  setShowGroupModal,
  groupForm,
  setGroupForm,
  onManageGroup,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showValidateModal}
        onClose={() => setShowValidateModal(false)}
        title={t('Dictamen de Auditoría de Evidencia')}
        maxWidthClass="max-w-2xl"
      >
        <form onSubmit={onValidateProof} className="space-y-4">
          {selectedProof && (
            <div className="p-3 rounded-lg bg-[var(--vtx-bgSubtle)] border border-[var(--vtx-borderDefault)] text-xs space-y-1">
              <div>
                <span className="font-semibold text-[var(--vtx-textPrimary)]">Archivo:</span>{' '}
                {selectedProof.fileName}
              </div>
              <div>
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{t('Tipo:')}</span>{' '}
                {selectedProof.documentType}
              </div>
              <div>
                <span className="font-semibold text-[var(--vtx-textPrimary)]">Control:</span>{' '}
                <span className="font-mono text-[10px]">
                  {selectedProof.sha256Checksum?.substring(0, 16)}...
                </span>
              </div>
            </div>
          )}
          <VortexSelect
            label="Dictamen Operativo *"
            value={String(validateForm.status)}
            onChange={(val) => setValidateForm({ ...validateForm, status: Number(val) })}
            options={[
              { value: '1', label: 'VALIDADO CONFORME' },
              { value: '2', label: 'RECHAZADO' },
              { value: '3', label: 'CON DISCREPANCIA / OBSERVACION' },
            ]}
          />
          <div className="space-y-2">
            <VortexCheckbox
              label="Sello de cliente verificado y legible"
              checked={validateForm.hasCustomerStamp}
              onChange={(c) => setValidateForm({ ...validateForm, hasCustomerStamp: c })}
            />
            <VortexCheckbox
              label="Firma de acuse cotejada"
              checked={validateForm.hasCustomerSignature}
              onChange={(c) => setValidateForm({ ...validateForm, hasCustomerSignature: c })}
            />
          </div>
          <VortexTextarea
            label="Observaciones o Motivo de Rechazo"
            rows={2}
            placeholder={t('Detalle observaciones de auditoría...')}
            value={validateForm.discrepancyNotes}
            onChange={(val) => setValidateForm({ ...validateForm, discrepancyNotes: val })}
          />
          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setShowValidateModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Registrar Dictamen
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showRequirementModal}
        onClose={() => setShowRequirementModal(false)}
        title={t('Configurar Requisito Documental de Cliente')}
        maxWidthClass="max-w-2xl"
      >
        <form onSubmit={onConfigureRequirement} className="space-y-4">
          <VortexInput
            label="Razón Social del Cliente *"
            required
            placeholder="Ej. WALMART MEXICO"
            value={reqForm.clientName}
            onChange={(val) => setReqForm({ ...reqForm, clientName: val })}
          />
          <div className="grid grid-cols-2 gap-3">
            <VortexSelect
              label="Tipo Documento *"
              value={String(reqForm.documentType)}
              onChange={(val) => setReqForm({ ...reqForm, documentType: Number(val) })}
              options={[
                { value: '0', label: 'CARTA PORTE' },
                { value: '1', label: 'REMISION SELLADA' },
                { value: '2', label: 'TICKET BASCULA' },
                { value: '3', label: 'FOTO DESCARGA' },
                { value: '4', label: 'ACTA MERMA' },
                { value: '5', label: 'HOJA INSPECCION' },
                { value: '6', label: 'OTRO' },
              ]}
            />
            <VortexInput
              label="Convenio (Opcional)"
              placeholder="CONV-2026"
              value={reqForm.agreementFolio}
              onChange={(val) => setReqForm({ ...reqForm, agreementFolio: val })}
            />
          </div>
          <VortexInput
            label="Nombre Descriptivo del Requisito *"
            required
            placeholder={t('Ej. Remisión con sello de Cedis')}
            value={reqForm.requirementName}
            onChange={(val) => setReqForm({ ...reqForm, requirementName: val })}
          />
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Ventana Entrega (Horas)"
              type="number"
              value={reqForm.maxDeliveryWindowHours}
              onChange={(val) => setReqForm({ ...reqForm, maxDeliveryWindowHours: Number(val) })}
            />
            <VortexInput
              label="Copias Físicas"
              type="number"
              value={reqForm.physicalCopiesCount}
              onChange={(val) => setReqForm({ ...reqForm, physicalCopiesCount: Number(val) })}
            />
          </div>
          <div className="space-y-2 pt-1 border-t border-[var(--vtx-borderDefault)]">
            <VortexCheckbox
              label="Bloquea facturación si no está aprobado"
              checked={reqForm.isMandatoryForBilling}
              onChange={(c) => setReqForm({ ...reqForm, isMandatoryForBilling: c })}
            />
            <VortexCheckbox
              label="Requiere sello legible del cliente"
              checked={reqForm.requiresCustomerSeal}
              onChange={(c) => setReqForm({ ...reqForm, requiresCustomerSeal: c })}
            />
            <VortexCheckbox
              label="Requiere firma de recibido"
              checked={reqForm.requiresSignature}
              onChange={(c) => setReqForm({ ...reqForm, requiresSignature: c })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setShowRequirementModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Requisito
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showGroupModal}
        onClose={() => setShowGroupModal(false)}
        title="Registrar Grupo de Documentos Adjuntos"
        maxWidthClass="max-w-2xl"
      >
        <form onSubmit={onManageGroup} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Código del Grupo *"
              required
              placeholder="GRP-POD"
              value={groupForm.groupCode}
              onChange={(val) => setGroupForm({ ...groupForm, groupCode: val })}
            />
            <VortexSelect
              label="Ámbito *"
              value={groupForm.appliesTo}
              onChange={(val) => setGroupForm({ ...groupForm, appliesTo: val })}
              options={[
                { value: 'VIAJES', label: 'VIAJES' },
                { value: 'PEDIDOS', label: 'PEDIDOS' },
                { value: 'PROVEEDORES', label: 'PROVEEDORES' },
                { value: 'UNIDADES', label: 'UNIDADES' },
              ]}
            />
          </div>
          <VortexInput
            label="Nombre del Grupo *"
            required
            placeholder={t('Ej. Evidencias de Entrega y Acuses')}
            value={groupForm.groupName}
            onChange={(val) => setGroupForm({ ...groupForm, groupName: val })}
          />
          <VortexTextarea
            label={t('Descripción')}
            rows={2}
            placeholder={t('Finalidad del grupo de evidencias...')}
            value={groupForm.description}
            onChange={(val) => setGroupForm({ ...groupForm, description: val })}
          />
          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setShowGroupModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Grupo
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
