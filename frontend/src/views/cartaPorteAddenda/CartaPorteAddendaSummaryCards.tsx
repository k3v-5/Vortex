import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { CartaPorteDashboardSummaryDto } from '../../types/modular-engine';

interface CartaPorteAddendaSummaryCardsProps {
  dashboard: CartaPorteDashboardSummaryDto | null;
}

export const CartaPorteAddendaSummaryCards = ({
  dashboard,
}: CartaPorteAddendaSummaryCardsProps) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 sm:grid-cols-4 lg:grid-cols-8 gap-3">
      <VortexKpiCard
        code="CP-01"
        title="Total Cartas"
        value={dashboard?.totalCartaPorteIssued ?? 0}
        delta="Emitidas"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="CP-02"
        title="Timbradas SAT"
        value={dashboard?.totalCartaPorteStamped ?? 0}
        delta="SAT 3.1"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="CP-03"
        title="Borradores"
        value={dashboard?.totalCartaPorteDrafts ?? 0}
        delta="En captura"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="CP-04"
        title="Canceladas"
        value={dashboard?.totalCartaPorteCancelled ?? 0}
        delta="Acuse SAT"
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="CP-05"
        title={t('Flete Facturado')}
        value={`$${(dashboard?.totalFreightBilled ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 0, maximumFractionDigits: 0 })}`}
        delta="Facturado"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="CP-06"
        title="Toneladas"
        value={`${((dashboard?.totalTonnageTransportedKg ?? 0) / 1000).toFixed(1)} Ton`}
        delta="Carga"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="CP-07"
        title={t('HazMat NOM-002')}
        value={dashboard?.totalHazMatShipments ?? 0}
        delta="Peligrosas"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="CP-08"
        title={t('Addendas EDI')}
        value={dashboard?.totalAddendasInjected ?? 0}
        delta="Inyectadas"
        deltaStatus="ok"
      />
    </div>
  );
};
