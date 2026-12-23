import {
  CommercialLitigationCase,
  PrecautionaryEmbargoAsset,
  RestructuredDebtAgreement,
  PromissoryNoteInstallment,
  RecordPromissoryNotePaymentPayload,
} from '../../types/modular-engine';
import { useLegalDebtCollectionLitigationColumns } from './LegalDebtCollectionLitigationColumns';
import { useLegalDebtCollectionAgreementColumns } from './LegalDebtCollectionAgreementColumns';

interface UseLegalDebtCollectionColumnsProps {
  setSelectedCaseForAction: (c: CommercialLitigationCase) => void;
  setShowEmbargoModal: (open: boolean) => void;
  setSelectedEmbargoForAction: (e: PrecautionaryEmbargoAsset) => void;
  setShowReleaseEmbargoModal: (open: boolean) => void;
  setSelectedAgreementForAction: (a: RestructuredDebtAgreement) => void;
  setShowSuspendModal: (open: boolean) => void;
  setSelectedInstallmentForAction: (i: PromissoryNoteInstallment) => void;
  setPaymentForm: React.Dispatch<React.SetStateAction<RecordPromissoryNotePaymentPayload>>;
  setShowPaymentModal: (open: boolean) => void;
}

export function useLegalDebtCollectionColumns(props: UseLegalDebtCollectionColumnsProps) {
  const { litigationColumns, embargoColumns } = useLegalDebtCollectionLitigationColumns({
    setSelectedCaseForAction: props.setSelectedCaseForAction,
    setShowEmbargoModal: props.setShowEmbargoModal,
    setSelectedEmbargoForAction: props.setSelectedEmbargoForAction,
    setShowReleaseEmbargoModal: props.setShowReleaseEmbargoModal,
  });

  const { agreementColumns, installmentColumns, writeOffColumns } = useLegalDebtCollectionAgreementColumns({
    setSelectedAgreementForAction: props.setSelectedAgreementForAction,
    setShowSuspendModal: props.setShowSuspendModal,
    setSelectedInstallmentForAction: props.setSelectedInstallmentForAction,
    setPaymentForm: props.setPaymentForm,
    setShowPaymentModal: props.setShowPaymentModal,
  });

  return {
    litigationColumns,
    embargoColumns,
    agreementColumns,
    installmentColumns,
    writeOffColumns,
  };
}
