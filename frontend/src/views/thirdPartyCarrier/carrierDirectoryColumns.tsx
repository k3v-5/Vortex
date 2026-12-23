import {
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton,
  VortexThemeTokens,
} from '../../components/vortex';
import {
  ThirdPartyCarrierDto,
  CarrierAssignedEquipmentDto,
} from '../../types/modular-engine';

export const createCarrierColumns = (
  _tokens: VortexThemeTokens,
  _t: (key: string, defaultVal?: string) => string,
  openBankModal: (carrier: ThirdPartyCarrierDto) => void,
  openEquipModal: (carrier: ThirdPartyCarrierDto) => void
): VortexDataTableColumn<ThirdPartyCarrierDto>[] => [
  {
    id: 'code',
    header: 'Código',
    accessor: (c: ThirdPartyCarrierDto) => (
      <span className="font-semibold text-[var(--vtx-accentPrimary)]">{c.code}</span>
    ),
  },
  {
    id: 'businessName',
    header: 'Razón Social Fiscal',
    accessor: (c: ThirdPartyCarrierDto) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{c.businessName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{c.commercialName}</div>
      </div>
    ),
  },
  {
    id: 'taxIdRfc',
    header: 'RFC',
    accessor: (c: ThirdPartyCarrierDto) => (
      <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{c.taxIdRfc}</span>
    ),
  },
  {
    id: 'carrierType',
    header: 'Tipo Permisionario',
    accessor: (c: ThirdPartyCarrierDto) => (
      <span className="px-2 py-0.5 rounded text-xs bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] border border-[var(--vtx-borderDefault)]">
        {c.carrierType}
      </span>
    ),
  },
  {
    id: 'sctPermitNumber',
    header: 'Permiso SCT',
    accessor: (c: ThirdPartyCarrierDto) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">{c.sctPermitNumber}</span>
    ),
  },
  {
    id: 'location',
    header: 'Ubicación',
    accessor: (c: ThirdPartyCarrierDto) => (
      <span className="text-xs text-[var(--vtx-textMuted)]">{c.city}, {c.state}</span>
    ),
  },
  {
    id: 'ctpat',
    header: 'Seguridad',
    accessor: (c: ThirdPartyCarrierDto) => (
      c.requiresCtpatCertification ? (
        <VortexStatusBadge status="ACTIVE" labelOverride="CERTIFICADO" />
      ) : (
        <span className="text-[var(--vtx-textMuted)] text-xs">No</span>
      )
    ),
  },
  {
    id: 'status',
    header: 'Estatus',
    accessor: (c: ThirdPartyCarrierDto) => (
      <VortexStatusBadge
        status={c.status === 'Activo' ? 'ACTIVE' : 'INACTIVE'}
        labelOverride={c.status}
      />
    ),
  },
  {
    id: 'actions',
    header: 'Acciones',
    accessor: (c: ThirdPartyCarrierDto) => (
      <div className="flex justify-end gap-1.5">
        <VortexButton
          variant="secondary"
          size="xs"
          onClick={() => openBankModal(c)}
          title="Cuentas Bancarias CLABE"
        >
          Cuentas
        </VortexButton>
        <VortexButton
          variant="primary"
          size="xs"
          onClick={() => openEquipModal(c)}
          title="Alta de Tractocamión / Remolque"
        >
          + Equipo
        </VortexButton>
      </div>
    ),
  },
];

export const createEquipmentColumns = (
  _tokens: VortexThemeTokens,
  _t: (key: string, defaultVal?: string) => string
): VortexDataTableColumn<CarrierAssignedEquipmentDto>[] => [
  {
    id: 'economicNumber',
    header: 'No. Económico',
    accessor: (eq: CarrierAssignedEquipmentDto) => (
      <span className="font-semibold text-[var(--vtx-accentPrimary)]">{eq.economicNumber}</span>
    ),
  },
  {
    id: 'licensePlate',
    header: 'Placas Tractor',
    accessor: (eq: CarrierAssignedEquipmentDto) => (
      <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">
        {eq.licensePlate} ({eq.vehicleYear})
      </span>
    ),
  },
  {
    id: 'vehicleConfiguration',
    header: 'Config.',
    accessor: (eq: CarrierAssignedEquipmentDto) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">{eq.vehicleConfiguration}</span>
    ),
  },
  {
    id: 'driver',
    header: 'Operador Permisionario',
    accessor: (eq: CarrierAssignedEquipmentDto) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{eq.driverFullName}</div>
        <div className="text-[11px] text-[var(--vtx-textMuted)]">RFC: {eq.driverTaxIdRfc || 'N/A'}</div>
      </div>
    ),
  },
  {
    id: 'driverLicenseNumber',
    header: 'Licencia Federal',
    accessor: (eq: CarrierAssignedEquipmentDto) => (
      <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{eq.driverLicenseNumber || 'N/A'}</span>
    ),
  },
  {
    id: 'trailer',
    header: 'Remolque (Caja)',
    accessor: (eq: CarrierAssignedEquipmentDto) => (
      <span className="text-xs font-mono text-[var(--vtx-textPrimary)]">
        {eq.trailer1Plate} ({eq.trailer1Type})
      </span>
    ),
  },
  {
    id: 'insurance',
    header: 'Póliza Seguro',
    accessor: (eq: CarrierAssignedEquipmentDto) => (
      <div>
        <div className="text-xs text-[var(--vtx-textPrimary)]">{eq.insuranceCarrier}</div>
        <div className="text-[11px] text-[var(--vtx-textMuted)] font-mono">{eq.insurancePolicyNumber}</div>
      </div>
    ),
  },
  {
    id: 'expiration',
    header: 'Vigencia Seguro',
    accessor: (eq: CarrierAssignedEquipmentDto) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">{eq.insuranceExpirationDate.slice(0, 10)}</span>
    ),
  },
  {
    id: 'status',
    header: 'Estatus',
    accessor: (eq: CarrierAssignedEquipmentDto) => (
      <VortexStatusBadge
        status={eq.status === 'Disponible' ? 'ACTIVE' : 'WARNING'}
        labelOverride={eq.status}
      />
    ),
  },
];
