import { Eye, Globe, Anchor, Building2 } from 'lucide-react';
import {
  DistributionCenterDto,
  DistributionPortalUserDto,
} from '../../types/modular-engine';
import {
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';

export function getCenterColumns(
  onOpenDetail: (centerId: number) => void
): VortexDataTableColumn<DistributionCenterDto>[] {
  return [
    {
      id: 'code',
      header: 'Código',
      key: 'code',
      render: (row) => <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{row.code}</span>,
    },
    {
      id: 'commercialName',
      header: 'Nombre Comercial',
      render: (row) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{row.commercialName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{row.legalName}</div>
        </div>
      ),
    },
    {
      id: 'facilityType',
      header: 'Tipo de Instalación',
      render: (row) => (
        <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textPrimary)]">
          {row.facilityType}
        </span>
      ),
    },
    {
      id: 'taxId',
      header: 'RFC / Identificación',
      key: 'taxId',
      render: (row) => <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{row.taxId}</span>,
    },
    {
      id: 'zone',
      header: 'Zona',
      key: 'zone',
    },
    {
      id: 'nodeType',
      header: 'Tipo Nodo',
      render: (row) => (
        <div className="flex items-center gap-1.5">
          {row.isBorderCrossing && (
            <span title="Cruce Fronterizo" className="text-[var(--vtx-semanticWarnText)]">
              <Globe className="w-4 h-4 inline" />
            </span>
          )}
          {row.isSeaport && (
            <span title="Puerto Marítimo" className="text-[var(--vtx-semanticCryoText)]">
              <Anchor className="w-4 h-4 inline" />
            </span>
          )}
          {row.isWarehouse && (
            <span title="Almacén de Depósito" className="text-[var(--vtx-semanticOkText)]">
              <Building2 className="w-4 h-4 inline" />
            </span>
          )}
        </div>
      ),
    },
    {
      id: 'status',
      header: 'Estado',
      render: (row) => (
        <VortexStatusBadge
          status={row.isActive ? 'success' : 'error'}
          labelOverride={row.isActive ? 'Activo' : 'Inactivo'}
        />
      ),
    },
    {
      id: 'actions',
      header: 'Acciones',
      render: (row) => (
        <div className="text-right">
          <VortexButton
            variant="secondary"
            size="sm"
            icon={Eye}
            onClick={() => onOpenDetail(row.id)}
          >
            Expediente
          </VortexButton>
        </div>
      ),
    },
  ];
}

export const portalUserColumns: VortexDataTableColumn<DistributionPortalUserDto>[] = [
  {
    id: 'username',
    header: 'Usuario',
    key: 'username',
    render: (row) => <span className="font-mono text-[var(--vtx-semanticCryoText)]">{row.username}</span>,
  },
  {
    id: 'fullName',
    header: 'Nombre Completo',
    key: 'fullName',
    render: (row) => <span className="text-[var(--vtx-textPrimary)]">{row.fullName}</span>,
  },
  {
    id: 'email',
    header: 'Correo Electrónico',
    key: 'email',
    render: (row) => <span className="font-mono">{row.email}</span>,
  },
  {
    id: 'role',
    header: 'Rol Asignado',
    key: 'role',
  },
  {
    id: 'status',
    header: 'Estado',
    render: (row) => (
      <VortexStatusBadge
        status={row.isActive ? 'success' : 'error'}
        labelOverride={row.isActive ? 'Habilitado' : 'Bloqueado'}
      />
    ),
  },
];
