import React from 'react';
import { CommercialChannelsChannelAndReturnModals } from './CommercialChannelsChannelAndReturnModals';
import { CommercialChannelsExecutiveAndAgentModals } from './CommercialChannelsExecutiveAndAgentModals';
import { CommercialChannelsFleetAndRemittanceModals } from './CommercialChannelsFleetAndRemittanceModals';
import type { useCommercialChannelsOperations } from './useCommercialChannelsOperations';

interface CommercialChannelsModalsProps {
  selectedCompanyId: number;
  ops: ReturnType<typeof useCommercialChannelsOperations>;
}

export const CommercialChannelsModals: React.FC<CommercialChannelsModalsProps> = ({ selectedCompanyId, ops }) => {
  return (
    <>
      <CommercialChannelsChannelAndReturnModals
        isNewChannelModalOpen={ops.isNewChannelModalOpen}
        setIsNewChannelModalOpen={ops.setIsNewChannelModalOpen}
        channelForm={ops.channelForm}
        setChannelForm={ops.setChannelForm}
        handleCreateChannel={ops.handleCreateChannel}
        isNewReturnModalOpen={ops.isNewReturnModalOpen}
        setIsNewReturnModalOpen={ops.setIsNewReturnModalOpen}
        returnForm={ops.returnForm}
        setReturnForm={ops.setReturnForm}
        handleCreateReturn={ops.handleCreateReturn}
      />
      <CommercialChannelsExecutiveAndAgentModals
        isAssignExecutiveModalOpen={ops.isAssignExecutiveModalOpen}
        setIsAssignExecutiveModalOpen={ops.setIsAssignExecutiveModalOpen}
        executiveForm={ops.executiveForm}
        setExecutiveForm={ops.setExecutiveForm}
        handleAssignExecutive={ops.handleAssignExecutive}
        isRegisterAgentModalOpen={ops.isRegisterAgentModalOpen}
        setIsRegisterAgentModalOpen={ops.setIsRegisterAgentModalOpen}
        agentForm={ops.agentForm}
        setAgentForm={ops.setAgentForm}
        handleRegisterAgent={ops.handleRegisterAgent}
      />
      <CommercialChannelsFleetAndRemittanceModals
        selectedCompanyId={selectedCompanyId}
        isSubmitting={ops.isSubmitting}
        modalError={ops.modalError}
        onClearError={ops.clearModalError}
        isNewRemittanceModalOpen={ops.isNewRemittanceModalOpen}
        setIsNewRemittanceModalOpen={ops.setIsNewRemittanceModalOpen}
        remittanceForm={ops.remittanceForm}
        setRemittanceForm={ops.setRemittanceForm}
        handleCreateRemittance={ops.handleCreateRemittance}
        isAssignFuelCardModalOpen={ops.isAssignFuelCardModalOpen}
        setIsAssignFuelCardModalOpen={ops.setIsAssignFuelCardModalOpen}
        fuelCardForm={ops.fuelCardForm}
        setFuelCardForm={ops.setFuelCardForm}
        handleAssignFuelCard={ops.handleAssignFuelCard}
        isLogKmModalOpen={ops.isLogKmModalOpen}
        setIsLogKmModalOpen={ops.setIsLogKmModalOpen}
        kmForm={ops.kmForm}
        setKmForm={ops.setKmForm}
        handleLogWeeklyKm={ops.handleLogWeeklyKm}
        isNewTraineePeriodModalOpen={ops.isNewTraineePeriodModalOpen}
        setIsNewTraineePeriodModalOpen={ops.setIsNewTraineePeriodModalOpen}
        traineePeriodForm={ops.traineePeriodForm}
        setTraineePeriodForm={ops.setTraineePeriodForm}
        handleCreateTraineePeriod={ops.handleCreateTraineePeriod}
      />
    </>
  );
};
