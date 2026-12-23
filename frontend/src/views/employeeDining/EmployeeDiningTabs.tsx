import React from 'react';
import {
  QrCode,
  Clock,
  ShieldAlert,
  Check
} from 'lucide-react';
import {
  VortexDataTable,
  VortexButton
} from '../../components/vortex';
import {
  DiningTabType,
  IndustrialDiningFacilityResponseDto,
  EmployeeMealVoucherResponseDto,
  MealConsumptionRecordResponseDto,
  CateringVendorSettlementResponseDto,
  RedeemMealVoucherDto
} from './employeeDiningTypes';
import {
  formatCurrency,
  formatDate,
  getConsumptionColumns,
  getSettlementColumns,
  fraudColumns
} from './employeeDiningColumns';

interface EmployeeDiningTabsProps {
  activeTab: DiningTabType;
  filteredConsumptions: MealConsumptionRecordResponseDto[];
  vouchers: EmployeeMealVoucherResponseDto[];
  facilities: IndustrialDiningFacilityResponseDto[];
  settlements: CateringVendorSettlementResponseDto[];
  fraudAlerts: MealConsumptionRecordResponseDto[];
  onOpenApproveModal: (s: CateringVendorSettlementResponseDto) => void;
  setRedeemForm: React.Dispatch<React.SetStateAction<RedeemMealVoucherDto>>;
  setShowRedeemModal: (show: boolean) => void;
}

export const EmployeeDiningTabs: React.FC<EmployeeDiningTabsProps> = ({
  activeTab,
  filteredConsumptions,
  vouchers,
  facilities,
  settlements,
  fraudAlerts,
  onOpenApproveModal,
  setRedeemForm,
  setShowRedeemModal
}) => {
  const consumptionColumns = getConsumptionColumns();
  const settlementColumns = getSettlementColumns(onOpenApproveModal);

  return (
    <>
      {activeTab === 'consumptions' && (
        <VortexDataTable
          data={filteredConsumptions}
          columns={consumptionColumns}
          emptyMessage="No se encontraron registros de consumos de comedor para los filtros aplicados."
        />
      )}

      {activeTab === 'vouchers' && (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
          {vouchers.map((v) => (
            <div
              key={v.id}
              className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl p-4 flex flex-col justify-between hover:border-[var(--vtx-semanticWarnBorder)] transition"
            >
              <div>
                <div className="flex items-center justify-between mb-3">
                  <span className="font-mono text-xs font-bold text-[var(--vtx-semanticWarnText)]">{v.voucherFolio}</span>
                  <span
                    className={`px-2 py-0.5 rounded text-[10px] font-semibold uppercase ${
                      v.status === 'Emitido'
                        ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
                        : 'bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)]'
                    }`}
                  >
                    {v.status}
                  </span>
                </div>

                <h3 className="font-bold text-[var(--vtx-textPrimary)] text-sm mb-1">{v.employeeFullName}</h3>
                <div className="text-xs text-[var(--vtx-textMuted)] mb-3">{v.employeeNumber} • {v.jobPosition}</div>

                <div className="bg-[var(--vtx-bgSurface)] rounded-lg p-2.5 space-y-1.5 text-xs mb-3 border border-[var(--vtx-borderDefault)]">
                  <div className="flex justify-between">
                    <span className="text-[var(--vtx-textMuted)]">Servicio / Turno:</span>
                    <span className="text-[var(--vtx-semanticWarnText)] font-semibold">{v.serviceType}</span>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-[var(--vtx-textMuted)]">Costo Platillo:</span>
                    <span className="text-[var(--vtx-textPrimary)] font-medium">{formatCurrency(v.agreedMealPrice)}</span>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-[var(--vtx-textMuted)]">Subsidio Patrón:</span>
                    <span className="text-[var(--vtx-semanticCryoText)] font-semibold">{formatCurrency(v.companySubsidyAmount)}</span>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-[var(--vtx-textMuted)]">Descuento Nómina:</span>
                    <span className="text-[var(--vtx-semanticCritText)] font-semibold">{formatCurrency(v.employeePayrollDeductionAmount)}</span>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-[var(--vtx-textMuted)]">Validez Hasta:</span>
                    <span className="text-[var(--vtx-textPrimary)]">{formatDate(v.validDateUtc)}</span>
                  </div>
                </div>

                <div className="p-2 bg-[var(--vtx-bgCanvas)] rounded border border-[var(--vtx-borderDefault)] flex items-center gap-2">
                  <QrCode className="w-5 h-5 text-[var(--vtx-semanticWarnText)] shrink-0" />
                  <span className="font-mono text-[11px] text-[var(--vtx-textSecondary)] truncate" title={v.qrSecurityToken}>
                    {v.qrSecurityToken}
                  </span>
                </div>
              </div>

              {v.status === 'Emitido' && (
                <div className="mt-4">
                  <VortexButton
                    variant="cryo"
                    size="sm"
                    icon={Check}
                    className="w-full"
                    onClick={() => {
                      setRedeemForm({
                        qrSecurityToken: v.qrSecurityToken,
                        diningFacilityId: v.diningFacilityId,
                        redeemedFacilityName: '',
                        notes: 'Canje desde tarjeta'
                      });
                      setShowRedeemModal(true);
                    }}
                  >
                    Canjear en Torniquete / Caja
                  </VortexButton>
                </div>
              )}
            </div>
          ))}
        </div>
      )}

      {activeTab === 'facilities' && (
        <div className="space-y-6">
          {facilities.map((f) => (
            <div key={f.id} className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl p-5">
              <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-3 mb-4 pb-3 border-b border-[var(--vtx-borderStrong)]">
                <div>
                  <div className="flex items-center gap-2">
                    <span className="px-2.5 py-0.5 rounded bg-[var(--vtx-bgSubtle)] text-[var(--vtx-semanticWarnText)] font-mono text-xs font-bold">
                      {f.facilityCode}
                    </span>
                    <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">{f.facilityName}</h2>
                  </div>
                  <div className="text-xs text-[var(--vtx-textMuted)] mt-1">
                    📍 {f.operatingYardLocation} • Capacidad: <strong>{f.seatingCapacity} comensales</strong>
                  </div>
                </div>

                <div className="text-right text-xs">
                  <div className="text-[var(--vtx-textMuted)]">Concesionario de Catering:</div>
                  <div className="font-bold text-[var(--vtx-semanticWarnText)]">{f.cateringVendorName}</div>
                  <div className="text-[var(--vtx-textMuted)] font-mono">
                    {f.cateringVendorRfc} • Tel: {f.contactPhone || 'N/D'}
                  </div>
                </div>
              </div>

              <div>
                <h4 className="text-xs font-semibold uppercase tracking-wider text-[var(--vtx-textMuted)] mb-3 flex items-center gap-1.5">
                  <Clock className="w-3.5 h-3.5 text-[var(--vtx-semanticWarnText)]" />
                  Turnos de Alimentos & Precios Convenidos
                </h4>
                <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
                  {f.shifts.map((s) => (
                    <div key={s.id} className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] p-3 rounded-lg text-xs">
                      <div className="flex justify-between items-center mb-1.5">
                        <span className="font-bold text-[var(--vtx-textPrimary)]">{s.shiftName}</span>
                        <span className="px-2 py-0.5 rounded text-[10px] bg-[var(--vtx-bgElevated)] text-[var(--vtx-semanticWarnText)] font-medium">
                          {s.serviceType}
                        </span>
                      </div>
                      <div className="text-[var(--vtx-textMuted)] mb-2">Horario: {s.startTime} - {s.endTime}</div>
                      <div className="space-y-1 pt-2 border-t border-[var(--vtx-borderDefault)]">
                        <div className="flex justify-between">
                          <span className="text-[var(--vtx-textMuted)]">Costo Concedido:</span>
                          <span className="font-medium text-[var(--vtx-textPrimary)]">{formatCurrency(s.fullMealPriceToCompany)}</span>
                        </div>
                        <div className="flex justify-between">
                          <span className="text-[var(--vtx-textMuted)]">Subsidio Patronal:</span>
                          <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{formatCurrency(s.standardCompanySubsidyAmount)}</span>
                        </div>
                        <div className="flex justify-between">
                          <span className="text-[var(--vtx-textMuted)]">Cuota Nómina:</span>
                          <span className="font-semibold text-[var(--vtx-semanticCritText)]">{formatCurrency(s.standardEmployeeCostShare)}</span>
                        </div>
                      </div>
                    </div>
                  ))}
                </div>
              </div>
            </div>
          ))}
        </div>
      )}

      {activeTab === 'settlements' && (
        <VortexDataTable
          data={settlements}
          columns={settlementColumns}
          emptyMessage="No hay conciliaciones de catering registradas."
        />
      )}

      {activeTab === 'fraud' && (
        <div className="space-y-4">
          <div className="p-4 bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] rounded-xl text-xs text-[var(--vtx-semanticCritText)] flex items-center gap-3">
            <ShieldAlert className="w-6 h-6 text-[var(--vtx-semanticCritText)] shrink-0" />
            <div>
              <strong>Motor de Detección de Fraude en Comedor:</strong> Registros con reingreso al comedor en menos de 4 horas en el mismo turno de servicio. Infracción tipificada para deducción integral de alimentos o sanción administrativa.
            </div>
          </div>

          <VortexDataTable
            data={fraudAlerts}
            columns={fraudColumns}
            emptyMessage="✓ Cero eventos de fraude detectados en el periodo. Operación 100% limpia."
          />
        </div>
      )}
    </>
  );
};
