import React from 'react';
import { usePreTripInspectionState } from './usePreTripInspectionState';
import { usePreTripInspectionOperations } from './usePreTripInspectionOperations';
import { PreTripInspectionRecordModal } from './PreTripInspectionRecordModal';
import { PreTripInspectionCtpatModal } from './PreTripInspectionCtpatModal';
import { PreTripInspectionChecklistModals } from './PreTripInspectionChecklistModals';
import { PreTripInspectionEquipmentModal } from './PreTripInspectionEquipmentModal';

interface PreTripInspectionModalsProps {
  state: ReturnType<typeof usePreTripInspectionState>;
  operations: ReturnType<typeof usePreTripInspectionOperations>;
}

export const PreTripInspectionModals: React.FC<PreTripInspectionModalsProps> = ({
  state,
  operations,
}) => {
  const {
    showInspectionModal,
    setShowInspectionModal,
    showCtpatModal,
    setShowCtpatModal,
    showChecklistModal,
    setShowChecklistModal,
    showTemplateModal,
    setShowTemplateModal,
    showEquipmentModal,
    setShowEquipmentModal,
    selectedInspectionDetail,
    setSelectedInspectionDetail,
    inspForm,
    setInspForm,
    ctpatForm,
    setCtpatForm,
    chkForm,
    setChkForm,
    tmplForm,
    setTmplForm,
    eqForm,
    setEqForm,
    templates,
    updateInspectionItem,
  } = state;

  const {
    handleRegisterInspection,
    handleRegisterCtpat,
    handleExecuteChecklist,
    handleCreateTemplate,
    handleCreateEquipment,
  } = operations;

  return (
    <>
      <PreTripInspectionRecordModal
        isOpen={showInspectionModal}
        onClose={() => setShowInspectionModal(false)}
        onSubmit={handleRegisterInspection}
        inspForm={inspForm}
        setInspForm={setInspForm}
        updateInspectionItem={updateInspectionItem}
        selectedInspectionDetail={selectedInspectionDetail}
        onCloseDetail={() => setSelectedInspectionDetail(null)}
      />

      <PreTripInspectionCtpatModal
        isOpen={showCtpatModal}
        onClose={() => setShowCtpatModal(false)}
        onSubmit={handleRegisterCtpat}
        ctpatForm={ctpatForm}
        setCtpatForm={setCtpatForm}
      />

      <PreTripInspectionChecklistModals
        showChecklistModal={showChecklistModal}
        onCloseChecklist={() => setShowChecklistModal(false)}
        onSubmitChecklist={handleExecuteChecklist}
        chkForm={chkForm}
        setChkForm={setChkForm}
        templates={templates}
        showTemplateModal={showTemplateModal}
        onCloseTemplate={() => setShowTemplateModal(false)}
        onSubmitTemplate={handleCreateTemplate}
        tmplForm={tmplForm}
        setTmplForm={setTmplForm}
      />

      <PreTripInspectionEquipmentModal
        isOpen={showEquipmentModal}
        onClose={() => setShowEquipmentModal(false)}
        onSubmit={handleCreateEquipment}
        eqForm={eqForm}
        setEqForm={setEqForm}
      />
    </>
  );
};
