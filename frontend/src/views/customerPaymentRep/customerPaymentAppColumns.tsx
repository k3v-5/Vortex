import {
  VortexDataTableColumn,
  VortexButton,
  VortexStatusBadge,
  VortexCopyChip,
} from '../../components/vortex';
import { CustomerPaymentApplicationDto } from '../../types/modular-engine';

export function getCustomerPaymentAppColumns(
  handleOpenStamp: (appItem: CustomerPaymentApplicationDto) => void,
  handleCancelApplication: (appId: number) => void
): VortexDataTableColumn<CustomerPaymentApplicationDto>[] {
  return [
    {
      id: 'folio',
      header: 'Folio Aplicación',
      render: (app: CustomerPaymentApplicationDto) => (
        <span className="font-semibold text-[var(--vtx-semanticCryoText)]">
          <VortexCopyChip value={app.folio} />
        </span>
      ),
    },
    {
      id: 'clienteNombre',
      header: 'Cliente',
      render: (app: CustomerPaymentApplicationDto) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">{app.clienteNombre}</span>
      ),
    },
    {
      id: 'fechaAplicacion',
      header: 'Fecha Aplicación',
      render: (app: CustomerPaymentApplicationDto) => (
        <span className="text-[var(--vtx-textSecondary)]">
          {new Date(app.fechaAplicacion).toLocaleString('es-MX')}
        </span>
      ),
    },
    {
      id: 'montoTotalAplicado',
      header: 'Monto Total Aplicado',
      align: 'right',
      render: (app: CustomerPaymentApplicationDto) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">
          ${app.montoTotalAplicado.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'saldoRestanteDeposito',
      header: 'Saldo Restante Depósito',
      align: 'right',
      render: (app: CustomerPaymentApplicationDto) => (
        <span className="text-[var(--vtx-textSecondary)]">
          ${app.saldoRestanteDeposito.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'partidas',
      header: 'Partidas Factura',
      align: 'center',
      render: (app: CustomerPaymentApplicationDto) => (
        <span className="font-semibold text-[var(--vtx-semanticCryoText)]">
          {app.partidas.length} facturas
        </span>
      ),
    },
    {
      id: 'estatus',
      header: 'Estatus',
      align: 'center',
      render: (app: CustomerPaymentApplicationDto) => (
        <VortexStatusBadge
          status={
            app.estatus === 'Timbrado'
              ? 'success'
              : app.estatus === 'Cancelado'
              ? 'danger'
              : 'info'
          }
          labelOverride={app.estatus}
        />
      ),
    },
    {
      id: 'acciones',
      header: 'Acciones',
      align: 'right',
      render: (app: CustomerPaymentApplicationDto) => (
        <div className="flex items-center justify-end gap-1.5">
          {app.estatus === 'Aplicado' && (
            <>
              <VortexButton
                size="xs"
                variant="cryo"
                onClick={() => handleOpenStamp(app)}
              >
                Timbrar REP 2.0
              </VortexButton>
              <VortexButton
                size="xs"
                variant="danger"
                onClick={() => handleCancelApplication(app.id)}
              >
                Cancelar
              </VortexButton>
            </>
          )}
        </div>
      ),
    },
  ];
}
