import {
  CreateDocumentModal,
  AddCargoModal,
} from './CartaPorteAddendaDocumentModals';
import { AddStopModal } from './CartaPorteAddendaStopModal';
import {
  AddendaModal,
  CancelModal,
  ValidateThirdPartyModal,
  MassDownloadModal,
} from './CartaPorteAddendaFiscalModals';
import { useCartaPorteAddendaOperations } from './useCartaPorteAddendaOperations';

interface CartaPorteAddendaModalsProps {
  operations: ReturnType<typeof useCartaPorteAddendaOperations>;
}

export const CartaPorteAddendaModals = ({
  operations,
}: CartaPorteAddendaModalsProps) => {
  return (
    <>
      <CreateDocumentModal
        isOpen={operations.showCreateModal}
        onClose={() => operations.setShowCreateModal(false)}
        form={operations.newDocForm}
        setForm={operations.setNewDocForm}
        onSubmit={() => operations.handleCreateDocument()}
      />

      <AddCargoModal
        isOpen={operations.showAddCargoModal}
        onClose={() => operations.setShowAddCargoModal(false)}
        form={operations.newCargoForm}
        setForm={operations.setNewCargoForm}
        onSubmit={() => operations.handleAddCargo()}
      />

      <AddStopModal
        isOpen={operations.showAddStopModal}
        onClose={() => operations.setShowAddStopModal(false)}
        form={operations.newStopForm}
        setForm={operations.setNewStopForm}
        onSubmit={() => operations.handleAddStop()}
      />

      <AddendaModal
        isOpen={operations.showAddendaModal}
        onClose={() => operations.setShowAddendaModal(false)}
        form={operations.addendaForm}
        setForm={operations.setAddendaForm}
        onSubmit={() => operations.handleAttachAddenda()}
      />

      <CancelModal
        isOpen={operations.showCancelModal}
        onClose={() => operations.setShowCancelModal(false)}
        form={operations.cancelForm}
        setForm={operations.setCancelForm}
        onSubmit={() => operations.handleCancel()}
      />

      <ValidateThirdPartyModal
        isOpen={operations.showValidateModal}
        onClose={() => operations.setShowValidateModal(false)}
        form={operations.thirdPartyForm}
        setForm={operations.setThirdPartyForm}
        onSubmit={() => operations.handleValidateThirdParty()}
      />

      <MassDownloadModal
        isOpen={operations.showDownloadModal}
        onClose={() => operations.setShowDownloadModal(false)}
        form={operations.downloadForm}
        setForm={operations.setDownloadForm}
        onSubmit={() => operations.handleMassDownload()}
      />
    </>
  );
};
