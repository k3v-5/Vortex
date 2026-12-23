import { Truck, ArrowRightLeft } from 'lucide-react';
import {
  VortexInput,
  VortexSelect,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import { TireManagementState } from './useTireManagementState';
import { useTireManagementOperations } from './useTireManagementOperations';

export interface TireManagementMountingTabProps {
  state: TireManagementState;
  operations: ReturnType<typeof useTireManagementOperations>;
}

export const TireManagementMountingTab = ({
  state,
  operations,
}: TireManagementMountingTabProps) => {
  const { t: vt } = useVortexI18n();
  const { tires, mountForm, setMountForm } = state;

  return (
    <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
      <div className="lg:col-span-2 space-y-4">
        <div className="bg-[var(--vtx-bgSurface)] bg-[var(--vtx-bgElevated)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] shadow-sm">
          <h3 className="text-base font-bold text-[var(--vtx-textPrimary)] mb-2 flex items-center gap-2">
            <Truck className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
            Diagrama Esquemático de Posición en Ejes (Tractocamión T3)
          </h3>
          <p className="text-xs text-[var(--vtx-textMuted)] mb-6">
            Configuración canónica de montaje por eje según política operativa. Eje 1 (Direccional) requiere neumáticos nuevos; ejes 2 y 3 admiten rodado doble.
          </p>

          <div className="bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] p-6 rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] space-y-6">
            <div>
              <div className="text-xs font-bold text-[var(--vtx-textMuted)] uppercase tracking-wider mb-2 flex items-center justify-between">
                <span>Eje 1: Direccional (Solo Neumáticos Originales)</span>
                <span className="text-[11px] text-[var(--vtx-semanticCryoText)] font-semibold">Máx 0 Renovados</span>
              </div>
              <div className="flex justify-between items-center max-w-sm mx-auto">
                <div className="w-24 h-14 bg-[var(--vtx-semanticCryoBg)] border-2 border-[var(--vtx-semanticCryoBorder)] rounded-lg flex flex-col items-center justify-center p-1 text-center shadow-sm">
                  <span className="text-[10px] font-bold text-[var(--vtx-semanticCryoText)]">E1-DI</span>
                  <span className="text-[9px] text-[var(--vtx-textMuted)]">Direccional Izq</span>
                </div>
                <div className="h-1 flex-1 bg-[var(--vtx-bgSubtle)] mx-2"></div>
                <div className="w-24 h-14 bg-[var(--vtx-semanticCryoBg)] border-2 border-[var(--vtx-semanticCryoBorder)] rounded-lg flex flex-col items-center justify-center p-1 text-center shadow-sm">
                  <span className="text-[10px] font-bold text-[var(--vtx-semanticCryoText)]">E1-DD</span>
                  <span className="text-[9px] text-[var(--vtx-textMuted)]">Direccional Der</span>
                </div>
              </div>
            </div>

            <div>
              <div className="text-xs font-bold text-[var(--vtx-textMuted)] uppercase tracking-wider mb-2 flex items-center justify-between">
                <span>Eje 2: Tracción Motriz Delantera (Doble Rodado)</span>
                <span className="text-[11px] text-[var(--vtx-semanticWarnText)] font-semibold">T3-S2-R4</span>
              </div>
              <div className="flex justify-between items-center max-w-md mx-auto gap-2">
                <div className="flex gap-1">
                  <div className="w-16 h-14 bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)] rounded flex flex-col items-center justify-center text-center">
                    <span className="text-[10px] font-bold text-[var(--vtx-semanticWarnText)]">E2-TIE</span>
                    <span className="text-[8px] text-[var(--vtx-textMuted)]">Ext Izq</span>
                  </div>
                  <div className="w-16 h-14 bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)] rounded flex flex-col items-center justify-center text-center">
                    <span className="text-[10px] font-bold text-[var(--vtx-semanticWarnText)]">E2-TII</span>
                    <span className="text-[8px] text-[var(--vtx-textMuted)]">Int Izq</span>
                  </div>
                </div>
                <div className="h-1 flex-1 bg-[var(--vtx-bgSubtle)]"></div>
                <div className="flex gap-1">
                  <div className="w-16 h-14 bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)] rounded flex flex-col items-center justify-center text-center">
                    <span className="text-[10px] font-bold text-[var(--vtx-semanticWarnText)]">E2-TDI</span>
                    <span className="text-[8px] text-[var(--vtx-textMuted)]">Int Der</span>
                  </div>
                  <div className="w-16 h-14 bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)] rounded flex flex-col items-center justify-center text-center">
                    <span className="text-[10px] font-bold text-[var(--vtx-semanticWarnText)]">E2-TDE</span>
                    <span className="text-[8px] text-[var(--vtx-textMuted)]">Ext Der</span>
                  </div>
                </div>
              </div>
            </div>

            <div>
              <div className="text-xs font-bold text-[var(--vtx-textMuted)] uppercase tracking-wider mb-2">
                Eje 3: Tracción Motriz Trasera (Doble Rodado)
              </div>
              <div className="flex justify-between items-center max-w-md mx-auto gap-2">
                <div className="flex gap-1">
                  <div className="w-16 h-14 bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)] rounded flex flex-col items-center justify-center text-center">
                    <span className="text-[10px] font-bold text-[var(--vtx-semanticWarnText)]">E3-TIE</span>
                    <span className="text-[8px] text-[var(--vtx-textMuted)]">Ext Izq</span>
                  </div>
                  <div className="w-16 h-14 bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)] rounded flex flex-col items-center justify-center text-center">
                    <span className="text-[10px] font-bold text-[var(--vtx-semanticWarnText)]">E3-TII</span>
                    <span className="text-[8px] text-[var(--vtx-textMuted)]">Int Izq</span>
                  </div>
                </div>
                <div className="h-1 flex-1 bg-[var(--vtx-bgSubtle)]"></div>
                <div className="flex gap-1">
                  <div className="w-16 h-14 bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)] rounded flex flex-col items-center justify-center text-center">
                    <span className="text-[10px] font-bold text-[var(--vtx-semanticWarnText)]">E3-TDI</span>
                    <span className="text-[8px] text-[var(--vtx-textMuted)]">Int Der</span>
                  </div>
                  <div className="w-16 h-14 bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)] rounded flex flex-col items-center justify-center text-center">
                    <span className="text-[10px] font-bold text-[var(--vtx-semanticWarnText)]">E3-TDE</span>
                    <span className="text-[8px] text-[var(--vtx-textMuted)]">Ext Der</span>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <div className="space-y-4">
        <div className="bg-[var(--vtx-bgSurface)] bg-[var(--vtx-bgElevated)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] shadow-sm">
          <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)] mb-3 flex items-center gap-2">
            <ArrowRightLeft className="w-4 h-4 text-[var(--vtx-semanticOkText)]" />
            Montaje Rápido en Unidad
          </h3>
          <form onSubmit={operations.handleMountTire} className="space-y-3">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Seleccionar Llanta Disponible</label>
              <VortexSelect
                value={mountForm.tireAssetId}
                onChange={(val) => setMountForm({ ...mountForm, tireAssetId: parseInt(val) })}
                options={[
                  { value: 0, label: '-- Seleccione Neumático --' },
                  ...tires.filter((t) => t.status === 'STOCK_ALMACEN').map((t) => ({
                    value: t.id,
                    label: `${t.tireCode} - ${t.brand} ${t.model} (${t.currentTreadDepthMm}mm, R-${t.retreadCycleCount})`,
                  })),
                ]}
              />
            </div>

            <div className="grid grid-cols-2 gap-2">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{vt('No. Económico')}</label>
                <VortexInput
                  value={mountForm.unitEconomicNumber}
                  onChange={(val) => setMountForm({ ...mountForm, unitEconomicNumber: val })}
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">No. Eje (1-10)</label>
                <VortexInput
                  type="number"
                  value={mountForm.axleNumber}
                  onChange={(val) => setMountForm({ ...mountForm, axleNumber: parseInt(val) })}
                  required
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-2">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Posición Eje</label>
                <VortexSelect
                  value={mountForm.positionCode}
                  onChange={(val) => setMountForm({ ...mountForm, positionCode: val })}
                  options={[
                    { value: 'E1-DI', label: 'E1-DI (Direccional Izq)' },
                    { value: 'E1-DD', label: 'E1-DD (Direccional Der)' },
                    { value: 'E2-TIE', label: 'E2-TIE (Tracción Ext Izq)' },
                    { value: 'E2-TII', label: 'E2-TII (Tracción Int Izq)' },
                    { value: 'E2-TDE', label: 'E2-TDE (Tracción Ext Der)' },
                    { value: 'E2-TDI', label: 'E2-TDI (Tracción Int Der)' },
                    { value: 'E3-TIE', label: 'E3-TIE (Trasera Ext Izq)' },
                    { value: 'E3-TDE', label: 'E3-TDE (Trasera Ext Der)' },
                  ]}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Tipo Eje</label>
                <VortexSelect
                  value={mountForm.axleType}
                  onChange={(val) => setMountForm({ ...mountForm, axleType: val })}
                  options={[
                    { value: 'DIRECCIONAL', label: 'DIRECCIONAL' },
                    { value: 'TRACCION', label: 'TRACCION' },
                    { value: 'REMOLQUE', label: 'REMOLQUE' },
                  ]}
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Odómetro de Montaje (Km)</label>
              <VortexInput
                type="number"
                value={mountForm.mountOdometerKm}
                onChange={(val) => setMountForm({ ...mountForm, mountOdometerKm: parseInt(val) })}
                required
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Técnico Montador</label>
              <VortexInput
                value={mountForm.mountedByTechnician}
                onChange={(val) => setMountForm({ ...mountForm, mountedByTechnician: val })}
                required
              />
            </div>

            <VortexButton
              variant="primary"
              type="submit"
              className="w-full mt-2"
            >
              Confirmar Montaje
            </VortexButton>
          </form>
        </div>
      </div>
    </div>
  );
};
