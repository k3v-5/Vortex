import {
  YardInternalMoveOrderDto,
  YardManeuverVoucherDto,
  ReconcileManeuverInvoiceRequest,
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexStatusBadge,
  VortexDataGridColumn,
  VortexCopyChip,
} from '../../components/vortex';

export interface MovementVoucherColumnHandlers {
  handleCompleteMove: (id: number) => void;
  setSelectedVoucherForRecon: (voucher: YardManeuverVoucherDto) => void;
  setReconForm: (form: ReconcileManeuverInvoiceRequest) => void;
  setIsReconcileModalOpen: (open: boolean) => void;
  userName?: string;
}

export const getMoveColumns = (handlers: MovementVoucherColumnHandlers): VortexDataGridColumn<YardInternalMoveOrderDto>[] => [
  {
    key: 'moveFolio',
    header: 'Folio Movimiento',
    width: 160,
    render: (row) => <VortexCopyChip value={row.moveFolio} />,
  },
  {
    key: 'vehicleEconomicNumber',
    header: 'Unidad',
    width: 130,
    render: (row) => <span className="font-bold text-[var(--vtx-textPrimary)]">{row.vehicleEconomicNumber}</span>,
  },
  {
    key: 'slots',
    header: 'Origen → Destino',
    width: 180,
    render: (row) => (
      <div className="flex items-center space-x-1.5 text-xs font-semibold">
        <span className="px-2 py-0.5 bg-[var(--vtx-bgElevated)] rounded">{row.sourceSlotNumber || 'Andén'}</span>
        <span className="text-[var(--vtx-textMuted)]">→</span>
        <span className="px-2 py-0.5 bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] rounded">
          {row.targetSlotNumber}
        </span>
      </div>
    ),
  },
  {
    key: 'yardDriverEmployeeName',
    header: 'Maniobrista / Chofer',
    width: 200,
    render: (row) => (
      <div>
        <div className="text-sm font-medium text-[var(--vtx-textPrimary)]">{row.yardDriverEmployeeName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{row.moveReason}</div>
      </div>
    ),
  },
  {
    key: 'priority',
    header: 'Prioridad',
    width: 120,
    render: (row) => (
      <VortexStatusBadge
        status={row.priority === 'HIGH' || row.priority === 'URGENT' ? 'DANGER' : 'INFO'}
        labelOverride={row.priority}
      />
    ),
  },
  {
    key: 'moveStatus',
    header: 'Estatus',
    width: 140,
    render: (row) => (
      <VortexStatusBadge
        status={row.moveStatus === 'COMPLETED' ? 'APPROVED' : 'WARNING'}
        labelOverride={row.moveStatus === 'COMPLETED' ? 'Completado' : 'Pendiente'}
      />
    ),
  },
  {
    key: 'actions',
    header: 'Acciones',
    width: 140,
    render: (row) =>
      row.moveStatus !== 'COMPLETED' ? (
        <VortexButton
          variant="cryo"
          size="sm"
          onClick={() => handlers.handleCompleteMove(row.id)}
        >
          Completar
        </VortexButton>
      ) : (
        <span className="text-xs text-[var(--vtx-semanticOkText)] font-semibold">Concluido</span>
      ),
  },
];

export const getVoucherColumns = (handlers: MovementVoucherColumnHandlers): VortexDataGridColumn<YardManeuverVoucherDto>[] => [
  {
    key: 'voucherFolio',
    header: 'Folio Vale',
    width: 150,
    render: (row) => <VortexCopyChip value={row.voucherFolio} />,
  },
  {
    key: 'maneuverProviderName',
    header: 'Proveedor de Maniobras',
    width: 240,
    render: (row) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{row.maneuverProviderName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{row.maneuverType} • {row.laborPersonnelCount} personas</div>
      </div>
    ),
  },
  {
    key: 'totalAmount',
    header: 'Total Convenido',
    width: 150,
    render: (row) => (
      <div className="font-bold text-[var(--vtx-textPrimary)]">
        ${row.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {row.currency}
      </div>
    ),
  },
  {
    key: 'voucherStatus',
    header: 'Estatus Vale',
    width: 130,
    render: (row) => (
      <VortexStatusBadge
        status={row.voucherStatus === 'INVOICED' ? 'APPROVED' : 'INFO'}
        labelOverride={row.voucherStatus === 'INVOICED' ? 'Facturado' : 'Emitido'}
      />
    ),
  },
  {
    key: 'actions',
    header: 'Acciones',
    width: 170,
    render: (row) =>
      row.voucherStatus !== 'INVOICED' ? (
        <VortexButton
          variant="cryo"
          size="sm"
          onClick={() => {
            handlers.setSelectedVoucherForRecon(row);
            handlers.setReconForm({
              maneuverVoucherId: row.id,
              vendorTaxIdRfc: '',
              vendorLegalName: row.maneuverProviderName,
              invoiceUuid: '',
              invoiceSeriesFolio: '',
              invoicedAmount: row.totalAmount,
              reconciledByUserName: handlers.userName || '',
            });
            handlers.setIsReconcileModalOpen(true);
          }}
        >
          Conciliar SAT
        </VortexButton>
      ) : (
        <span className="text-xs text-[var(--vtx-semanticCryoText)] font-semibold">Conciliado SAT</span>
      ),
  },
];
