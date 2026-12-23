import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexDataTable,
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import { TripDispatchExceptionDto } from '../../types/modular-engine';

interface TripDispatchExceptionsTabProps {
  exceptions: TripDispatchExceptionDto[];
  onReportException: () => void;
  onResolveException: (exc: TripDispatchExceptionDto) => void;
}

export const TripDispatchExceptionsTab: React.FC<TripDispatchExceptionsTabProps> = ({
  exceptions,
  onReportException,
  onResolveException,
}) => {
  const { t } = useVortexI18n();
  const exceptionsColumns: VortexDataTableColumn<TripDispatchExceptionDto>[] = [
    {
      header: 'Despacho',
      render: (exc) => (
        <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{exc.dispatchFolio}</span>
      ),
    },
    {
      header: 'Código Causa',
      render: (exc) => (
        <span className="text-xs font-mono font-semibold text-[var(--vtx-semanticCritText)]">
          {exc.exceptionReasonCode}
        </span>
      ),
    },
    {
      header: 'Descripción',
      render: (exc) => <span className="text-xs text-[var(--vtx-textSecondary)]">{exc.description}</span>,
    },
    {
      header: 'Demora (Min)',
      align: 'right',
      render: (exc) => (
        <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{exc.delayMinutes} min</span>
      ),
    },
    {
      header: 'Reportado Por',
      render: (exc) => <span className="text-xs text-[var(--vtx-textSecondary)]">{exc.reportedByUser}</span>,
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (exc) => (
        <VortexStatusBadge status={exc.isResolved ? 'active' : 'inactive'}>
          {exc.isResolved ? 'Resuelta' : 'Activa'}
        </VortexStatusBadge>
      ),
    },
    {
      header: 'Acciones',
      align: 'right',
      render: (exc) =>
        !exc.isResolved ? (
          <VortexButton
            variant="success"
            size="xs"
            onClick={() => onResolveException(exc)}
          >
            
            {t('Resolver')}
          </VortexButton>
        ) : null,
    },
  ];

  return (
    <div className="bg-[var(--vtx-bgSurface)] rounded-b-xl border border-[var(--vtx-borderDefault)] p-5 shadow-sm space-y-4">
      <div className="flex items-center justify-between">
        <div>
          <h3 className="font-bold text-[var(--vtx-textPrimary)] text-base">
            Bitácora de Excepciones y Retrasos de Despacho
          </h3>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Demoras de carga, fallas mecánicas previas a salida y desvíos
          </p>
        </div>
        <VortexButton variant="danger" size="sm" onClick={onReportException}>
          <Plus className="w-3.5 h-3.5 mr-1 inline" />
          Reportar Excepción
        </VortexButton>
      </div>

      <VortexDataTable
        columns={exceptionsColumns}
        data={exceptions}
        emptyMessage="No hay excepciones reportadas."
      />
    </div>
  );
};
