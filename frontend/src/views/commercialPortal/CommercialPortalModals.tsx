import React from 'react';
import { useCommercialPortalState } from './useCommercialPortalState';
import { useCommercialPortalOperations } from './useCommercialPortalOperations';
import { CommercialPortalAccountModals } from './CommercialPortalAccountModals';
import { CommercialPortalEvidenceModal } from './CommercialPortalEvidenceModal';
import { CommercialPortalIncidentModals } from './CommercialPortalIncidentModals';
import { CommercialPortalBillingModal } from './CommercialPortalBillingModal';

interface CommercialPortalModalsProps {
  state: ReturnType<typeof useCommercialPortalState>;
  ops: ReturnType<typeof useCommercialPortalOperations>;
}

export const CommercialPortalModals: React.FC<CommercialPortalModalsProps> = ({ state, ops }) => {
  return (
    <>
      <CommercialPortalAccountModals
        showAccountModal={state.showAccountModal}
        onCloseAccountModal={() => state.setShowAccountModal(false)}
        accountForm={state.accountForm}
        setAccountForm={state.setAccountForm}
        onCreateAccount={ops.handleCreateAccount}
        showCreditModal={state.showCreditModal}
        onCloseCreditModal={() => state.setShowCreditModal(false)}
        selectedAccountForCredit={state.selectedAccountForCredit}
        creditForm={state.creditForm}
        setCreditForm={state.setCreditForm}
        onUpdateCredit={ops.handleUpdateCredit}
        showUserModal={state.showUserModal}
        onCloseUserModal={() => state.setShowUserModal(false)}
        userForm={state.userForm}
        setUserForm={state.setUserForm}
        onRegisterUser={ops.handleRegisterUser}
      />

      <CommercialPortalEvidenceModal
        showEvidenceModal={state.showEvidenceModal}
        onCloseEvidenceModal={() => state.setShowEvidenceModal(false)}
        evidenceForm={state.evidenceForm}
        setEvidenceForm={state.setEvidenceForm}
        onUploadEvidence={ops.handleUploadEvidence}
      />

      <CommercialPortalIncidentModals
        showIncidentModal={state.showIncidentModal}
        onCloseIncidentModal={() => state.setShowIncidentModal(false)}
        incidentForm={state.incidentForm}
        setIncidentForm={state.setIncidentForm}
        onReportIncident={ops.handleReportIncident}
        showResolveModal={state.showResolveModal}
        onCloseResolveModal={() => state.setShowResolveModal(false)}
        selectedIncidentForResolve={state.selectedIncidentForResolve}
        resolveForm={state.resolveForm}
        setResolveForm={state.setResolveForm}
        onResolveIncident={ops.handleResolveIncident}
      />

      <CommercialPortalBillingModal
        showBillingModal={state.showBillingModal}
        onCloseBillingModal={() => state.setShowBillingModal(false)}
        billingForm={state.billingForm}
        setBillingForm={state.setBillingForm}
        onSaveBilling={ops.handleSaveBilling}
      />
    </>
  );
};
