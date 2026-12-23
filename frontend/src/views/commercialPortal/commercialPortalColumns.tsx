import {
  Users,
  CreditCard,
  Shield,
} from 'lucide-react';
import {
  CommercialAccountDto,
  PortalUserAccessDto,
  CommercialStatementItemDto,
} from '../../types/modular-engine';
import {
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';

export {
  getEvidencesColumns,
  getIncidentsColumns,
} from './commercialPortalEvidenceAndIncidentColumns';

export function getAccountsColumns(
  tokens: any,
  onCredit: (acc: CommercialAccountDto) => void,
  onSelectUsers: (acc: CommercialAccountDto) => void,
): VortexDataTableColumn<CommercialAccountDto>[] {
  return [
    {
      header: 'Código',
      render: (acc) => (
        <span className="font-mono font-bold" style={{ color: tokens.textPrimary }}>
          {acc.accountCode}
        </span>
      ),
    },
    {
      header: 'Razón Social',
      render: (acc) => (
        <div>
          <div className="font-semibold" style={{ color: tokens.textPrimary }}>
            {acc.legalBusinessName}
          </div>
          {acc.commercialTradeName && acc.commercialTradeName !== acc.legalBusinessName && (
            <div className="text-xs" style={{ color: tokens.textMuted }}>
              {acc.commercialTradeName}
            </div>
          )}
        </div>
      ),
    },
    {
      header: 'RFC',
      render: (acc) => <span className="font-mono" style={{ color: tokens.textPrimary }}>{acc.taxIdRfc}</span>,
    },
    {
      header: 'Tipo',
      render: (acc) => {
        const typeStr = acc.accountType === 'Client' || acc.accountType === 1
          ? 'Cliente'
          : acc.accountType === 'Vendor' || acc.accountType === 2
          ? 'Proveedor'
          : 'Mixto';
        return <VortexStatusBadge status="CRYO" labelOverride={typeStr} />;
      },
    },
    {
      header: 'Límite Crédito',
      align: 'right',
      render: (acc) => (
        <span className="font-mono font-medium" style={{ color: tokens.textPrimary }}>
          ${acc.creditLimitAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Saldo Vigente',
      align: 'right',
      render: (acc) => (
        <span className="font-mono" style={{ color: tokens.textPrimary }}>
          ${acc.currentBalanceDue.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Días Crédito',
      align: 'center',
      render: (acc) => <span style={{ color: tokens.textPrimary }}>{acc.creditDaysAllowed} d</span>,
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (acc) => (
        acc.isCreditBlocked ? (
          <VortexStatusBadge status="CRIT" labelOverride="Crédito Bloqueado" />
        ) : (
          <VortexStatusBadge status="OK" labelOverride="Activo" />
        )
      ),
    },
    {
      header: 'Acciones',
      align: 'center',
      render: (acc) => (
        <div className="flex items-center justify-center gap-1.5">
          <VortexButton
            size="xs"
            variant="secondary"
            onClick={() => onCredit(acc)}
          >
            <CreditCard className="w-3.5 h-3.5 mr-1" /> Crédito
          </VortexButton>
          <VortexButton
            size="xs"
            variant="ghost"
            onClick={() => onSelectUsers(acc)}
          >
            <Users className="w-3.5 h-3.5 mr-1" /> Usuarios
          </VortexButton>
        </div>
      ),
    },
  ];
}

export function getPortalUsersColumns(tokens: any): VortexDataTableColumn<PortalUserAccessDto>[] {
  return [
    {
      header: 'Usuario',
      render: (u) => (
        <span className="font-mono font-bold" style={{ color: tokens.textPrimary }}>
          {u.username}
        </span>
      ),
    },
    {
      header: 'Nombre Completo',
      render: (u) => <span className="font-medium" style={{ color: tokens.textPrimary }}>{u.fullName}</span>,
    },
    {
      header: 'Correo Electrónico',
      render: (u) => <span style={{ color: tokens.textMuted }}>{u.email}</span>,
    },
    {
      header: 'Rol Portal',
      render: (u) => <VortexStatusBadge status="CRYO" labelOverride={String(u.userRole)} />,
    },
    {
      header: 'MFA',
      align: 'center',
      render: (u) => (
        u.isMfaRequired ? (
          <span className="inline-flex items-center text-xs font-semibold" style={{ color: tokens.semanticOkText }}>
            <Shield className="w-3.5 h-3.5 mr-1" /> Requerido
          </span>
        ) : (
          <span className="text-xs" style={{ color: tokens.textMuted }}>Opcional</span>
        )
      ),
    },
    {
      header: 'Último Acceso',
      align: 'center',
      render: (u) => (
        <span className="text-xs" style={{ color: tokens.textMuted }}>
          {u.lastLoginAtUtc
            ? new Date(u.lastLoginAtUtc).toLocaleDateString('es-MX', {
                day: '2-digit',
                month: 'short',
                year: 'numeric',
                hour: '2-digit',
                minute: '2-digit',
              })
            : 'Sin accesos'}
        </span>
      ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (u) => (
        <VortexStatusBadge
          status={u.isActive ? 'OK' : 'CRIT'}
          labelOverride={u.isActive ? 'Activo' : 'Suspendido'}
        />
      ),
    },
  ];
}

export function getStatementsColumns(tokens: any): VortexDataTableColumn<CommercialStatementItemDto>[] {
  return [
    {
      header: 'Factura',
      render: (st) => (
        <span className="font-mono font-bold" style={{ color: tokens.textPrimary }}>
          {st.invoiceFolio}
        </span>
      ),
    },
    {
      header: 'Folio Fiscal SAT (UUID)',
      render: (st) => <span className="font-mono text-xs" style={{ color: tokens.textMuted }}>{st.fiscalUuid}</span>,
    },
    {
      header: 'Fecha Emisión',
      render: (st) => (
        <span className="text-xs" style={{ color: tokens.textMuted }}>
          {new Date(st.issueDateUtc).toLocaleDateString('es-MX')}
        </span>
      ),
    },
    {
      header: 'Vencimiento',
      render: (st) => (
        <span className="text-xs" style={{ color: tokens.textMuted }}>
          {new Date(st.dueDateUtc).toLocaleDateString('es-MX')}
        </span>
      ),
    },
    {
      header: 'Total Factura',
      align: 'right',
      render: (st) => (
        <span className="font-mono font-medium" style={{ color: tokens.textPrimary }}>
          ${st.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Saldo Insoluto',
      align: 'right',
      render: (st) => (
        <span className="font-mono font-bold" style={{ color: tokens.textPrimary }}>
          ${st.outstandingBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Días Vencido',
      align: 'center',
      render: (st) => (
        st.daysOverdue > 0 ? (
          <span className="text-xs font-bold" style={{ color: tokens.semanticCritText }}>
            {st.daysOverdue} d
          </span>
        ) : (
          <span className="text-xs" style={{ color: tokens.semanticOkText }}>Al corriente</span>
        )
      ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (st) => (
        <VortexStatusBadge
          status={st.status === 'PAGADO' ? 'OK' : st.daysOverdue > 0 ? 'CRIT' : 'WARN'}
          labelOverride={st.status}
        />
      ),
    },
  ];
}
