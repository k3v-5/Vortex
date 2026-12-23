import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { CartaPorteSummaryDto } from './cartaPorte31Types';

interface CartaPorte31SummaryCardsProps {
  summary: CartaPorteSummaryDto | null;
}

export const CartaPorte31SummaryCards: React.FC<CartaPorte31SummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  if (!summary) return null;

  return (
    <div className="grid grid-cols-2 md:grid-cols-4 lg:grid-cols-7 gap-4">
      <VortexKpiCard
        code="CP-01"
        title="Total CP 3.1"
        value={summary.totalComprobantes}
        delta="Registros"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="CP-02"
        title="Timbrados SAT"
        value={summary.timbradoSatCount}
        delta="Con UUID / IdCCP"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="CP-03"
        title="Validados Listo"
        value={summary.validadoListoTimbrarCount}
        delta="Reglas SAT OK"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="CP-04"
        title={t('En Borrador')}
        value={summary.borradorCount}
        delta="En Captura"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="CP-05"
        title="Cancelados"
        value={summary.canceladoCount}
        delta="Con Acuse SAT"
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="CP-06"
        title={t('Distancia Total')}
        value={`${summary.totalDistanciaRecorridaKm.toLocaleString('es-MX')} km`}
        delta="Tramos Carretera"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="CP-07"
        title={t('Facturado MXN')}
        value={`$${summary.totalMontoFacturadoMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta="LIVA 1-A (16% - 4%)"
        deltaStatus="ok"
      />
    </div>
  );
};
