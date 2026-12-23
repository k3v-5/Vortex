import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import type {
  UploadVaultDocumentRequest,
  CreateConceptGroupRequest,
  SetClientFrequencyRequest,
} from '../../types/modular-engine';

interface AdvancedBillingVaultAndConfigModalsProps {
  isUploadVaultModalOpen: boolean;
  setIsUploadVaultModalOpen: (open: boolean) => void;
  vaultForm: UploadVaultDocumentRequest;
  setVaultForm: React.Dispatch<React.SetStateAction<UploadVaultDocumentRequest>>;
  handleUploadVault: (e: React.FormEvent) => Promise<void>;
  isNewGroupModalOpen: boolean;
  setIsNewGroupModalOpen: (open: boolean) => void;
  groupForm: CreateConceptGroupRequest;
  setGroupForm: React.Dispatch<React.SetStateAction<CreateConceptGroupRequest>>;
  handleCreateGroup: (e: React.FormEvent) => Promise<void>;
  isNewFrequencyModalOpen: boolean;
  setIsNewFrequencyModalOpen: (open: boolean) => void;
  frequencyForm: SetClientFrequencyRequest;
  setFrequencyForm: React.Dispatch<React.SetStateAction<SetClientFrequencyRequest>>;
  handleSetFrequency: (e: React.FormEvent) => Promise<void>;
}

export const AdvancedBillingVaultAndConfigModals: React.FC<AdvancedBillingVaultAndConfigModalsProps> = ({
  isUploadVaultModalOpen,
  setIsUploadVaultModalOpen,
  vaultForm,
  setVaultForm,
  handleUploadVault,
  isNewGroupModalOpen,
  setIsNewGroupModalOpen,
  groupForm,
  setGroupForm,
  handleCreateGroup,
  isNewFrequencyModalOpen,
  setIsNewFrequencyModalOpen,
  frequencyForm,
  setFrequencyForm,
  handleSetFrequency,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={isUploadVaultModalOpen}
        onClose={() => setIsUploadVaultModalOpen(false)}
        title="Subir Comprobante a Bóveda Fiscal Digital"
      >
        <form onSubmit={handleUploadVault} className="space-y-4 text-sm text-[var(--vtx-textPrimary)]">
          <div className="grid grid-cols-2 gap-4">
            <VortexSelect
              label={t('Tipo de Documento')}
              value={vaultForm.documentType}
              onChange={(val) => setVaultForm((prev) => ({ ...prev, documentType: val }))}
              options={[
                { value: 'INGRESO', label: 'Ingreso (Factura ordinaria)' },
                { value: 'EGRESO_NOTA_CREDITO', label: 'Egreso (Nota de crédito)' },
              ]}
            />
            <VortexInput
              label="UUID SAT (36 caracteres)"
              value={vaultForm.fiscalUuid}
              onChange={(val) => setVaultForm((prev) => ({ ...prev, fiscalUuid: val }))}
              required
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label={t('RFC Emisor')}
              value={vaultForm.issuerRfc}
              onChange={(val) => setVaultForm((prev) => ({ ...prev, issuerRfc: val }))}
              required
            />
            <VortexInput
              label={t('RFC Receptor')}
              value={vaultForm.receiverRfc}
              onChange={(val) => setVaultForm((prev) => ({ ...prev, receiverRfc: val }))}
              required
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Importe Total ($)"
              type="number"
              step="0.01"
              value={vaultForm.totalAmount}
              onChange={(val) => setVaultForm((prev) => ({ ...prev, totalAmount: parseFloat(val) || 0 }))}
              required
            />
            <VortexInput
              label="Nombre Archivo XML"
              value={vaultForm.fileName}
              onChange={(val) => setVaultForm((prev) => ({ ...prev, fileName: val }))}
              required
            />
          </div>

          <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" type="button" onClick={() => setIsUploadVaultModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar en Bóveda
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isNewGroupModalOpen}
        onClose={() => setIsNewGroupModalOpen(false)}
        title={t('Crear Agrupador de Conceptos Comerciales')}
      >
        <form onSubmit={handleCreateGroup} className="space-y-4 text-sm text-[var(--vtx-textPrimary)]">
          <VortexInput
            label="Código de Grupo"
            value={groupForm.groupCode}
            onChange={(val) => setGroupForm((prev) => ({ ...prev, groupCode: val }))}
            required
          />
          <VortexInput
            label={t('Nombre Descriptivo')}
            value={groupForm.name}
            onChange={(val) => setGroupForm((prev) => ({ ...prev, name: val }))}
            required
          />
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Clave SAT Producto"
              value={groupForm.defaultSatProductCode}
              onChange={(val) => setGroupForm((prev) => ({ ...prev, defaultSatProductCode: val }))}
              required
            />
            <VortexInput
              label="Clave SAT Unidad"
              value={groupForm.defaultSatUnitCode}
              onChange={(val) => setGroupForm((prev) => ({ ...prev, defaultSatUnitCode: val }))}
              required
            />
          </div>

          <div className="pt-2">
            <VortexCheckbox
              label="Aplica retención fiscal obligatoria del 4% de IVA"
              checked={groupForm.appliesVatRetention4Pct}
              onChange={(checked) => setGroupForm((prev) => ({ ...prev, appliesVatRetention4Pct: checked }))}
            />
          </div>

          <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" type="button" onClick={() => setIsNewGroupModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Agrupador
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isNewFrequencyModalOpen}
        onClose={() => setIsNewFrequencyModalOpen(false)}
        title={t('Configurar Periodicidad de Facturación por Cliente')}
      >
        <form onSubmit={handleSetFrequency} className="space-y-4 text-sm text-[var(--vtx-textPrimary)]">
          <VortexInput
            label={t('Razón Social Cliente')}
            value={frequencyForm.clientBusinessName}
            onChange={(val) => setFrequencyForm((prev) => ({ ...prev, clientBusinessName: val }))}
            required
          />

          <div className="grid grid-cols-2 gap-4">
            <VortexSelect
              label="Periodicidad de Corte"
              value={frequencyForm.frequencyType}
              onChange={(val) => setFrequencyForm((prev) => ({ ...prev, frequencyType: val }))}
              options={[
                { value: 'DIARIA', label: 'Diaria' },
                { value: 'SEMANAL', label: 'Semanal (Viernes)' },
                { value: 'DECENAL', label: 'Decenal' },
                { value: 'QUINCENAL', label: 'Quincenal' },
                { value: 'MENSUAL', label: 'Mensual' },
              ]}
            />
            <VortexInput
              label={t('Días de Crédito')}
              type="number"
              value={frequencyForm.creditDaysAllowed}
              onChange={(val) => setFrequencyForm((prev) => ({ ...prev, creditDaysAllowed: parseInt(val, 10) || 0 }))}
              required
            />
          </div>

          <VortexInput
            label="Límite Máximo de Crédito ($)"
            type="number"
            step="0.01"
            value={frequencyForm.maxCreditAmount}
            onChange={(val) => setFrequencyForm((prev) => ({ ...prev, maxCreditAmount: parseFloat(val) || 0 }))}
            required
          />

          <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" type="button" onClick={() => setIsNewFrequencyModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Configuración
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
