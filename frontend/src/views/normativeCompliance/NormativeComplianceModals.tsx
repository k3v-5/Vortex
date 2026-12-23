import React from 'react';
import type { useNormativeComplianceForms } from './useNormativeComplianceForms';
import type { useNormativeComplianceOperations } from './useNormativeComplianceOperations';
import { NewInspectionModal, DetailInspectionModal } from './InspectionModals';
import { WeightAuditModal, EldLogModal, AcknowledgeModal } from './WeightAndEldModals';
import { PermitModal } from './PermitModal';

interface NormativeComplianceModalsProps {
  forms: ReturnType<typeof useNormativeComplianceForms>;
  operations: ReturnType<typeof useNormativeComplianceOperations>;
}

export const NormativeComplianceModals: React.FC<NormativeComplianceModalsProps> = ({
  forms,
  operations,
}) => {
  return (
    <>
      <DetailInspectionModal
        isOpen={forms.showDetailInspectionModal}
        onClose={() => forms.setShowDetailInspectionModal(false)}
        inspection={forms.selectedInspection}
      />

      <NewInspectionModal
        isOpen={forms.showInspectionModal}
        onClose={() => forms.setShowInspectionModal(false)}
        form={forms.inspectionForm}
        setForm={forms.setInspectionForm}
        onSubmit={operations.handleCreateInspection}
      />

      <AcknowledgeModal
        isOpen={forms.showAcknowledgeModal}
        onClose={() => forms.setShowAcknowledgeModal(false)}
        ackNotes={forms.ackNotes}
        setAckNotes={forms.setAckNotes}
        onConfirm={operations.handleAcknowledgeAlert}
      />

      <WeightAuditModal
        isOpen={forms.showWeightModal}
        onClose={() => forms.setShowWeightModal(false)}
        form={forms.weightForm}
        setForm={forms.setWeightForm}
        onSubmit={operations.handleCreateWeightAudit}
      />

      <EldLogModal
        isOpen={forms.showEldModal}
        onClose={() => forms.setShowEldModal(false)}
        form={forms.eldForm}
        setForm={forms.setEldForm}
        onSubmit={operations.handleCreateEldLog}
      />

      <PermitModal
        isOpen={forms.showPermitModal}
        onClose={() => forms.setShowPermitModal(false)}
        form={forms.permitForm}
        setForm={forms.setPermitForm}
        onSubmit={operations.handleCreatePermit}
      />
    </>
  );
};
