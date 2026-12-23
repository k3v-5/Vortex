import React from 'react';
import { CheckCircle2 } from 'lucide-react';
import {
  VortexButton,
  VortexValidatedInput,
  VortexModal,
  VortexSelect,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import type { ChannelFormState, ReturnFormState } from './types';

interface ChannelAndReturnModalsProps {
  isNewChannelModalOpen: boolean;
  setIsNewChannelModalOpen: (open: boolean) => void;
  channelForm: ChannelFormState;
  setChannelForm: React.Dispatch<React.SetStateAction<ChannelFormState>>;
  handleCreateChannel: () => Promise<void>;
  isNewReturnModalOpen: boolean;
  setIsNewReturnModalOpen: (open: boolean) => void;
  returnForm: ReturnFormState;
  setReturnForm: React.Dispatch<React.SetStateAction<ReturnFormState>>;
  handleCreateReturn: () => Promise<void>;
}

export const CommercialChannelsChannelAndReturnModals: React.FC<ChannelAndReturnModalsProps> = ({
  isNewChannelModalOpen,
  setIsNewChannelModalOpen,
  channelForm,
  setChannelForm,
  handleCreateChannel,
  isNewReturnModalOpen,
  setIsNewReturnModalOpen,
  returnForm,
  setReturnForm,
  handleCreateReturn,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={isNewChannelModalOpen}
        onClose={() => setIsNewChannelModalOpen(false)}
        title="Registrar Nuevo Canal Comercial de Venta"
      >
        <div className="space-y-4">
          <VortexValidatedInput
            label="Código de Canal"
            value={channelForm.channelCode}
            onChange={(val) => setChannelForm((prev) => ({ ...prev, channelCode: val }))}
            placeholder={t('Ej. CAN-DIRECTO')}
            ruleType="REQUIRED"
          />
          <VortexValidatedInput
            label="Nombre del Canal"
            value={channelForm.channelName}
            onChange={(val) => setChannelForm((prev) => ({ ...prev, channelName: val }))}
            placeholder={t('Ej. Venta Directa Corporativa')}
            ruleType="REQUIRED"
          />
          <VortexValidatedInput
            label="Descripción Operativa"
            value={channelForm.description}
            onChange={(val) => setChannelForm((prev) => ({ ...prev, description: val }))}
            placeholder={t('Atención a cuentas estratégicas y licitaciones')}
            ruleType="REQUIRED"
          />
          <VortexValidatedInput
            label="Comisión Estándar (%)"
            value={channelForm.defaultCommissionRatePercent}
            onChange={(val) => setChannelForm((prev) => ({ ...prev, defaultCommissionRatePercent: val }))}
            placeholder="3.50"
            ruleType="DECIMAL"
          />
          <div className="pt-2">
            <VortexCheckbox
              label="Requiere Aprobación de Dirección para Tarifas Preferenciales"
              checked={channelForm.requiresManagerApproval}
              onChange={(checked) => setChannelForm((prev) => ({ ...prev, requiresManagerApproval: checked }))}
            />
          </div>
          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsNewChannelModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={handleCreateChannel} icon={CheckCircle2}>
              Guardar Canal
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={isNewReturnModalOpen}
        onClose={() => setIsNewReturnModalOpen(false)}
        title="Registrar Causal de Devolución"
      >
        <div className="space-y-4">
          <VortexValidatedInput
            label="Código de Devolución"
            value={returnForm.returnTypeCode}
            onChange={(val) => setReturnForm((prev) => ({ ...prev, returnTypeCode: val }))}
            placeholder={t('Ej. DEV-FALTANTE')}
            ruleType="REQUIRED"
          />
          <VortexValidatedInput
            label="Nombre de Causal"
            value={returnForm.returnTypeName}
            onChange={(val) => setReturnForm((prev) => ({ ...prev, returnTypeName: val }))}
            placeholder={t('Ej. Faltante Parcial en Destino')}
            ruleType="REQUIRED"
          />
          <div className="space-y-1">
            <label className="block text-xs font-semibold text-[var(--vtx-textMuted)] uppercase tracking-wider">
              Categoría de Incidencia
            </label>
            <VortexSelect
              value={returnForm.category}
              onChange={(val) => setReturnForm((prev) => ({ ...prev, category: String(val) }))}
              options={[
                { value: 'MERCANCIA_DANADA', label: 'Mercancía Dañada' },
                { value: 'FALTANTE_ORIGEN', label: 'Faltante desde Origen' },
                { value: 'RECHAZO_TEMPERATURA', label: 'Rechazo por Temperatura' },
                { value: 'RETRASO_OPERATIVO', label: 'Retraso Operativo Excedido' },
                { value: 'DISCREPANCIA_FACTURACION', label: 'Discrepancia en Facturación' },
              ]}
              size="sm"
            />
          </div>
          <div className="space-y-2 pt-2">
            <VortexCheckbox
              label="Genera Nota de Crédito SAT Automática"
              checked={returnForm.generatesCreditNote}
              onChange={(checked) => setReturnForm((prev) => ({ ...prev, generatesCreditNote: checked }))}
            />
            <VortexCheckbox
              label="Requiere Dictamen e Inspección de Ajustador"
              checked={returnForm.requiresClaimInspection}
              onChange={(checked) => setReturnForm((prev) => ({ ...prev, requiresClaimInspection: checked }))}
            />
          </div>
          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsNewReturnModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={handleCreateReturn} icon={CheckCircle2}>
              Guardar Motivo
            </VortexButton>
          </div>
        </div>
      </VortexModal>
    </>
  );
};
