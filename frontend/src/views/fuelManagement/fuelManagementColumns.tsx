import {
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';
import {
  YardTankRefillDto,
  FuelDispenserTransactionDto,
  RouteFuelVoucherDto,
} from '../../types/modular-engine';

export function getRefillColumns(): VortexDataTableColumn<YardTankRefillDto>[] {
  return [
    {
      key: 'folio',
      header: 'Folio / Fecha',
      render: (r: YardTankRefillDto) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{r.refillFolio}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{new Date(r.createdAtUtc).toLocaleDateString()}</div>
        </div>
      ),
    },
    {
      key: 'tank',
      header: 'Tanque',
      render: (r: YardTankRefillDto) => (
        <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{r.tankCode}</span>
      ),
    },
    {
      key: 'vendor',
      header: 'Proveedor',
      render: (r: YardTankRefillDto) => (
        <div>
          <div className="text-[var(--vtx-textPrimary)] font-medium">{r.vendorName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">Factura: {r.invoiceFolio}</div>
        </div>
      ),
    },
    {
      key: 'plate',
      header: 'Placas Pipa',
      align: 'center',
      render: (r: YardTankRefillDto) => (
        <span className="font-mono">{r.deliveryPipaPlate}</span>
      ),
    },
    {
      key: 'invoiced',
      header: 'Litros Factura',
      align: 'right',
      render: (r: YardTankRefillDto) => (
        <span className="font-medium">{r.litersInvoiced.toLocaleString()} L</span>
      ),
    },
    {
      key: 'physical',
      header: 'Litros Físicos',
      align: 'right',
      render: (r: YardTankRefillDto) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">{r.litersReceivedPhysical.toLocaleString()} L</span>
      ),
    },
    {
      key: 'discrepancy',
      header: 'Diferencia',
      align: 'center',
      render: (r: YardTankRefillDto) => {
        const isOk = r.discrepancyPercentage >= -0.5 && r.discrepancyPercentage <= 0.5;
        return (
          <VortexStatusBadge
            status={isOk ? 'ok' : 'crit'}
            labelOverride={`${r.discrepancyPercentage.toFixed(2)}%`}
          />
        );
      },
    },
    {
      key: 'total',
      header: 'Total ($)',
      align: 'right',
      render: (r: YardTankRefillDto) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">${r.totalAmount.toLocaleString()}</span>
      ),
    },
    {
      key: 'status',
      header: 'Dictamen',
      align: 'center',
      render: (r: YardTankRefillDto) => (
        <VortexStatusBadge
          status={r.status === 'CONFIRMADO_INVENTARIO' ? 'ok' : 'warn'}
          labelOverride={r.status}
        />
      ),
    },
  ];
}

export function getDispenserColumns(): VortexDataTableColumn<FuelDispenserTransactionDto>[] {
  return [
    {
      key: 'folio',
      header: 'Folio / Fecha',
      render: (t: FuelDispenserTransactionDto) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{t.transactionFolio}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{new Date(t.transactionDateUtc).toLocaleDateString()}</div>
        </div>
      ),
    },
    {
      key: 'unit',
      header: 'Unidad / Operador',
      render: (t: FuelDispenserTransactionDto) => (
        <div>
          <div className="font-bold text-[var(--vtx-textPrimary)]">{t.economicNumber}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{t.operatorName}</div>
        </div>
      ),
    },
    {
      key: 'hose',
      header: 'Bomba / Manguera',
      align: 'center',
      render: (t: FuelDispenserTransactionDto) => (
        <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{t.dispenserHoseCode}</span>
      ),
    },
    {
      key: 'odometer',
      header: 'Odómetro Tablero',
      align: 'right',
      render: (t: FuelDispenserTransactionDto) => (
        <span className="font-medium">{t.odometerKm.toLocaleString()} km</span>
      ),
    },
    {
      key: 'ecmOdometer',
      header: 'Odómetro ECM',
      align: 'right',
      render: (t: FuelDispenserTransactionDto) => (
        <span className="font-medium text-[var(--vtx-textSecondary)]">{t.ecmOdometerKm.toLocaleString()} km</span>
      ),
    },
    {
      key: 'liters',
      header: 'Litros',
      align: 'right',
      render: (t: FuelDispenserTransactionDto) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">{t.litersDispensed.toLocaleString()} L</span>
      ),
    },
    {
      key: 'efficiency',
      header: 'Rendimiento',
      align: 'center',
      render: (t: FuelDispenserTransactionDto) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">
          {t.calculatedEfficiencyKmpl > 0 ? `${t.calculatedEfficiencyKmpl.toFixed(2)} km/l` : 'N/D'}
        </span>
      ),
    },
    {
      key: 'status',
      header: 'Diagnóstico',
      align: 'center',
      render: (t: FuelDispenserTransactionDto) => (
        <VortexStatusBadge
          status={t.efficiencyStatus === 'NORMAL' ? 'ok' : 'crit'}
          labelOverride={t.efficiencyStatus}
        />
      ),
    },
  ];
}

export function getVoucherColumns(
  onConfirmVoucher: (v: RouteFuelVoucherDto) => void
): VortexDataTableColumn<RouteFuelVoucherDto>[] {
  return [
    {
      key: 'folio',
      header: 'Folio Vale',
      render: (v: RouteFuelVoucherDto) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">{v.voucherFolio}</span>
      ),
    },
    {
      key: 'unit',
      header: 'Unidad / Chofer',
      render: (v: RouteFuelVoucherDto) => (
        <div>
          <div className="font-bold text-[var(--vtx-textPrimary)]">{v.economicNumber}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{v.operatorName}</div>
        </div>
      ),
    },
    {
      key: 'station',
      header: 'Estación Servicio',
      render: (v: RouteFuelVoucherDto) => (
        <div>
          <div className="text-[var(--vtx-textPrimary)] font-medium">{v.stationName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{v.stationBrandCode}</div>
        </div>
      ),
    },
    {
      key: 'authCode',
      header: 'NIP / Auth',
      align: 'center',
      render: (v: RouteFuelVoucherDto) => (
        <span className="font-mono font-bold text-[var(--vtx-semanticWarnText)]">{v.voucherAuthCode}</span>
      ),
    },
    {
      key: 'authLiters',
      header: 'Litros Aut.',
      align: 'right',
      render: (v: RouteFuelVoucherDto) => (
        <span className="font-medium">{v.authorizedLiters.toLocaleString()} L</span>
      ),
    },
    {
      key: 'dispensedLiters',
      header: 'Litros Despachados',
      align: 'right',
      render: (v: RouteFuelVoucherDto) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">
          {v.confirmedLiters > 0 ? `${v.confirmedLiters.toLocaleString()} L` : 'Pendiente'}
        </span>
      ),
    },
    {
      key: 'amount',
      header: 'Importe ($)',
      align: 'right',
      render: (v: RouteFuelVoucherDto) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">
          {v.confirmedTotalAmount > 0 ? `$${v.confirmedTotalAmount.toLocaleString()}` : `$${v.maxAuthorizedAmount.toLocaleString()} max`}
        </span>
      ),
    },
    {
      key: 'status',
      header: 'Estatus',
      align: 'center',
      render: (v: RouteFuelVoucherDto) => {
        let statusType: 'ok' | 'warn' | 'cryo' = 'warn';
        if (v.status === 'CONCILIADO_CXP') statusType = 'cryo';
        else if (v.status === 'DESPACHADO_CONFIRMADO') statusType = 'ok';
        return <VortexStatusBadge status={statusType} labelOverride={v.status} />;
      },
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (v: RouteFuelVoucherDto) => (
        v.status === 'EMITIDO' ? (
          <VortexButton
            variant="ghost"
            size="sm"
            onClick={() => onConfirmVoucher(v)}
          >
            Confirmar
          </VortexButton>
        ) : null
      ),
    },
  ];
}
