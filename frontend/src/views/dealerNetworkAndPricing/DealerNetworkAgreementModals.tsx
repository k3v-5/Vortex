import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';

interface DealerNetworkAgreementModalsProps {
  isAgreementModalOpen: boolean;
  setIsAgreementModalOpen: (open: boolean) => void;
  agrFolio: string;
  setAgrFolio: (val: string) => void;
  agrClientId: number;
  setAgrClientId: (val: number) => void;
  agrClientName: string;
  setAgrClientName: (val: string) => void;
  agrRoute: string;
  setAgrRoute: (val: string) => void;
  agrScheme: string;
  setAgrScheme: (val: string) => void;
  agrRate: number;
  setAgrRate: (val: number) => void;
  agrHasB1: boolean;
  setAgrHasB1: (val: boolean) => void;
  agrB1Pct: number;
  setAgrB1Pct: (val: number) => void;
  agrOverhead: number;
  setAgrOverhead: (val: number) => void;
  agrTerms: string;
  setAgrTerms: (val: string) => void;
  handleCreateAgreement: (e: React.FormEvent) => Promise<void>;

  isDirectPaymentModalOpen: boolean;
  setIsDirectPaymentModalOpen: (open: boolean) => void;
  dpFolio: string;
  setDpFolio: (val: string) => void;
  dpClientName: string;
  setDpClientName: (val: string) => void;
  dpPayorName: string;
  setDpPayorName: (val: string) => void;
  dpPayorRfc: string;
  setDpPayorRfc: (val: string) => void;
  dpTermsDays: number;
  setDpTermsDays: (val: number) => void;
  dpCreditLimit: number;
  setDpCreditLimit: (val: number) => void;
  dpNotes: string;
  setDpNotes: (val: string) => void;
  handleCreateDirectPayment: (e: React.FormEvent) => Promise<void>;
}

export const DealerNetworkAgreementModals: React.FC<DealerNetworkAgreementModalsProps> = ({
  isAgreementModalOpen,
  setIsAgreementModalOpen,
  agrFolio,
  setAgrFolio,
  agrClientId,
  setAgrClientId,
  agrClientName,
  setAgrClientName,
  agrRoute,
  setAgrRoute,
  agrScheme,
  setAgrScheme,
  agrRate,
  setAgrRate,
  agrHasB1,
  setAgrHasB1,
  agrB1Pct,
  setAgrB1Pct,
  agrOverhead,
  setAgrOverhead,
  agrTerms,
  setAgrTerms,
  handleCreateAgreement,
  isDirectPaymentModalOpen,
  setIsDirectPaymentModalOpen,
  dpFolio,
  setDpFolio,
  dpClientName,
  setDpClientName,
  dpPayorName,
  setDpPayorName,
  dpPayorRfc,
  setDpPayorRfc,
  dpTermsDays,
  setDpTermsDays,
  dpCreditLimit,
  setDpCreditLimit,
  dpNotes,
  setDpNotes,
  handleCreateDirectPayment,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={isAgreementModalOpen}
        onClose={() => setIsAgreementModalOpen(false)}
        title={t('Crear Convenio Comercial de Tarifas')}
      >
        <form onSubmit={handleCreateAgreement} className="space-y-4">
          <div className="grid grid-cols-3 gap-4">
            <VortexInput
              label="Folio Convenio *"
              required
              value={agrFolio}
              onChange={(val) => setAgrFolio(val)}
              placeholder="CONV-AUTO-2026-02"
            />
            <VortexInput
              label="ID Cliente *"
              type="number"
              required
              value={String(agrClientId)}
              onChange={(val) => setAgrClientId(Number(val))}
            />
            <VortexInput
              label="Nombre Cliente *"
              required
              value={agrClientName}
              onChange={(val) => setAgrClientName(val)}
              placeholder="Nissan Mexicana S.A."
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Ruta Pactada *"
              required
              value={agrRoute}
              onChange={(val) => setAgrRoute(val)}
              placeholder="Silao - Manzanillo"
            />
            <VortexSelect
              label="Esquema Tarifario *"
              value={agrScheme}
              onChange={(val) => setAgrScheme(val)}
              options={[
                { value: 'POR_VIAJE', label: 'Por Viaje Redondo' },
                { value: 'POR_KM', label: 'Por Kilómetro Recorrido' },
                { value: 'POR_VEHICULO', label: 'Por Vehículo Transportado' },
                { value: 'TARIFA_DEDICADA', label: 'Tarifa Mensual Dedicada' },
              ]}
            />
          </div>

          <div className="pt-1">
            <VortexCheckbox
              label="Aplica Bono de Productividad B1"
              checked={agrHasB1}
              onChange={(checked) => setAgrHasB1(checked)}
            />
          </div>

          <div className="grid grid-cols-3 gap-4">
            <VortexInput
              label="Tarifa Base ($) *"
              type="number"
              step="0.01"
              required
              value={String(agrRate)}
              onChange={(val) => setAgrRate(Number(val))}
            />
            <VortexInput
              label="Bono B1 (%)"
              type="number"
              step="0.1"
              value={String(agrB1Pct)}
              onChange={(val) => setAgrB1Pct(Number(val))}
            />
            <VortexInput
              label="Gastos Variables ($)"
              type="number"
              step="0.01"
              value={String(agrOverhead)}
              onChange={(val) => setAgrOverhead(Number(val))}
            />
          </div>

          <VortexTextarea
            label="Cláusulas y Términos Especiales"
            rows={2}
            value={agrTerms}
            onChange={(val) => setAgrTerms(val)}
            placeholder="Tarifa garantizada sujeta a sobrecargo de diésel bimestral..."
          />

          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setIsAgreementModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              
              {t('Guardar Convenio')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isDirectPaymentModalOpen}
        onClose={() => setIsDirectPaymentModalOpen(false)}
        title={t('Crear Convenio de Pago Directo')}
      >
        <form onSubmit={handleCreateDirectPayment} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Folio Convenio *"
              required
              value={dpFolio}
              onChange={(val) => setDpFolio(val)}
              placeholder="PAGO-DIR-2026-02"
            />
            <VortexInput
              label="Cliente Beneficiario *"
              required
              value={dpClientName}
              onChange={(val) => setDpClientName(val)}
              placeholder="Nissan Mexicana S.A."
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Razón Social Pagadora *"
              required
              value={dpPayorName}
              onChange={(val) => setDpPayorName(val)}
              placeholder="Nissan Mexicana S.A. de C.V."
            />
            <VortexInput
              label="RFC Pagador *"
              required
              value={dpPayorRfc}
              onChange={(val) => setDpPayorRfc(val)}
              placeholder="NME610927ABC"
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Días de Crédito *"
              type="number"
              required
              value={String(dpTermsDays)}
              onChange={(val) => setDpTermsDays(Number(val))}
            />
            <VortexInput
              label="Límite Crédito ($) *"
              type="number"
              step="0.01"
              required
              value={String(dpCreditLimit)}
              onChange={(val) => setDpCreditLimit(Number(val))}
            />
          </div>

          <VortexInput
            label="Notas / Condiciones de Pago"
            value={dpNotes}
            onChange={(val) => setDpNotes(val)}
            placeholder={t('Instrucciones para tesorería...')}
          />

          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setIsDirectPaymentModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Pago Directo
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
