import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { BillingAndSatKpiDto } from '../../types/modular-engine';

interface BillingAndSatPaymentSummaryCardsProps {
  kpis: BillingAndSatKpiDto | null;
}

export const BillingAndSatPaymentSummaryCards: React.FC<BillingAndSatPaymentSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
      <VortexKpiCard
        code="NC_COUNT"
        title="Notas de Crédito Emitidas"
        value={kpis?.activeCreditNotesCount ?? 0}
        delta="+2.5% vs mes ant."
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="NC_TOTAL"
        title={t('Importe Total Notas Crédito')}
        value={
          kpis?.totalCreditNotesAmount
            ? `$${kpis.totalCreditNotesAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`
            : '$0.00'
        }
        delta="Saldo acumulado"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="ND_TOTAL"
        title={t('Importe Total Notas Cargo')}
        value={
          kpis?.totalDebitNotesAmount
            ? `$${kpis.totalDebitNotesAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`
            : '$0.00'
        }
        delta="Penalizaciones / Ajustes"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="CANCEL_PENDING"
        title={t('Cancelaciones en Trámite')}
        value={kpis?.pendingCancellationRequestsCount ?? 0}
        delta="Validación SAT activa"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="CLIENTS_STAMP"
        title={t('Clientes Timbrado Mandatorio')}
        value={kpis?.clientsWithMandatoryStampCount ?? 0}
        delta="Gating en Despacho"
        deltaStatus="ok"
      />
    </div>
  );
};
