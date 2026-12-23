import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexFileInput,
 useVortexI18n, } from '../../components/vortex';
import { CreateNonFiscalTreasuryDisbursementRequest } from '../../types/modular-engine';
import { FeedbackMessage } from './types';

export interface PayrollTreasuryAndLayoutModalsProps {
  showDisbursementModal: boolean;
  setShowDisbursementModal: (show: boolean) => void;
  newDisbursement: CreateNonFiscalTreasuryDisbursementRequest;
  setNewDisbursement: React.Dispatch<React.SetStateAction<CreateNonFiscalTreasuryDisbursementRequest>>;
  handleCreateDisbursement: (e: React.FormEvent) => void;
  showLayoutModal: boolean;
  setShowLayoutModal: (show: boolean) => void;
  layoutImportFile: File | null;
  setLayoutImportFile: (file: File | null) => void;
  layoutPeriodId: number;
  setLayoutPeriodId: (id: number) => void;
  layoutPeriodCode: string;
  setLayoutPeriodCode: (code: string) => void;
  layoutType: string;
  setLayoutType: (type: string) => void;
  handleProcessLayout: (e: React.FormEvent) => void;
  message: FeedbackMessage | null;
}

export const PayrollTreasuryAndLayoutModals: React.FC<PayrollTreasuryAndLayoutModalsProps> = ({
  showDisbursementModal,
  setShowDisbursementModal,
  newDisbursement,
  setNewDisbursement,
  handleCreateDisbursement,
  showLayoutModal,
  setShowLayoutModal,
  layoutImportFile,
  setLayoutImportFile,
  layoutPeriodId,
  setLayoutPeriodId,
  layoutPeriodCode,
  setLayoutPeriodCode,
  layoutType,
  setLayoutType,
  handleProcessLayout,
  message,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showDisbursementModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowDisbursementModal(false)}
          title="Nueva Dispersión de Tesorería No Fiscal"
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleCreateDisbursement} className="space-y-3">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Periodo')}
                required
                value={newDisbursement.periodCode}
                onChange={(val: string) => setNewDisbursement({ ...newDisbursement, periodCode: val })}
              />
              <VortexInput
                label={t('Monto a Dispersar')}
                type="number"
                required
                min={1}
                value={newDisbursement.totalAmount}
                onChange={(val: string) =>
                  setNewDisbursement({ ...newDisbursement, totalAmount: Number(val) })
                }
              />
            </div>

            <VortexInput
              label="Cuenta Bancaria Origen"
              required
              value={newDisbursement.bankAccountNumber}
              onChange={(val: string) =>
                setNewDisbursement({ ...newDisbursement, bankAccountNumber: val })
              }
            />

            <VortexTextarea
              label={t('Comentarios')}
              rows={2}
              value={newDisbursement.comments || ''}
              onChange={(val: string) => setNewDisbursement({ ...newDisbursement, comments: val })}
            />

            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="secondary" type="button" onClick={() => setShowDisbursementModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                
                {t('Confirmar Dispersión')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showLayoutModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowLayoutModal(false)}
          title={t('Importar Layout de Nómina')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleProcessLayout} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Periodo de Nómina (ID)"
                type="number"
                required
                min={1}
                value={layoutPeriodId}
                onChange={(val: string) => setLayoutPeriodId(Number(val))}
              />
              <VortexInput
                label="Código de Periodo"
                required
                value={layoutPeriodCode}
                onChange={(val: string) => setLayoutPeriodCode(val)}
                placeholder="SEM-2026-42"
              />
            </div>
            <VortexSelect
              label="Tipo de Layout"
              value={layoutType}
              onChange={(val: string) => setLayoutType(val)}
              options={[
                { value: 'Ordinario', label: 'Ordinario' },
                { value: 'Extraordinario', label: 'Extraordinario' },
                { value: 'Finiquito', label: 'Finiquito' },
              ]}
            />
            <VortexFileInput
              label="Archivo CSV"
              accept=".csv,text/csv"
              file={layoutImportFile}
              onFileChange={setLayoutImportFile}
              required
              hint="Columnas: rowNumber, employeeCode, employeeFullName, conceptCode, conceptName, conceptType, amount, hoursOrDays, reference."
            />
            {message?.type === 'error' && <p className="text-xs text-[var(--vtx-semanticCritText)]">{message.text}</p>}
            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton type="button" variant="secondary" onClick={() => setShowLayoutModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary" disabled={!layoutImportFile}>
                Procesar Layout
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
