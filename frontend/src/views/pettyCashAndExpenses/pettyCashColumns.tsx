import { useMemo } from 'react';
import { Calendar, Truck, MapPin, CheckCircle, XCircle } from 'lucide-react';
import { VortexStatusBadge, VortexButton, VortexDataTableColumn } from '../../components/vortex';
import { PettyCashMovementDto, ExtraordinaryTripExpenseDto } from './types';

export function usePettyCashColumns(
  openAuthModal: (id: number, type: 'MOVEMENT' | 'EXTRAORDINARY_EXPENSE', description: string, defaultApproved?: boolean) => void
) {
  const movementColumns = useMemo<VortexDataTableColumn<PettyCashMovementDto>[]>(() => [
    {
      header: 'Folio / Fecha',
      accessor: (m) => (
        <div>
          <span className="font-mono font-bold text-[var(--vtx-accentPrimary)] block">
            {m.movementFolio}
          </span>
          <span className="text-xs text-[var(--vtx-textMuted)] flex items-center gap-1 mt-0.5">
            <Calendar className="w-3 h-3" />
            {new Date(m.movementDate).toLocaleDateString('es-MX')}
          </span>
        </div>
      ),
    },
    {
      header: 'Tipo y Fondo',
      accessor: (m) => (
        <div>
          <span className="text-xs font-semibold px-2 py-0.5 rounded bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textPrimary)] block w-fit mb-0.5">
            {m.movementType}
          </span>
          <span className="text-xs text-[var(--vtx-textSecondary)]">{m.fundName}</span>
        </div>
      ),
    },
    {
      header: 'Concepto / Beneficiario',
      accessor: (m) => (
        <div>
          <span className="text-[var(--vtx-textPrimary)] font-medium block truncate max-w-xs" title={m.conceptReason}>
            {m.conceptReason}
          </span>
          <span className="text-xs text-[var(--vtx-textMuted)] block truncate max-w-xs">
            {m.beneficiaryOrPayee || 'Sin beneficiario asignado'}
          </span>
        </div>
      ),
    },
    {
      header: 'Importe',
      align: 'right',
      accessor: (m) => {
        const isIngreso = m.movementType.includes('INGRESO') || m.movementType.includes('REPOSICION');
        return (
          <div>
            <span className={`font-mono font-bold ${isIngreso ? 'text-[var(--vtx-semanticOkText)]' : 'text-[var(--vtx-textPrimary)]'}`}>
              {isIngreso ? '+' : '-'}${m.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
            </span>
            <span className="text-xs text-[var(--vtx-textMuted)] block">
              {m.voucherCount} comprobantes
            </span>
          </div>
        );
      },
    },
    {
      header: 'Estatus',
      align: 'center',
      accessor: (m) => (
        <VortexStatusBadge
          status={
            m.approvalStatus === 'APROBADO' ? 'APROBADA' :
            m.approvalStatus === 'RECHAZADO' ? 'RECHAZADA' : 'PENDIENTE'
          }
        />
      ),
    },
    {
      header: 'Acciones',
      align: 'center',
      accessor: (m) => (
        <div onClick={e => e?.stopPropagation()} className="flex items-center justify-center gap-1">
          {m.approvalStatus === 'PENDIENTE' ? (
            <>
              <VortexButton
                variant="ghost"
                size="xs"
                onClick={() => openAuthModal(m.id, 'MOVEMENT', `Movimiento ${m.movementFolio} - $${m.totalAmount}`, true)}
                title="Autorizar"
                icon={CheckCircle}
              />
              <VortexButton
                variant="ghost"
                size="xs"
                onClick={() => openAuthModal(m.id, 'MOVEMENT', `Movimiento ${m.movementFolio} - $${m.totalAmount}`, false)}
                title="Rechazar"
                icon={XCircle}
              />
            </>
          ) : (
            <span className="text-xs text-[var(--vtx-textMuted)]">Auditado</span>
          )}
        </div>
      ),
    },
  ], [openAuthModal]);

  const extraordinaryExpenseColumns = useMemo<VortexDataTableColumn<ExtraordinaryTripExpenseDto>[]>(() => [
    {
      header: 'Viaje / Unidad',
      accessor: (e) => (
        <div>
          <span className="font-mono font-bold text-[var(--vtx-accentPrimary)] block">
            {e.tripFolio || 'Sin viaje asignado'}
          </span>
          <span className="text-xs text-[var(--vtx-textMuted)] flex items-center gap-1 mt-0.5">
            <Truck className="w-3 h-3" />
            Unidad: {e.vehicleEconomicNumber}
          </span>
        </div>
      ),
    },
    {
      header: 'Operador y Fecha',
      accessor: (e) => (
        <div>
          <span className="text-[var(--vtx-textPrimary)] font-medium block">{e.driverName}</span>
          <span className="text-xs text-[var(--vtx-textMuted)]">
            {new Date(e.expenseDate).toLocaleDateString('es-MX')}
          </span>
        </div>
      ),
    },
    {
      header: 'Categoría y Ubicación',
      accessor: (e) => (
        <div>
          <span className="text-xs font-semibold px-2 py-0.5 rounded bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textPrimary)] block w-fit mb-0.5">
            {e.expenseCategory}
          </span>
          <span className="text-xs text-[var(--vtx-textMuted)] flex items-center gap-1">
            <MapPin className="w-3 h-3" />
            {e.highwayLocationOrZone || 'Carretera Federal'}
          </span>
        </div>
      ),
    },
    {
      header: 'Justificación Operativa',
      accessor: (e) => (
        <p className="text-xs text-[var(--vtx-textPrimary)] line-clamp-2 max-w-sm" title={e.justification}>
          {e.justification}
        </p>
      ),
    },
    {
      header: 'Importe',
      align: 'right',
      accessor: (e) => (
        <div>
          <span className="font-mono font-bold text-base text-[var(--vtx-textPrimary)]">
            ${e.amount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </span>
          <span className="text-xs text-[var(--vtx-textMuted)] block">{e.currency}</span>
        </div>
      ),
    },
    {
      header: 'Estatus',
      align: 'center',
      accessor: (e) => (
        <VortexStatusBadge
          status={
            e.status === 'APROBADO' ? 'APROBADA' :
            e.status === 'RECHAZADO' ? 'RECHAZADA' : 'PENDIENTE'
          }
        />
      ),
    },
    {
      header: 'Acciones',
      align: 'center',
      accessor: (e) => (
        e.status === 'REGISTRADO' ? (
          <div className="flex items-center justify-center gap-1">
            <VortexButton
              variant="secondary"
              size="xs"
              onClick={() => openAuthModal(e.id, 'EXTRAORDINARY_EXPENSE', `Gasto de ruta ${e.tripFolio} - $${e.amount}`, true)}
            >
              Autorizar
            </VortexButton>
            <VortexButton
              variant="danger"
              size="xs"
              onClick={() => openAuthModal(e.id, 'EXTRAORDINARY_EXPENSE', `Gasto de ruta ${e.tripFolio} - $${e.amount}`, false)}
            >
              Rechazar
            </VortexButton>
          </div>
        ) : (
          <span className="text-xs text-[var(--vtx-textMuted)]">
            {e.approvedBy || 'Revisado'}
          </span>
        )
      ),
    },
  ], [openAuthModal]);

  return { movementColumns, extraordinaryExpenseColumns };
}
