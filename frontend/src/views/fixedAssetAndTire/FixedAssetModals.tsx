import { Truck } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import {
  FixedAssetDto,
  CreateFixedAssetRequest,
  GenerateDepreciationRequest,
} from '../../types/modular-engine';

export interface FixedAssetModalsProps {
  isCreateAssetModalOpen: boolean;
  onCloseCreateAssetModal: () => void;
  newAsset: CreateFixedAssetRequest;
  setNewAsset: (req: CreateFixedAssetRequest) => void;
  onCreateAsset: (e: React.FormEvent) => void;

  isDepreciateModalOpen: boolean;
  onCloseDepreciateModal: () => void;
  selectedAssetForDepreciation: FixedAssetDto | null;
  depreciationData: GenerateDepreciationRequest;
  setDepreciationData: (req: GenerateDepreciationRequest) => void;
  onExecuteDepreciation: (e: React.FormEvent) => void;

  loading: boolean;
}

export function FixedAssetModals({
  isCreateAssetModalOpen,
  onCloseCreateAssetModal,
  newAsset,
  setNewAsset,
  onCreateAsset,
  isDepreciateModalOpen,
  onCloseDepreciateModal,
  selectedAssetForDepreciation,
  depreciationData,
  setDepreciationData,
  onExecuteDepreciation,
  loading,
}: FixedAssetModalsProps) {
  const { t } = useVortexI18n();
  return (
    <>
      {isCreateAssetModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={onCloseCreateAssetModal}
          title={
            <div className="flex items-center gap-2">
              <Truck className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              <span>Alta de Activo Fijo (LISR Art. 34)</span>
            </div>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onCreateAsset} className="p-5 space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Código de Activo"
                required
                value={newAsset.assetCode}
                onChange={(val) => setNewAsset({ ...newAsset, assetCode: val })}
                placeholder="ACT-2026-001"
              />

              <VortexSelect
                label="Tipo de Activo"
                value={newAsset.assetType}
                onChange={(val) => setNewAsset({ ...newAsset, assetType: val })}
                options={[
                  { value: 'TRACTOCAMION', label: 'Tractocamión (25% anual)' },
                  { value: 'REMOLQUE', label: 'Semirremolque / Caja (10% anual)' },
                  { value: 'DOLLY', label: 'Dolly H / A (10% anual)' },
                  { value: 'VEHICULO_UTILITARIO', label: 'Vehículo Utilitario' },
                  { value: 'EQUIPO_COMPUTO', label: 'Equipo de Cómputo (30% anual)' },
                  { value: 'MAQUINARIA_TALLER', label: 'Maquinaria de Taller (10% anual)' },
                ]}
              />
            </div>

            <VortexInput
              label="Descripción del Activo"
              required
              value={newAsset.description}
              onChange={(val) => setNewAsset({ ...newAsset, description: val })}
              placeholder="ej. Tractocamión Kenworth T680 2024"
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Costo Original MOI ($)"
                type="number"
                step="0.01"
                required
                value={newAsset.originalAcquisitionCost}
                onChange={(val) =>
                  setNewAsset({ ...newAsset, originalAcquisitionCost: parseFloat(val) || 0 })
                }
              />

              <VortexInput
                label="Valor de Rescate / Desecho ($)"
                type="number"
                step="0.01"
                value={newAsset.residualValue}
                onChange={(val) =>
                  setNewAsset({ ...newAsset, residualValue: parseFloat(val) || 0 })
                }
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Serie o VIN"
                value={newAsset.serialOrVin || ''}
                onChange={(val) => setNewAsset({ ...newAsset, serialOrVin: val })}
                placeholder="3BCH..."
              />

              <VortexInput
                label="Unidad Económica Asignada"
                value={newAsset.associatedUnitNumber || ''}
                onChange={(val) => setNewAsset({ ...newAsset, associatedUnitNumber: val })}
                placeholder="T-101"
              />
            </div>

            <div className="p-3 bg-[var(--vtx-semanticCryoBg)] border border-[var(--vtx-semanticCryoBorder)] rounded-lg text-[var(--vtx-semanticCryoText)] text-[11px]">
              La cuota mensual de amortización se generará de forma automática según la tasa anual autorizada por la LISR.
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="secondary" onClick={onCloseCreateAssetModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit" loading={loading} disabled={loading}>
                Guardar Activo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {isDepreciateModalOpen && selectedAssetForDepreciation && (
        <VortexModal
          isOpen={true}
          onClose={onCloseDepreciateModal}
          title={t('Calcular Depreciación Mensual')}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onExecuteDepreciation} className="p-5 space-y-4 text-xs">
            <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg space-y-1">
              <div className="font-bold text-[var(--vtx-textPrimary)]">
                {selectedAssetForDepreciation.assetCode} - {selectedAssetForDepreciation.description}
              </div>
              <div className="text-[var(--vtx-textMuted)]">
                Costo MOI: ${selectedAssetForDepreciation.originalAcquisitionCost.toLocaleString('es-MX')}
              </div>
              <div className="text-[var(--vtx-textMuted)]">
                Tasa Anual: {selectedAssetForDepreciation.annualDepreciationRate}% ({selectedAssetForDepreciation.assetType})
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Año Fiscal')}
                type="number"
                value={depreciationData.fiscalYear}
                onChange={(val) =>
                  setDepreciationData({ ...depreciationData, fiscalYear: parseInt(val) || 2026 })
                }
              />

              <VortexSelect
                label="Mes del Periodo"
                value={depreciationData.fiscalPeriodMonth}
                onChange={(val) =>
                  setDepreciationData({ ...depreciationData, fiscalPeriodMonth: parseInt(val) || 1 })
                }
                options={[1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12].map((m) => ({
                  value: m,
                  label: `Mes ${m}`,
                }))}
              />
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="secondary" onClick={onCloseDepreciateModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit" loading={loading} disabled={loading}>
                Contabilizar Póliza
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
}
