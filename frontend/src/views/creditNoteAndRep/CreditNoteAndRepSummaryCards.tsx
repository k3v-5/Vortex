import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type {
  CreditNoteSummary,
  PaymentReceiptSummary,
  CollectionForecastItem,
  CreditNotesAndRepStats,
} from '../../types/modular-engine';

interface CreditNoteAndRepSummaryCardsProps {
  stats: CreditNotesAndRepStats | null;
  creditNotes: CreditNoteSummary[];
  paymentReceipts: PaymentReceiptSummary[];
  forecastItems: CollectionForecastItem[];
}

export function CreditNoteAndRepSummaryCards({
  stats,
  creditNotes,
  paymentReceipts,
  forecastItems,
}: CreditNoteAndRepSummaryCardsProps) {
  const { t } = useVortexI18n();
  const totalNotesCount = stats?.totalCreditNotesCount ?? creditNotes.length;
  const totalNotesAmount =
    stats?.totalCreditNotesAmount ??
    creditNotes.reduce((acc, n) => acc + n.totalAmount, 0);

  const pendingApprovalCount =
    stats?.pendingApprovalCount ??
    creditNotes.filter((n) => n.requiresDualApproval && !n.isApproved).length;

  const totalAvailableBalance =
    stats?.totalAvailableBalance ??
    creditNotes.reduce((acc, n) => acc + n.availableBalance, 0);
  const notesWithBalanceCount = creditNotes.filter((n) => n.availableBalance > 0).length;

  const totalRepCount = stats?.totalRepReceiptsCount ?? paymentReceipts.length;
  const stampedRepCount = paymentReceipts.filter((r) => r.status === 'Stamped').length;

  const totalRepCollected =
    stats?.totalRepAmountCollected ??
    paymentReceipts.reduce((acc, r) => acc + r.totalAmountPaid, 0);

  const totalForecastAmount =
    stats?.totalForecastProjectedAmount ??
    forecastItems.reduce((acc, f) => acc + f.projectedCollectionAmount, 0);

  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-3.5 mt-5">
      <VortexKpiCard
        code="KPI-REP-01"
        title={t('Notas de Crédito')}
        value={totalNotesCount.toString()}
        delta={`$${totalNotesAmount.toLocaleString()} MXN`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-REP-02"
        title={t('Pend. Autorización')}
        value={pendingApprovalCount.toString()}
        delta="Revisión Dual > $10,000"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-REP-03"
        title="Saldo Disp. Aplicar"
        value={`$${totalAvailableBalance.toLocaleString()}`}
        delta={`${notesWithBalanceCount} notas con remanente`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-REP-04"
        title="REP 2.0 Emitidos"
        value={totalRepCount.toString()}
        delta={`${stampedRepCount} timbrados SAT`}
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-REP-05"
        title={t('Cobranza Amparada')}
        value={`$${totalRepCollected.toLocaleString()}`}
        delta="Complementos Pago SAT"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-REP-06"
        title={t('Pronóstico Cartera')}
        value={`$${totalForecastAmount.toLocaleString()}`}
        delta={`${forecastItems.length} facturas`}
        deltaStatus="cryo"
      />
    </div>
  );
}
