import React from 'react';
import { CheckCircle2 } from 'lucide-react';
import {
  VortexButton,
  VortexValidatedInput,
  VortexModal,
 useVortexI18n, } from '../../components/vortex';
import type { ExecutiveFormState, AgentFormState } from './types';

interface ExecutiveAndAgentModalsProps {
  isAssignExecutiveModalOpen: boolean;
  setIsAssignExecutiveModalOpen: (open: boolean) => void;
  executiveForm: ExecutiveFormState;
  setExecutiveForm: React.Dispatch<React.SetStateAction<ExecutiveFormState>>;
  handleAssignExecutive: () => Promise<void>;
  isRegisterAgentModalOpen: boolean;
  setIsRegisterAgentModalOpen: (open: boolean) => void;
  agentForm: AgentFormState;
  setAgentForm: React.Dispatch<React.SetStateAction<AgentFormState>>;
  handleRegisterAgent: () => Promise<void>;
}

export const CommercialChannelsExecutiveAndAgentModals: React.FC<ExecutiveAndAgentModalsProps> = ({
  isAssignExecutiveModalOpen,
  setIsAssignExecutiveModalOpen,
  executiveForm,
  setExecutiveForm,
  handleAssignExecutive,
  isRegisterAgentModalOpen,
  setIsRegisterAgentModalOpen,
  agentForm,
  setAgentForm,
  handleRegisterAgent,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={isAssignExecutiveModalOpen}
        onClose={() => setIsAssignExecutiveModalOpen(false)}
        title={t('Asignar Ejecutivo de Cuenta a Cliente')}
      >
        <div className="space-y-4">
          <VortexValidatedInput
            label="Código de Ejecutivo"
            value={executiveForm.executiveCode}
            onChange={(val) => setExecutiveForm((prev) => ({ ...prev, executiveCode: val }))}
            placeholder="Ej. EJC-001"
            ruleType="REQUIRED"
          />
          <VortexValidatedInput
            label="Nombre Completo Ejecutivo"
            value={executiveForm.executiveName}
            onChange={(val) => setExecutiveForm((prev) => ({ ...prev, executiveName: val }))}
            placeholder="Lic. Roberto Morales Peña"
            ruleType="REQUIRED"
          />
          <VortexValidatedInput
            label="Correo Electrónico Corporativo"
            value={executiveForm.executiveEmail}
            onChange={(val) => setExecutiveForm((prev) => ({ ...prev, executiveEmail: val }))}
            placeholder="roberto.morales@vortexlogistics.com"
            ruleType="REQUIRED"
          />
          <VortexValidatedInput
            label="ID de Cliente"
            value={executiveForm.clientId}
            onChange={(val) => setExecutiveForm((prev) => ({ ...prev, clientId: val }))}
            placeholder="1"
            ruleType="REQUIRED"
          />
          <VortexValidatedInput
            label={t('Razón Social Cliente')}
            value={executiveForm.clientBusinessName}
            onChange={(val) => setExecutiveForm((prev) => ({ ...prev, clientBusinessName: val }))}
            placeholder="Cadena Comercial Oxxo S.A. de C.V."
            ruleType="REQUIRED"
          />
          <VortexValidatedInput
            label="Porcentaje de Comisión (%)"
            value={executiveForm.commissionSplitPercent}
            onChange={(val) => setExecutiveForm((prev) => ({ ...prev, commissionSplitPercent: val }))}
            placeholder="50.00"
            ruleType="DECIMAL"
          />
          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsAssignExecutiveModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={handleAssignExecutive} icon={CheckCircle2}>
              Asignar Ejecutivo
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={isRegisterAgentModalOpen}
        onClose={() => setIsRegisterAgentModalOpen(false)}
        title="Registrar Comisionista Mercantil Externo"
      >
        <div className="space-y-4">
          <VortexValidatedInput
            label="Código de Comisionista"
            value={agentForm.agentCode}
            onChange={(val) => setAgentForm((prev) => ({ ...prev, agentCode: val }))}
            placeholder="COM-014"
            ruleType="REQUIRED"
          />
          <VortexValidatedInput
            label="Nombre Completo o Razón Social"
            value={agentForm.agentFullName}
            onChange={(val) => setAgentForm((prev) => ({ ...prev, agentFullName: val }))}
            placeholder="Logística y Fletes del Norte S.C."
            ruleType="REQUIRED"
          />
          <VortexValidatedInput
            label="RFC Fiscal"
            value={agentForm.taxIdRfc}
            onChange={(val) => setAgentForm((prev) => ({ ...prev, taxIdRfc: val }))}
            placeholder="LFN180415XYZ"
            ruleType="REQUIRED"
          />
          <VortexValidatedInput
            label="Cuenta CLABE Interbancaria (18 dígitos)"
            value={agentForm.bankClabe}
            onChange={(val) => setAgentForm((prev) => ({ ...prev, bankClabe: val }))}
            placeholder="012180001234567890"
            ruleType="REQUIRED"
          />
          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsRegisterAgentModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={handleRegisterAgent} icon={CheckCircle2}>
              Guardar Comisionista
            </VortexButton>
          </div>
        </div>
      </VortexModal>
    </>
  );
};
