import { PlusCircle, PhoneCall } from 'lucide-react';
import {
  VortexButton,
  VortexSelect,
  VortexDataTable,
  VortexDataTableColumn, useVortexI18n,
} from '../../components/vortex';
import {
  FixedAssetDto,
  TireAssetDto,
  VehicleInsurancePolicyDto,
} from '../../types/modular-engine';
import { FixedAssetAndTireTab } from './useFixedAssetAndTireState';

export interface FixedAssetAndTireTabsProps {
  activeTab: FixedAssetAndTireTab;
  assets: FixedAssetDto[];
  assetTypeFilter: string;
  setAssetTypeFilter: (val: string) => void;
  onOpenCreateAsset: () => void;
  assetsColumns: VortexDataTableColumn<FixedAssetDto>[];

  tires: TireAssetDto[];
  conditionFilter: string;
  setConditionFilter: (val: string) => void;
  onOpenCreateTire: () => void;
  tiresColumns: VortexDataTableColumn<TireAssetDto>[];

  insurancePolicies: VehicleInsurancePolicyDto[];
  onOpenCreatePolicy: () => void;
}

export function FixedAssetAndTireTabs({
  activeTab,
  assets,
  assetTypeFilter,
  setAssetTypeFilter,
  onOpenCreateAsset,
  assetsColumns,
  tires,
  conditionFilter,
  setConditionFilter,
  onOpenCreateTire,
  tiresColumns,
  insurancePolicies,
  onOpenCreatePolicy,
}: FixedAssetAndTireTabsProps) {
  const { t } = useVortexI18n();
  return (
    <>
      {activeTab === 'assets' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row justify-between items-center gap-3 bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
            <div className="flex items-center gap-2">
              <span className="text-xs font-semibold text-[var(--vtx-textMuted)] uppercase">Filtrar Tipo:</span>
              <VortexSelect
                value={assetTypeFilter}
                onChange={(val) => setAssetTypeFilter(val)}
                options={[
                  { value: 'TODOS', label: 'Todos los tipos' },
                  { value: 'TRACTOCAMION', label: 'Tractocamiones (25%)' },
                  { value: 'REMOLQUE', label: 'Semirremolques (10%)' },
                  { value: 'DOLLY', label: 'Dollies (10%)' },
                  { value: 'VEHICULO_UTILITARIO', label: 'Utilitarios' },
                  { value: 'EQUIPO_COMPUTO', label: 'Equipo de Cómputo (30%)' },
                ]}
              />
            </div>

            <VortexButton
              variant="primary"
              size="sm"
              icon={PlusCircle}
              onClick={onOpenCreateAsset}
            >
              Nuevo Activo Fijo
            </VortexButton>
          </div>

          <VortexDataTable
            columns={assetsColumns}
            data={assets}
            emptyMessage="No hay activos fijos registrados con el filtro seleccionado."
          />
        </div>
      )}

      {activeTab === 'tires' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row justify-between items-center gap-3 bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
            <div className="flex items-center gap-2">
              <span className="text-xs font-semibold text-[var(--vtx-textMuted)] uppercase">Filtrar Semáforo:</span>
              <VortexSelect
                value={conditionFilter}
                onChange={(val) => setConditionFilter(val)}
                options={[
                  { value: 'TODOS', label: 'Todos los neumáticos' },
                  { value: 'EXCELENTE', label: 'Excelente (Nuevo / óptimo)' },
                  { value: 'BUENA', label: 'Buena (Operativo regular)' },
                  { value: 'ALERTA_ROTACION_PREVENTIVA', label: 'Alerta Rotación (Semáforo Amarillo)' },
                  { value: 'RETIRO_OBLIGATORIO_DESGASTE', label: 'Retiro Obligatorio (Semáforo Rojo)' },
                ]}
              />
            </div>

            <VortexButton
              variant="primary"
              size="sm"
              icon={PlusCircle}
              onClick={onOpenCreateTire}
            >
              Nuevo Neumático
            </VortexButton>
          </div>

          <VortexDataTable
            columns={tiresColumns}
            data={tires}
            emptyMessage="No hay neumáticos registrados con el filtro seleccionado."
          />
        </div>
      )}

      {activeTab === 'insurance' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
            <div>
              <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Control de Cobertura y Vigencia de Pólizas</h3>
            </div>

            <VortexButton
              variant="primary"
              size="sm"
              icon={PlusCircle}
              onClick={onOpenCreatePolicy}
            >
              Nueva Póliza
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
            {insurancePolicies.map((pol) => {
              const isAlert = pol.policyStatus === 'POR_VENCER';
              const isExpired = pol.policyStatus === 'VENCIDA';

              return (
                <div key={pol.id} className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] p-4 shadow-sm flex flex-col justify-between">
                  <div>
                    <div className="flex justify-between items-start">
                      <div>
                        <div className="text-xs font-bold text-[var(--vtx-textPrimary)]">{pol.insuranceCompanyName}</div>
                        <div className="text-[11px] font-mono text-[var(--vtx-textMuted)]">Póliza: {pol.policyNumber} (Endoso {pol.endorsementNumber})</div>
                      </div>
                      <span className={`px-2 py-0.5 rounded-full text-[10px] font-bold ${
                        isExpired
                          ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
                          : isAlert
                          ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
                          : 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
                      }`}>
                        {pol.policyStatus}
                      </span>
                    </div>

                    <div className="mt-3 space-y-1.5 text-xs text-[var(--vtx-textSecondary)]">
                      <div className="flex justify-between">
                        <span className="text-[var(--vtx-textMuted)]">{t('Unidad:')}</span>
                        <span className="font-semibold text-[var(--vtx-textPrimary)]">{pol.unitNumber}</span>
                      </div>
                      <div className="flex justify-between">
                        <span className="text-[var(--vtx-textMuted)]">Cobertura:</span>
                        <span className="font-semibold">{pol.coverageType}</span>
                      </div>
                      <div className="flex justify-between">
                        <span className="text-[var(--vtx-textMuted)]">Suma Asegurada:</span>
                        <span className="font-bold text-[var(--vtx-textPrimary)]">
                          ${pol.insuredAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                        </span>
                      </div>
                      <div className="flex justify-between">
                        <span className="text-[var(--vtx-textMuted)]">Prima Neta:</span>
                        <span>${pol.netPremium.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
                      </div>
                      <div className="flex justify-between">
                        <span className="text-[var(--vtx-textMuted)]">Fin de Vigencia:</span>
                        <span className="font-semibold text-[var(--vtx-textPrimary)]">
                          {new Date(pol.effectiveEndDateUtc).toLocaleDateString('es-MX')}
                        </span>
                      </div>
                    </div>
                  </div>

                  <div className="mt-4 pt-3 border-t border-[var(--vtx-borderDefault)] flex justify-between items-center text-xs">
                    <div className="flex items-center gap-1.5 text-[var(--vtx-textMuted)]">
                      <PhoneCall className="w-3.5 h-3.5 text-[var(--vtx-semanticCryoText)]" />
                      <span>{pol.emergencyPhone || '800-CABINA'}</span>
                    </div>

                    <div className={`font-semibold ${
                      pol.daysRemaining < 0
                        ? 'text-[var(--vtx-semanticCritText)]'
                        : pol.daysRemaining <= 30
                        ? 'text-[var(--vtx-semanticWarnText)]'
                        : 'text-[var(--vtx-semanticOkText)]'
                    }`}>
                      {pol.daysRemaining < 0
                        ? `Vencida (${Math.abs(pol.daysRemaining)} d)`
                        : `${pol.daysRemaining} días restantes`}
                    </div>
                  </div>
                </div>
              );
            })}
          </div>
        </div>
      )}
    </>
  );
}
