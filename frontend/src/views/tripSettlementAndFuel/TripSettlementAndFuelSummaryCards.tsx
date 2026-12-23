import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { TripSettlementSummary, FuelLoadSummary } from '../../types/modular-engine';

interface TripSettlementAndFuelSummaryCardsProps {
  settlements: TripSettlementSummary[];
  fuelLoads: FuelLoadSummary[];
}

export const TripSettlementAndFuelSummaryCards = ({
  settlements,
  fuelLoads,
}: TripSettlementAndFuelSummaryCardsProps) => {
  const { t } = useVortexI18n();
  const totalSettlements = settlements.length;
  const pendingAuth = settlements.filter(s => s.status === 'BORRADOR' || s.status === 'EN_REVISION').length;
  const totalDisbursed = settlements.filter(s => s.status === 'PAGADA').reduce((sum, s) => sum + s.netAmountToPay, 0);
  const totalFuelLiters = fuelLoads.reduce((sum, f) => sum + f.liters, 0);

  return (
    <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
      <VortexKpiCard
        code="ST-KPI-01"
        title="Total Liquidaciones"
        value={totalSettlements.toString()}
        delta={`${settlements.filter(s => s.status === 'AUTORIZADA' || s.status === 'PAGADA').length} validadas`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="ST-KPI-02"
        title="Pendientes Revisión"
        value={pendingAuth.toString()}
        delta={pendingAuth > 0 ? 'Requiere autorización' : 'Al día'}
        deltaStatus={pendingAuth > 0 ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="ST-KPI-03"
        title="Total Diésel Registrado"
        value={`${totalFuelLiters.toLocaleString('en-US', { maximumFractionDigits: 0 })} L`}
        delta={`${fuelLoads.length} cargas registradas`}
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="ST-KPI-04"
        title={t('Monto Dispersado')}
        value={`$${totalDisbursed.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`}
        delta="SPEI / Transferencias pagadas"
        deltaStatus="ok"
      />
    </div>
  );
};
