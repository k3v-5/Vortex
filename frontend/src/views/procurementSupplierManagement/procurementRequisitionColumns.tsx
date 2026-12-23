import { VortexButton, VortexStatusBadge } from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import type { SupplyRequisitionDto, AuthorizeRequisitionRequest } from '../../types/modular-engine';

interface RequisitionColumnsOptions {
  tokens: any;
  authorizeForm: AuthorizeRequisitionRequest;
  setAuthorizeForm: (form: AuthorizeRequisitionRequest) => void;
  setIsAuthorizeModalOpen: (open: boolean) => void;
}

export function getRequisitionColumns({
  tokens,
  authorizeForm,
  setAuthorizeForm,
  setIsAuthorizeModalOpen,
}: RequisitionColumnsOptions): VortexDataTableColumn<SupplyRequisitionDto>[] {
  return [
    {
      id: 'requisitionFolio',
      header: 'Folio',
      accessor: 'requisitionFolio',
      sortable: true,
      render: (row) => (
        <span className="font-mono font-medium" style={{ color: tokens.accentPrimary }}>
          {row.requisitionFolio}
        </span>
      ),
    },
    {
      id: 'requester',
      header: 'Solicitante / Depto',
      accessor: 'requestedByWorkerName',
      sortable: true,
      render: (row) => (
        <div>
          <div className="font-medium" style={{ color: tokens.textPrimary }}>
            {row.requestedByWorkerName}
          </div>
          <div className="text-xs" style={{ color: tokens.textMuted }}>
            {row.department}
          </div>
        </div>
      ),
    },
    {
      id: 'priority',
      header: 'Prioridad',
      accessor: 'priority',
      align: 'center',
      render: (row) => <VortexStatusBadge status={row.priority} />,
    },
    {
      id: 'unit',
      header: 'Unidad',
      accessor: 'targetUnitEconomicNumber',
      align: 'center',
      render: (row) => (
        <span className="font-mono text-xs" style={{ color: tokens.textPrimary }}>
          {row.targetUnitEconomicNumber || 'General'}
        </span>
      ),
    },
    {
      id: 'estimatedTotalCost',
      header: 'Costo Estimado',
      accessor: 'estimatedTotalCost',
      align: 'right',
      render: (row) => (
        <span className="font-mono font-medium" style={{ color: tokens.textPrimary }}>
          ${row.estimatedTotalCost.toLocaleString('es-MX', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      accessor: 'status',
      align: 'center',
      render: (row) => <VortexStatusBadge status={row.status} />,
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (row) =>
        row.status === 'SOLICITADA' ? (
          <VortexButton
            variant="secondary"
            size="xs"
            onClick={(e) => {
              e?.stopPropagation();
              setAuthorizeForm({ ...authorizeForm, requisitionId: row.id });
              setIsAuthorizeModalOpen(true);
            }}
          >
            Dictaminar
          </VortexButton>
        ) : null,
    },
  ];
}
