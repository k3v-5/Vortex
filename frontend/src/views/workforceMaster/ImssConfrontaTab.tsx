import { RefreshCw } from 'lucide-react';
import type { ImssConfrontaReportItemDto } from './types';
import {
  VortexButton,
  VortexBlockShell,
  VortexStatusBadge,
  VortexSpinner,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';

interface ImssConfrontaTabProps {
  confrontaItems: ImssConfrontaReportItemDto[];
  isLoadingConfronta: boolean;
  onRefreshConfronta: () => void;
}

export const ImssConfrontaTab = ({
  confrontaItems,
  isLoadingConfronta,
  onRefreshConfronta,
}: ImssConfrontaTabProps) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell title={t('Confronta de Nómina vs Emisión Mensual SUA IMSS')}>
      <div className="flex items-center justify-between mb-4">
        <p className="text-sm text-[var(--vtx-textMuted)]">
          Detección de diferencias entre Salario Base de Cotización (SBC) registrado en Vortex vs Sistema Único de Autodeterminación (SUA IMSS).
        </p>
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={onRefreshConfronta}
        >
          <RefreshCw className="w-3.5 h-3.5 mr-1" /> Recalcular Confronta
        </VortexButton>
      </div>

      {isLoadingConfronta ? (
        <div className="py-12 flex justify-center"><VortexSpinner /></div>
      ) : (
        <VortexDataTable
          data={confrontaItems}
          emptyMessage="No se encontraron registros de confronta."
          columns={[
            {
              key: 'employeeNumber',
              header: 'Nómina',
              render: (item) => <span className="font-mono text-[var(--vtx-semanticCryoText)] font-semibold">{item.employeeNumber}</span>,
            },
            {
              key: 'fullName',
              header: 'Colaborador',
              render: (item) => <span className="font-medium text-[var(--vtx-textPrimary)]">{item.fullName}</span>,
            },
            {
              key: 'socialSecurityNumber',
              header: 'NSS',
              render: (item) => <span className="font-mono text-[var(--vtx-textMuted)]">{item.socialSecurityNumber}</span>,
            },
            {
              key: 'systemSbc',
              header: 'SBC Vortex',
              align: 'right',
              render: (item) => <span className="font-mono text-[var(--vtx-textPrimary)]">${item.systemSbc.toFixed(2)}</span>,
            },
            {
              key: 'imssSuaSbc',
              header: 'SBC IMSS SUA',
              align: 'right',
              render: (item) => <span className="font-mono text-[var(--vtx-textPrimary)]">${item.imssSuaSbc.toFixed(2)}</span>,
            },
            {
              key: 'sbcVariance',
              header: 'Diferencia',
              align: 'right',
              render: (item) => (
                <span className={`font-mono ${item.sbcVariance !== 0 ? 'text-[var(--vtx-semanticWarnText)] font-semibold' : 'text-[var(--vtx-textMuted)]'}`}>
                  ${item.sbcVariance.toFixed(2)}
                </span>
              ),
            },
            {
              key: 'status',
              header: 'Estatus',
              align: 'center',
              render: (item) => <VortexStatusBadge status={item.hasDiscrepancy ? 'DIFERENCIA' : 'CONCILIADO'} />,
            },
            {
              key: 'notes',
              header: 'Notas Auditoría',
              render: (item) => <span className="text-[var(--vtx-textMuted)]">{item.discrepancyNotes}</span>,
            },
          ]}
        />
      )}
    </VortexBlockShell>
  );
};
