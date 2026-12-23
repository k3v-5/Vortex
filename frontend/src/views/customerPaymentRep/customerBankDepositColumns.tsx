import { CheckCircle } from 'lucide-react';
import {
  VortexDataTableColumn,
  VortexButton,
  VortexStatusBadge,
  VortexCopyChip,
} from '../../components/vortex';
import { CustomerBankDepositDto } from '../../types/modular-engine';

export function getCustomerBankDepositColumns(
  handleOpenReconcile: (dep: CustomerBankDepositDto) => void,
  handleOpenNewApplication: (dep: CustomerBankDepositDto) => void
): VortexDataTableColumn<CustomerBankDepositDto>[] {
  return [
    {
      id: 'folio',
      header: 'Folio',
      render: (dep: CustomerBankDepositDto) => (
        <span className="font-semibold text-[var(--vtx-semanticCryoText)]">
          <VortexCopyChip value={dep.folio} />
        </span>
      ),
    },
    {
      id: 'clienteNombre',
      header: 'Cliente / Beneficiario',
      render: (dep: CustomerBankDepositDto) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{dep.clienteNombre}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{dep.rfcCliente || 'RFC General'}</div>
        </div>
      ),
    },
    {
      id: 'fechaDeposito',
      header: 'Fecha Depósito',
      render: (dep: CustomerBankDepositDto) => (
        <span className="text-[var(--vtx-textSecondary)]">
          {new Date(dep.fechaDeposito).toLocaleDateString('es-MX')}
        </span>
      ),
    },
    {
      id: 'bancoNombre',
      header: 'Banco Receptor',
      render: (dep: CustomerBankDepositDto) => (
        <div>
          <div className="text-[var(--vtx-textPrimary)]">{dep.bancoNombre}</div>
          <div className="text-xs text-[var(--vtx-textMuted)] font-mono">Ref: {dep.referenciaSpei || 'N/A'}</div>
        </div>
      ),
    },
    {
      id: 'importeTotal',
      header: 'Importe Total',
      align: 'right',
      render: (dep: CustomerBankDepositDto) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">
          ${dep.importeTotal.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'saldoDisponible',
      header: 'Saldo Disponible',
      align: 'right',
      render: (dep: CustomerBankDepositDto) => (
        <span className="font-bold text-[var(--vtx-semanticOkText)]">
          ${dep.saldoDisponible.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'conciliado',
      header: 'Conciliado SPEI',
      align: 'center',
      render: (dep: CustomerBankDepositDto) =>
        dep.conciliado ? (
          <span className="inline-flex items-center gap-1 text-[var(--vtx-semanticOkText)] bg-[var(--vtx-semanticOkBg)] px-2.5 py-0.5 rounded-full text-xs font-semibold">
            <CheckCircle className="w-3 h-3" /> Conciliado
          </span>
        ) : (
          <span className="inline-flex items-center gap-1 text-[var(--vtx-semanticWarnText)] bg-[var(--vtx-semanticWarnBg)] px-2.5 py-0.5 rounded-full text-xs font-semibold">
            Pendiente SPEI
          </span>
        ),
    },
    {
      id: 'estatus',
      header: 'Estatus',
      align: 'center',
      render: (dep: CustomerBankDepositDto) => (
        <VortexStatusBadge
          status={
            dep.estatus === 'AplicadoTotal'
              ? 'success'
              : dep.estatus === 'AplicadoParcial'
              ? 'info'
              : 'warning'
          }
          labelOverride={dep.estatus}
        />
      ),
    },
    {
      id: 'acciones',
      header: 'Acciones',
      align: 'right',
      render: (dep: CustomerBankDepositDto) => (
        <div className="flex items-center justify-end gap-1" onClick={(e) => e.stopPropagation()}>
          {!dep.conciliado && (
            <VortexButton
              size="xs"
              variant="secondary"
              onClick={() => handleOpenReconcile(dep)}
            >
              Conciliar SPEI
            </VortexButton>
          )}
          {dep.saldoDisponible > 0.05 && (
            <VortexButton
              size="xs"
              variant="primary"
              onClick={() => handleOpenNewApplication(dep)}
            >
              Aplicar a Facturas
            </VortexButton>
          )}
        </div>
      ),
    },
  ];
}
