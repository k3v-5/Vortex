import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import {
  FreightOrderPricingDto,
  FreightOrderPricingHistoryDto,
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexTextarea,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import { computeVatAmount, computeFreightRetentionAmount } from '../../utils/fiscalTaxRates';

interface DealerNetworkPricingModalsProps {
  pricingHistoryColumns: VortexDataTableColumn<FreightOrderPricingHistoryDto>[];

  isPricingModalOpen: boolean;
  setIsPricingModalOpen: (open: boolean) => void;
  prcOrderId: number;
  setPrcOrderId: (val: number) => void;
  prcOrderFolio: string;
  setPrcOrderFolio: (val: string) => void;
  prcConceptName: string;
  setPrcConceptName: (val: string) => void;
  prcSubtotal: number;
  setPrcSubtotal: (val: number) => void;
  prcVatPct: number;
  setPrcVatPct: (val: number) => void;
  prcRetPct: number;
  setPrcRetPct: (val: number) => void;
  handleCreatePricing: (e: React.FormEvent) => Promise<void>;

  isModifyPricingModalOpen: boolean;
  setIsModifyPricingModalOpen: (open: boolean) => void;
  selectedPricing: FreightOrderPricingDto | null;
  modNewSubtotal: number;
  setModNewSubtotal: (val: number) => void;
  modAuthorizedBy: string;
  setModAuthorizedBy: (val: string) => void;
  modJustification: string;
  setModJustification: (val: string) => void;
  handleModifyPricing: (e: React.FormEvent) => Promise<void>;

  isHistoriesModalOpen: boolean;
  setIsHistoriesModalOpen: (open: boolean) => void;
  pricingHistories: FreightOrderPricingHistoryDto[];
}

export const DealerNetworkPricingModals: React.FC<DealerNetworkPricingModalsProps> = ({
  pricingHistoryColumns,
  isPricingModalOpen,
  setIsPricingModalOpen,
  prcOrderId,
  setPrcOrderId,
  prcOrderFolio,
  setPrcOrderFolio,
  prcConceptName,
  setPrcConceptName,
  prcSubtotal,
  setPrcSubtotal,
  prcVatPct,
  setPrcVatPct,
  prcRetPct,
  setPrcRetPct,
  handleCreatePricing,
  isModifyPricingModalOpen,
  setIsModifyPricingModalOpen,
  selectedPricing,
  modNewSubtotal,
  setModNewSubtotal,
  modAuthorizedBy,
  setModAuthorizedBy,
  modJustification,
  setModJustification,
  handleModifyPricing,
  isHistoriesModalOpen,
  setIsHistoriesModalOpen,
  pricingHistories,
}) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && modAuthorizedBy !== sessionAuthorizer) {
      setModAuthorizedBy(sessionAuthorizer);
    }
  }, [sessionAuthorizer, modAuthorizedBy]);

  return (
    <>
      <VortexModal
        isOpen={isPricingModalOpen}
        onClose={() => setIsPricingModalOpen(false)}
        title={t('Crear Nueva Prefactura de Flete')}
      >
        <form onSubmit={handleCreatePricing} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="ID Pedido *"
              type="number"
              required
              value={String(prcOrderId)}
              onChange={(val) => setPrcOrderId(Number(val))}
            />
            <VortexInput
              label="Folio Pedido *"
              required
              value={prcOrderFolio}
              onChange={(val) => setPrcOrderFolio(val)}
              placeholder="PED-MKT-600"
            />
          </div>

          <VortexInput
            label="Concepto Facturable *"
            required
            value={prcConceptName}
            onChange={(val) => setPrcConceptName(val)}
          />

          <div className="grid grid-cols-3 gap-4">
            <VortexInput
              label="Subtotal ($) *"
              type="number"
              step="0.01"
              required
              value={String(prcSubtotal)}
              onChange={(val) => setPrcSubtotal(Number(val))}
            />
            <VortexInput
              label="IVA % (SAT)"
              type="number"
              value={String(prcVatPct)}
              onChange={(val) => setPrcVatPct(Number(val))}
            />
            <VortexInput
              label="Retención % (4%)"
              type="number"
              value={String(prcRetPct)}
              onChange={(val) => setPrcRetPct(Number(val))}
            />
          </div>

          <div className="p-3 bg-[var(--vtx-bgSubtle)] rounded text-xs space-y-1">
            <div className="flex justify-between">
              <span className="text-[var(--vtx-textMuted)]">Subtotal Flete:</span>
              <span className="font-mono font-medium">${prcSubtotal.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
            </div>
            <div className="flex justify-between text-[var(--vtx-semanticOkText)]">
              <span>+ IVA (16%):</span>
              <span className="font-mono">+${computeVatAmount(prcSubtotal).toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
            </div>
            <div className="flex justify-between text-[var(--vtx-semanticCritText)]">
              <span>- Retención SAT (4%):</span>
              <span className="font-mono">-${computeFreightRetentionAmount(prcSubtotal).toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
            </div>
            <div className="flex justify-between font-bold border-t border-[var(--vtx-borderDefault)] pt-1 text-[var(--vtx-textPrimary)]">
              <span>Total Estimado:</span>
              <span className="font-mono">${(prcSubtotal * 1.12).toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN</span>
            </div>
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setIsPricingModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Prefactura
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isModifyPricingModalOpen}
        onClose={() => setIsModifyPricingModalOpen(false)}
        title={`Modificar Importe de Pedido: ${selectedPricing?.orderFolio || ''}`}
      >
        <form onSubmit={handleModifyPricing} className="space-y-4">
          <div className="p-3 bg-[var(--vtx-bgSubtle)] rounded text-xs space-y-1">
            <div className="flex justify-between text-[var(--vtx-textMuted)]">
              <span>Subtotal Actual:</span>
              <span className="font-mono font-bold">${selectedPricing?.subtotalMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
            </div>
            <div className="flex justify-between text-[var(--vtx-textMuted)]">
              <span>Total Actual con Impuestos:</span>
              <span className="font-mono font-bold">${selectedPricing?.totalAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
            </div>
          </div>

          <VortexInput
            label="Nuevo Subtotal ($) *"
            type="number"
            step="0.01"
            required
            value={String(modNewSubtotal)}
            onChange={(val) => setModNewSubtotal(Number(val))}
          />

          <div className="p-3 bg-[var(--vtx-semanticCryoBg)] rounded text-xs text-[var(--vtx-semanticCryoText)]">
            Nuevo Total Recalculado (+16% IVA - 4% Retención):{' '}
            <strong className="font-mono">${(modNewSubtotal * 1.12).toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN</strong>
          </div>

          <VortexInput
            label="Autorizado Por *"
            required
            readOnly
            disabled
            value={sessionAuthorizer}
          />

          <VortexTextarea
            label="Justificación Obligatoria de Cambio *"
            rows={3}
            required
            value={modJustification}
            onChange={(val) => setModJustification(val)}
            placeholder={t('Explique el motivo del cambio de tarifa o ajuste por estadías / maniobras...')}
          />

          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setIsModifyPricingModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Modificación
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isHistoriesModalOpen}
        onClose={() => setIsHistoriesModalOpen(false)}
        title={t('Bitácora de Modificaciones de Tarifa del Pedido')}
      >
        <div className="space-y-4">
          <VortexDataTable<FreightOrderPricingHistoryDto>
            columns={pricingHistoryColumns}
            data={pricingHistories}
            emptyMessage="No hay modificaciones previas registradas para este pedido."
          />
          <div className="flex justify-end pt-2">
            <VortexButton variant="ghost" onClick={() => setIsHistoriesModalOpen(false)}>
              
              {t('Cerrar')}
            </VortexButton>
          </div>
        </div>
      </VortexModal>
    </>
  );
};
