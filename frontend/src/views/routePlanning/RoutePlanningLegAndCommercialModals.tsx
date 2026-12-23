import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import {
  RouteLegDto,
  CreateRouteLegCommand,
  ClientCommercialRouteDto,
  CreateClientCommercialRouteCommand,
  MasterRouteDto,
  RouteBillingType,
} from '../../types/modular-engine';
import { roadTypeOptions, billingTypeOptions } from './routePlanningColumns';

interface RoutePlanningLegAndCommercialModalsProps {
  showLegModal: boolean;
  editingLeg: RouteLegDto | null;
  legForm: CreateRouteLegCommand;
  loading: boolean;
  onCloseLegModal: () => void;
  onChangeLegForm: (form: CreateRouteLegCommand) => void;
  onSubmitLeg: (e: React.FormEvent) => void;

  showCommercialModal: boolean;
  editingCommercial: ClientCommercialRouteDto | null;
  commercialForm: CreateClientCommercialRouteCommand;
  routes: MasterRouteDto[];
  onCloseCommercialModal: () => void;
  onChangeCommercialForm: (form: CreateClientCommercialRouteCommand) => void;
  onSubmitCommercial: (e: React.FormEvent) => void;
}

export const RoutePlanningLegAndCommercialModals: React.FC<RoutePlanningLegAndCommercialModalsProps> = ({
  showLegModal,
  editingLeg,
  legForm,
  loading,
  onCloseLegModal,
  onChangeLegForm,
  onSubmitLeg,
  showCommercialModal,
  editingCommercial,
  commercialForm,
  routes,
  onCloseCommercialModal,
  onChangeCommercialForm,
  onSubmitCommercial,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showLegModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseLegModal}
          title={<>{editingLeg ? 'Editar Tramo Carretero' : 'Nuevo Tramo Carretero'}</>}
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={onSubmitLeg} className="mt-4 space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Código de Tramo</label>
                <VortexInput
                  value={legForm.legCode}
                  onChange={(val) => onChangeLegForm({ ...legForm, legCode: String(val) })}
                  disabled={!!editingLeg}
                  placeholder="Ej. TRAMO-SLW-APO"
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Nombre del Tramo</label>
                <VortexInput
                  value={legForm.legName}
                  onChange={(val) => onChangeLegForm({ ...legForm, legName: String(val) })}
                  placeholder={t('Ej. Saltillo a Apodaca Industrial')}
                  required
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Nodo Origen</label>
                <VortexInput
                  value={legForm.originLocationName}
                  onChange={(val) => onChangeLegForm({ ...legForm, originLocationName: String(val) })}
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Nodo Destino</label>
                <VortexInput
                  value={legForm.destinationLocationName}
                  onChange={(val) => onChangeLegForm({ ...legForm, destinationLocationName: String(val) })}
                  required
                />
              </div>
            </div>

            <div className="grid grid-cols-3 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">{t('Distancia (km)')}</label>
                <VortexInput
                  type="number"
                  value={legForm.distanceKm}
                  onChange={(val) => onChangeLegForm({ ...legForm, distanceKm: Number(val) })}
                  min={1}
                  step={0.1}
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Tiempo Sencillo (min)</label>
                <VortexInput
                  type="number"
                  value={legForm.standardTimeMinutes}
                  onChange={(val) => onChangeLegForm({ ...legForm, standardTimeMinutes: Number(val) })}
                  min={1}
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Tiempo Full (min)</label>
                <VortexInput
                  type="number"
                  value={legForm.fullTimeMinutes}
                  onChange={(val) => onChangeLegForm({ ...legForm, fullTimeMinutes: Number(val) })}
                  min={1}
                  required
                />
              </div>
            </div>

            <div className="grid grid-cols-3 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Tipo de Camino</label>
                <VortexSelect
                  value={legForm.roadType}
                  options={roadTypeOptions}
                  onChange={(val) => onChangeLegForm({ ...legForm, roadType: String(val) })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Rendimiento Sencillo (km/l)</label>
                <VortexInput
                  type="number"
                  value={legForm.singleFuelEfficiencyKmpl}
                  onChange={(val) => onChangeLegForm({ ...legForm, singleFuelEfficiencyKmpl: Number(val) })}
                  min={0.5}
                  step={0.05}
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Velocidad Máx (km/h)</label>
                <VortexInput
                  type="number"
                  value={legForm.maxSpeedLimitKmH}
                  onChange={(val) => onChangeLegForm({ ...legForm, maxSpeedLimitKmH: Number(val) })}
                  min={30}
                  max={110}
                  required
                />
              </div>
            </div>

            <div className="pt-4 border-t border-[var(--vtx-borderDefault)] flex justify-end gap-3">
              <VortexButton
                variant="secondary"
                onClick={onCloseLegModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={loading} disabled={loading}
              >
                Guardar Tramo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCommercialModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseCommercialModal}
          title={<>{editingCommercial ? 'Editar Convenio Comercial' : 'Nuevo Convenio Comercial Cliente / Maquila'}</>}
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={onSubmitCommercial} className="mt-4 space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Folio del Convenio</label>
                <VortexInput
                  value={commercialForm.agreementFolio}
                  onChange={(val) => onChangeCommercialForm({ ...commercialForm, agreementFolio: String(val) })}
                  disabled={!!editingCommercial}
                  placeholder={t('Ej. CONV-KIA-2026-R4')}
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">{t('ID Cliente')}</label>
                <VortexInput
                  type="number"
                  min={1}
                  value={commercialForm.customerId ? String(commercialForm.customerId) : ''}
                  onChange={(val) => onChangeCommercialForm({ ...commercialForm, customerId: Number(val) || 0 })}
                  disabled={!!editingCommercial}
                  required
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Nombre del Cliente / Planta</label>
              <VortexInput
                value={commercialForm.customerName}
                onChange={(val) => onChangeCommercialForm({ ...commercialForm, customerName: String(val) })}
                disabled={!!editingCommercial}
                placeholder={t('Ej. Planta Automotriz Especializada')}
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Ruta Maestra Vinculada</label>
                <VortexSelect
                  value={String(commercialForm.masterRouteId)}
                  options={routes.map((r) => ({ value: String(r.id), label: `${r.routeCode} - ${r.routeName}` }))}
                  onChange={(val) => onChangeCommercialForm({ ...commercialForm, masterRouteId: Number(val) })}
                  disabled={!!editingCommercial}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Esquema de Cobro / Facturación</label>
                <VortexSelect
                  value={String(commercialForm.billingType)}
                  options={billingTypeOptions}
                  onChange={(val) => onChangeCommercialForm({ ...commercialForm, billingType: Number(val) as RouteBillingType })}
                />
              </div>
            </div>

            <div className="grid grid-cols-3 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Tarifa por Km ($)</label>
                <VortexInput
                  type="number"
                  value={commercialForm.ratePerKm}
                  onChange={(val) => onChangeCommercialForm({ ...commercialForm, ratePerKm: Number(val) })}
                  min={0}
                  step={0.01}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Tarifa por Viaje ($)</label>
                <VortexInput
                  type="number"
                  value={commercialForm.ratePerTrip}
                  onChange={(val) => onChangeCommercialForm({ ...commercialForm, ratePerTrip: Number(val) })}
                  min={0}
                  step={0.01}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Tarifa por Pasajero ($)</label>
                <VortexInput
                  type="number"
                  value={commercialForm.ratePerPassenger}
                  onChange={(val) => onChangeCommercialForm({ ...commercialForm, ratePerPassenger: Number(val) })}
                  min={0}
                  step={0.01}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Fecha Inicio Vigencia</label>
                <VortexInput
                  type="date"
                  value={commercialForm.effectiveStartDateUtc}
                  onChange={(val) => onChangeCommercialForm({ ...commercialForm, effectiveStartDateUtc: String(val) })}
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Fecha Fin Vigencia</label>
                <VortexInput
                  type="date"
                  value={commercialForm.effectiveEndDateUtc}
                  onChange={(val) => onChangeCommercialForm({ ...commercialForm, effectiveEndDateUtc: String(val) })}
                  required
                />
              </div>
            </div>

            <div className="pt-4 border-t border-[var(--vtx-borderDefault)] flex justify-end gap-3">
              <VortexButton
                variant="secondary"
                onClick={onCloseCommercialModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={loading} disabled={loading}
              >
                
                {t('Guardar Convenio')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
