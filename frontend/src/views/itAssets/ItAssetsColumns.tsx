import { useMemo } from 'react';
import {
  VortexButton,
  VortexStatusBadge,
  VortexCopyChip,
} from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import {
  ComputerAssetDto,
  ComputerAssignmentDto,
  AssetInvoiceRecordDto,
  DigitalFileVaultItemDto,
} from '../../types/modular-engine';
import { CheckCircle2, HardDrive } from 'lucide-react';

export function useComputerColumns() {
  return useMemo<VortexDataTableColumn<ComputerAssetDto>[]>(() => [
    {
      key: 'serialNumber',
      header: 'No. Serie',
      render: (comp) => (
        <span className="font-mono font-medium flex items-center gap-2">
          {comp.serialNumber}
          <VortexCopyChip value={comp.serialNumber} />
        </span>
      ),
    },
    {
      key: 'hostname',
      header: 'Hostname / Red',
      render: (comp) => (
        <div>
          <span className="font-semibold text-xs">{comp.hostname || 'SIN_HOSTNAME'}</span>
          <div className="text-xs text-[var(--vtx-textSecondary)]">{comp.computerTypeDescription}</div>
        </div>
      ),
    },
    {
      key: 'brandModel',
      header: 'Marca y Modelo',
      render: (comp) => (
        <div>
          <div className="font-medium">{comp.brand} {comp.model}</div>
          <div className="text-xs text-[var(--vtx-textSecondary)]">Prov: {comp.vendor}</div>
        </div>
      ),
    },
    {
      key: 'hardware',
      header: 'Hardware / SO',
      render: (comp) => (
        <div className="text-xs">
          <div>{comp.processor} · {comp.ramGb} GB RAM</div>
          <div className="text-[var(--vtx-textSecondary)]">{comp.operatingSystem}</div>
        </div>
      ),
    },
    {
      key: 'commercialValue',
      header: 'Valor Comercial',
      align: 'right',
      render: (comp) => (
        <span className="font-mono font-semibold">
          ${comp.commercialValue.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN
        </span>
      ),
    },
    {
      key: 'status',
      header: 'Estatus',
      align: 'center',
      render: (comp) => <VortexStatusBadge status={comp.status} />,
    },
  ], []);
}

export function useAssignmentColumns(onReturnClick: (asg: ComputerAssignmentDto) => void) {
  return useMemo<VortexDataTableColumn<ComputerAssignmentDto>[]>(() => [
    {
      key: 'worker',
      header: 'Colaborador / Empleado',
      render: (asg) => (
        <div>
          <div className="font-medium">{asg.workerName}</div>
          <div className="text-xs text-[var(--vtx-textSecondary)]">ID Empleado: #{asg.workerId}</div>
        </div>
      ),
    },
    {
      key: 'asset',
      header: 'Equipo Asignado',
      render: (asg) => (
        <div>
          <div className="font-mono text-xs font-semibold">{asg.assetSerialNumber}</div>
          <div className="text-xs text-[var(--vtx-textSecondary)]">{asg.assetModel}</div>
        </div>
      ),
    },
    {
      key: 'assignmentDate',
      header: 'Fecha Asignación',
      render: (asg) => (
        <span className="text-xs text-[var(--vtx-textSecondary)]">
          {new Date(asg.assignmentDate).toLocaleDateString('es-MX')}
        </span>
      ),
    },
    {
      key: 'token',
      header: 'Token Responsiva Auditoría',
      render: (asg) => (
        asg.signedResponsibilityToken ? (
          <div className="flex items-center gap-1 font-mono text-xs text-[var(--vtx-semanticOkText)]">
            <CheckCircle2 className="w-3.5 h-3.5" />
            <span>{asg.signedResponsibilityToken.substring(0, 16)}...</span>
          </div>
        ) : (
          <span className="text-xs text-[var(--vtx-semanticWarnText)]">Sin firma criptográfica</span>
        )
      ),
    },
    {
      key: 'status',
      header: 'Estatus',
      align: 'center',
      render: (asg) => <VortexStatusBadge status={asg.status} />,
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'right',
      render: (asg) => (
        asg.status === 'ACTIVA' ? (
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={() => onReturnClick(asg)}
          >
            Devolver
          </VortexButton>
        ) : null
      ),
    },
  ], [onReturnClick]);
}

export function useInvoiceColumns() {
  return useMemo<VortexDataTableColumn<AssetInvoiceRecordDto>[]>(() => [
    {
      key: 'folio',
      header: 'Folio Factura',
      render: (inv) => <span className="font-mono font-semibold">{inv.invoiceFolio}</span>,
    },
    {
      key: 'vendor',
      header: 'Proveedor / Razón Social',
      render: (inv) => (
        <div>
          <div className="font-medium">{inv.vendorName}</div>
          <div className="text-xs text-[var(--vtx-textSecondary)] font-mono">{inv.vendorRfc}</div>
        </div>
      ),
    },
    {
      key: 'uuid',
      header: 'UUID SAT',
      render: (inv) => <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{inv.satCfdiUuid}</span>,
    },
    {
      key: 'depreciation',
      header: 'Depreciación',
      render: (inv) => <span className="text-xs">{inv.depreciationYears} años estándar</span>,
    },
    {
      key: 'amount',
      header: 'Monto Total',
      align: 'right',
      render: (inv) => (
        <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">
          ${inv.totalAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN
        </span>
      ),
    },
    {
      key: 'status',
      header: 'Estatus',
      align: 'center',
      render: (inv) => <VortexStatusBadge status={inv.status} />,
    },
  ], []);
}

export function useVaultColumns() {
  return useMemo<VortexDataTableColumn<DigitalFileVaultItemDto>[]>(() => [
    {
      key: 'fileName',
      header: 'Nombre Archivo',
      render: (file) => (
        <span className="font-medium flex items-center gap-2">
          <HardDrive className="w-4 h-4 text-[var(--vtx-accentPrimary)]" />
          {file.originalFileName}
        </span>
      ),
    },
    {
      key: 'purpose',
      header: 'Categoría / Propósito',
      render: (file) => <span className="text-xs">{file.documentPurpose}</span>,
    },
    {
      key: 'size',
      header: 'Tamaño',
      render: (file) => <span className="font-mono text-xs">{(file.fileSizeBytes / 1024).toFixed(1)} KB</span>,
    },
    {
      key: 'checksum',
      header: 'Código de Control',
      render: (file) => (
        <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">
          {file.sha256Checksum ? `${file.sha256Checksum.substring(0, 20)}...` : 'N/A'}
        </span>
      ),
    },
    {
      key: 'createdAt',
      header: 'Fecha Carga',
      render: (file) => (
        <span className="text-xs text-[var(--vtx-textSecondary)]">
          {new Date(file.createdAtUtc).toLocaleDateString('es-MX')}
        </span>
      ),
    },
  ], []);
}
