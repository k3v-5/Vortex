import React from 'react';
import type { IsoQualityDocumentDto } from '../../types/modular-engine';
import {
  NewDocumentModal,
  ReviseDocumentModal,
  IssueCopyModal,
} from './IsoQualityDocumentPrimaryModals';
import {
  RetentionPolicyModal,
  AttachmentModal,
} from './IsoQualityDocumentSecondaryModals';
import type { useIsoQualityDocumentOperations } from './useIsoQualityDocumentOperations';

interface IsoQualityDocumentModalsProps {
  ops: ReturnType<typeof useIsoQualityDocumentOperations>;
  documents: IsoQualityDocumentDto[];
}

export const IsoQualityDocumentModals: React.FC<IsoQualityDocumentModalsProps> = ({
  ops,
  documents,
}) => {
  return (
    <>
      <NewDocumentModal
        isOpen={ops.showDocModal}
        onClose={() => ops.setShowDocModal(false)}
        form={ops.newDocForm}
        setForm={ops.setNewDocForm}
        onSubmit={ops.handleCreateDocument}
      />

      <ReviseDocumentModal
        isOpen={ops.showReviseModal}
        onClose={() => ops.setShowReviseModal(false)}
        selectedDoc={ops.selectedDocForRevise}
        newRevisionNumber={ops.newRevisionNumber}
        setNewRevisionNumber={ops.setNewRevisionNumber}
        onConfirm={ops.handleReviseDocument}
      />

      <IssueCopyModal
        isOpen={ops.showCopyModal}
        onClose={() => ops.setShowCopyModal(false)}
        form={ops.newCopyForm}
        setForm={ops.setNewCopyForm}
        documents={documents}
        onSubmit={ops.handleIssueCopy}
      />

      <RetentionPolicyModal
        isOpen={ops.showRetentionModal}
        onClose={() => ops.setShowRetentionModal(false)}
        form={ops.newRetentionForm}
        setForm={ops.setNewRetentionForm}
        onSubmit={ops.handleCreateRetention}
      />

      <AttachmentModal
        isOpen={ops.showAttachmentModal}
        onClose={() => ops.setShowAttachmentModal(false)}
        form={ops.newAttachmentForm}
        setForm={ops.setNewAttachmentForm}
        onSubmit={ops.handleCreateAttachment}
      />
    </>
  );
};
