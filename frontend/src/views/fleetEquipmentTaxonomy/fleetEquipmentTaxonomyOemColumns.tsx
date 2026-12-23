import {
  VortexCopyChip,
  VortexStatusBadge,
  VortexDataTableColumn,
} from '../../components/vortex';
import {
  EquipmentManufacturerDto,
  EquipmentBrandDto,
  VehicleModelDto,
  ProductFamilyDto,
} from '../../types/modular-engine';

export const manufacturersColumns: VortexDataTableColumn<EquipmentManufacturerDto>[] = [
  {
    key: 'code',
    header: 'Código',
    render: (m) => <VortexCopyChip value={m.code} />,
  },
  {
    key: 'name',
    header: 'Nombre / Razón Social',
    render: (m) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{m.name}</div>
        {m.notes && <div className="text-xs text-[var(--vtx-textMuted)] mt-0.5">{m.notes}</div>}
      </div>
    ),
  },
  {
    key: 'countryOfOrigin',
    header: 'País',
    render: (m) => <span className="font-mono">{m.countryOfOrigin}</span>,
  },
  {
    key: 'category',
    header: 'Categoría',
    render: (m) => (
      <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] border border-[var(--vtx-borderStrong)]">
        {m.category}
      </span>
    ),
  },
  {
    key: 'taxId',
    header: 'RFC / Tax ID',
    render: (m) => <span className="font-mono text-xs">{m.taxId}</span>,
  },
  {
    key: 'support',
    header: 'Soporte Técnico',
    render: (m) => (
      <div className="text-xs">
        {m.supportPhone && <div>{m.supportPhone}</div>}
        {m.contactEmail && <div className="text-[var(--vtx-textMuted)]">{m.contactEmail}</div>}
      </div>
    ),
  },
  {
    key: 'warranty',
    header: 'Garantía Directa',
    align: 'center',
    render: (m) =>
      m.hasDirectWarrantyChannel ? (
        <span className="text-[var(--vtx-semanticOkText)] font-medium text-xs">Sí (Directo)</span>
      ) : (
        <span className="text-[var(--vtx-textMuted)] text-xs">Distribuidor</span>
      ),
  },
  {
    key: 'status',
    header: 'Estatus',
    align: 'center',
    render: (m) => (
      <VortexStatusBadge
        status={m.isActive ? 'ACTIVE' : 'INACTIVE'}
        labelOverride={m.isActive ? 'ACTIVO' : 'INACTIVO'}
      />
    ),
  },
];

export const brandsColumns: VortexDataTableColumn<EquipmentBrandDto>[] = [
  {
    key: 'code',
    header: 'Código',
    render: (b) => <VortexCopyChip value={b.code} />,
  },
  {
    key: 'name',
    header: 'Marca',
    render: (b) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{b.name}</span>,
  },
  {
    key: 'manufacturerName',
    header: 'Fabricante OEM',
    render: (b) => <span className="text-[var(--vtx-textSecondary)]">{b.manufacturerName}</span>,
  },
  {
    key: 'segment',
    header: 'Segmento',
    render: (b) => (
      <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] border border-[var(--vtx-borderStrong)]">
        {b.segment}
      </span>
    ),
  },
  {
    key: 'description',
    header: 'Descripción',
    render: (b) => <span className="text-xs text-[var(--vtx-textMuted)]">{b.description || '—'}</span>,
  },
  {
    key: 'isOemApproved',
    header: 'Homologación OEM',
    align: 'center',
    render: (b) =>
      b.isOemApproved ? (
        <span className="text-[var(--vtx-semanticOkText)] font-medium text-xs">Homologada</span>
      ) : (
        <span className="text-[var(--vtx-semanticWarnText)] text-xs">Aftermarket</span>
      ),
  },
  {
    key: 'status',
    header: 'Estatus',
    align: 'center',
    render: (b) => (
      <VortexStatusBadge
        status={b.isActive ? 'ACTIVE' : 'INACTIVE'}
        labelOverride={b.isActive ? 'ACTIVO' : 'INACTIVO'}
      />
    ),
  },
];

export const modelsColumns: VortexDataTableColumn<VehicleModelDto>[] = [
  {
    key: 'modelCode',
    header: 'Código',
    render: (mod) => <VortexCopyChip value={mod.modelCode} />,
  },
  {
    key: 'commercialName',
    header: 'Nombre Comercial',
    render: (mod) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{mod.commercialName}</span>,
  },
  {
    key: 'brandName',
    header: 'Marca',
    render: (mod) => <span className="text-[var(--vtx-textSecondary)]">{mod.brandName}</span>,
  },
  {
    key: 'vehicleCategory',
    header: 'Categoría',
    render: (mod) => (
      <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] border border-[var(--vtx-borderStrong)]">
        {mod.vehicleCategory}
      </span>
    ),
  },
  {
    key: 'defaultEngine',
    header: 'Motor Estándar',
    render: (mod) => <span className="text-xs font-mono">{mod.defaultEngine}</span>,
  },
  {
    key: 'axleConfiguration',
    header: 'Config. Ejes',
    render: (mod) => <span className="font-mono text-xs">{mod.axleConfiguration}</span>,
  },
  {
    key: 'grossVehicleWeightRatingKg',
    header: 'PBV Diseño (kg)',
    align: 'right',
    render: (mod) => (
      <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">
        {mod.grossVehicleWeightRatingKg.toLocaleString('es-MX')} kg
      </span>
    ),
  },
  {
    key: 'defaultPreventiveMaintenanceKm',
    header: 'Intervalo Mtto (km)',
    align: 'right',
    render: (mod) => (
      <span className="font-mono text-[var(--vtx-semanticOkText)]">
        {mod.defaultPreventiveMaintenanceKm.toLocaleString('es-MX')} km
      </span>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    align: 'center',
    render: (mod) => (
      <VortexStatusBadge
        status={mod.isActive ? 'ACTIVE' : 'INACTIVE'}
        labelOverride={mod.isActive ? 'ACTIVO' : 'INACTIVO'}
      />
    ),
  },
];

export const familiesColumns: VortexDataTableColumn<ProductFamilyDto>[] = [
  {
    key: 'code',
    header: 'Código',
    render: (f) => <VortexCopyChip value={f.code} />,
  },
  {
    key: 'name',
    header: 'Descripción de Familia',
    render: (f) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{f.name}</span>,
  },
  {
    key: 'classificationGroup',
    header: 'Grupo Técnico',
    render: (f) => (
      <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] border border-[var(--vtx-borderStrong)]">
        {f.classificationGroup}
      </span>
    ),
  },
  {
    key: 'satExpenseClassification',
    header: 'SAT Clasificación',
    render: (f) => <span className="font-mono text-xs">{f.satExpenseClassification}</span>,
  },
  {
    key: 'accountingAccountCode',
    header: 'Cuenta Contable',
    render: (f) => <span className="font-mono text-xs text-[var(--vtx-semanticWarnText)]">{f.accountingAccountCode}</span>,
  },
  {
    key: 'defaultCostCenter',
    header: 'Centro de Costos',
    render: (f) => <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{f.defaultCostCenter}</span>,
  },
  {
    key: 'requiresBatchOrSerialNumber',
    header: 'Rastreo Serie/Lote',
    align: 'center',
    render: (f) =>
      f.requiresBatchOrSerialNumber ? (
        <span className="text-[var(--vtx-semanticOkText)] font-medium text-xs">Obligatorio</span>
      ) : (
        <span className="text-[var(--vtx-textMuted)] text-xs">Opcional</span>
      ),
  },
  {
    key: 'status',
    header: 'Estatus',
    align: 'center',
    render: (f) => (
      <VortexStatusBadge
        status={f.isActive ? 'ACTIVE' : 'INACTIVE'}
        labelOverride={f.isActive ? 'ACTIVO' : 'INACTIVO'}
      />
    ),
  },
];
