import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { CorporateSecurityKpiDto } from '../../types/modular-engine';

export interface CorporateSecuritySummaryCardsProps {
  kpis: CorporateSecurityKpiDto | null;
}

export const CorporateSecuritySummaryCards: React.FC<CorporateSecuritySummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-6">
      <VortexKpiCard
        code="KPI-SEC-01"
        title="Usuarios Activos"
        value={kpis?.totalActiveUsers.toString() || '0'}
        delta="+4% mes"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-SEC-02"
        title={t('Cuentas Bloqueadas')}
        value={kpis?.lockedOutAccountsCount.toString() || '0'}
        delta={kpis?.lockedOutAccountsCount ? 'Atención' : 'Normal'}
        deltaStatus={kpis?.lockedOutAccountsCount ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-SEC-03"
        title="Rotaciones Próximas"
        value={kpis?.pendingPasswordRotationsCount.toString() || '0'}
        delta="Vigencia 7d"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-SEC-04"
        title={t('Correos Enviados Hoy')}
        value={kpis?.emailsSentTodayCount.toString() || '0'}
        delta="100% SMTP OK"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-SEC-05"
        title="Repositorio Archivos"
        value={kpis?.totalRepositoryFilesCount.toString() || '0'}
        delta={`${kpis?.storageUsedMb.toFixed(1) || '0'} MB usados`}
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-SEC-06"
        title={t('Bases y Sucursales')}
        value={`${kpis?.activeBranchesCount || 0} Terminales`}
        delta={`${kpis?.totalShareholdersCount || 0} Accionistas`}
        deltaStatus="ok"
      />
    </div>
  );
};
