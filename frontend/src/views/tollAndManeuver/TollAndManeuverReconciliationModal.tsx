import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { RunTollInvoiceReconciliationRequest } from '../../types/modular-engine';

interface TollAndManeuverReconciliationModalProps {
  showReconciliationModal: boolean;
  setShowReconciliationModal: (show: boolean) => void;
  reconciliationForm: RunTollInvoiceReconciliationRequest;
  setReconciliationForm: React.Dispatch<
    React.SetStateAction<RunTollInvoiceReconciliationRequest>
  >;
  handleRunReconciliation: (e: React.FormEvent) => Promise<void>;
}

export const TollAndManeuverReconciliationModal: React.FC<TollAndManeuverReconciliationModalProps> = ({
  showReconciliationModal,
  setShowReconciliationModal,
  reconciliationForm,
  setReconciliationForm,
  handleRunReconciliation,
}) => {
  const { t } = useVortexI18n();
  if (!showReconciliationModal) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={() => setShowReconciliationModal(false)}
      title={t('Ejecutar Conciliación Mensual de Peajes CxP')}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={handleRunReconciliation} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexSelect
            label="Proveedor Telepeaje"
            value={reconciliationForm.tagProvider}
            onChange={(val) =>
              setReconciliationForm({ ...reconciliationForm, tagProvider: val })
            }
            options={[
              { value: 'IAVE', label: 'IAVE / CAPUFE' },
              { value: 'PASE', label: 'PASE Urbano' },
              { value: 'TELEVIA', label: 'TeleVía' },
            ]}
          />
          <VortexInput
            label="Importe Total Facturado ($)"
            type="number"
            step="0.01"
            required
            value={reconciliationForm.totalInvoiceAmount.toString()}
            onChange={(val) =>
              setReconciliationForm({
                ...reconciliationForm,
                totalInvoiceAmount: parseFloat(val) || 0,
              })
            }
          />
        </div>

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Folio Factura Proveedor"
            required
            value={reconciliationForm.supplierInvoiceFolio}
            onChange={(val) =>
              setReconciliationForm({
                ...reconciliationForm,
                supplierInvoiceFolio: val,
              })
            }
          />
          <VortexInput
            label="UUID CFDI 4.0"
            required
            value={reconciliationForm.supplierInvoiceUuid}
            onChange={(val) =>
              setReconciliationForm({
                ...reconciliationForm,
                supplierInvoiceUuid: val,
              })
            }
          />
        </div>

        <div className="flex justify-end gap-3 pt-4 border-t">
          <VortexButton
            variant="secondary"
            onClick={() => setShowReconciliationModal(false)}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="primary">
            Procesar Conciliación
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
