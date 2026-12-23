import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  FixedAssetCategoryDto,
  CreateOrUpdateAssetPayload,
  CreateAssetCategoryPayload,
} from '../../types/modular-engine';

interface FixedAssetsTrackingAssetAndCategoryModalsProps {
  showAssetModal: boolean;
  setShowAssetModal: (show: boolean) => void;
  selectedAssetId: number | null;
  assetForm: CreateOrUpdateAssetPayload;
  setAssetForm: React.Dispatch<React.SetStateAction<CreateOrUpdateAssetPayload>>;
  handleSaveAsset: (e: React.FormEvent) => void;
  categories: FixedAssetCategoryDto[];

  showCategoryModal: boolean;
  setShowCategoryModal: (show: boolean) => void;
  categoryForm: CreateAssetCategoryPayload;
  setCategoryForm: React.Dispatch<React.SetStateAction<CreateAssetCategoryPayload>>;
  handleSaveCategory: (e: React.FormEvent) => void;
}

export function FixedAssetsTrackingAssetAndCategoryModals({
  showAssetModal,
  setShowAssetModal,
  selectedAssetId,
  assetForm,
  setAssetForm,
  handleSaveAsset,
  categories,
  showCategoryModal,
  setShowCategoryModal,
  categoryForm,
  setCategoryForm,
  handleSaveCategory,
}: FixedAssetsTrackingAssetAndCategoryModalsProps) {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showAssetModal}
        onClose={() => setShowAssetModal(false)}
        title={
          selectedAssetId
            ? 'Modificar Activo Capitalizable'
            : 'Registrar Nuevo Activo Capitalizable'
        }
        maxWidthClass="max-w-2xl"
      >
        <form onSubmit={handleSaveAsset} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Código del Activo
              </label>
              <VortexInput
                value={assetForm.assetCode}
                onChange={(val) =>
                  setAssetForm({ ...assetForm, assetCode: val })
                }
                className="font-mono"
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Número Económico
              </label>
              <VortexInput
                value={assetForm.economicNumber}
                onChange={(val) =>
                  setAssetForm({ ...assetForm, economicNumber: val })
                }
                className="font-mono"
                required
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Número de Serie / VIN (17 caracteres)
              </label>
              <VortexInput
                value={assetForm.serialVinNumber}
                onChange={(val) =>
                  setAssetForm({
                    ...assetForm,
                    serialVinNumber: val.toUpperCase(),
                  })
                }
                maxLength={17}
                className="font-mono"
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Placas de Circulación
              </label>
              <VortexInput
                value={assetForm.licensePlates}
                onChange={(val) =>
                  setAssetForm({
                    ...assetForm,
                    licensePlates: val.toUpperCase(),
                  })
                }
                className="font-mono"
              />
            </div>
          </div>

          <div className="grid grid-cols-3 gap-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                
                {t('Marca')}
              </label>
              <VortexInput
                value={assetForm.brand}
                onChange={(val) => setAssetForm({ ...assetForm, brand: val })}
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                
                {t('Modelo')}
              </label>
              <VortexInput
                value={assetForm.model}
                onChange={(val) => setAssetForm({ ...assetForm, model: val })}
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Año Modelo
              </label>
              <VortexInput
                type="number"
                value={assetForm.modelYear}
                onChange={(val) =>
                  setAssetForm({ ...assetForm, modelYear: Number(val) })
                }
                className="font-mono"
                required
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Costo de Adquisición
              </label>
              <VortexInput
                type="number"
                step="0.01"
                value={assetForm.acquisitionCost}
                onChange={(val) =>
                  setAssetForm({
                    ...assetForm,
                    acquisitionCost: Number(val),
                  })
                }
                className="font-mono"
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                
                {t('Categoría')}
              </label>
              <VortexSelect
                value={assetForm.categoryId}
                onChange={(val) =>
                  setAssetForm({ ...assetForm, categoryId: Number(val) })
                }
                options={categories.map((c) => ({
                  value: c.id,
                  label: `${c.name} (${c.code})`,
                }))}
              />
            </div>
          </div>

          <div className="flex gap-4 pt-2">
            <VortexCheckbox
              label="Activo Motriz (Motorizado)"
              checked={assetForm.isMotorized}
              onChange={(checked) =>
                setAssetForm({ ...assetForm, isMotorized: checked })
              }
            />
            <VortexCheckbox
              label="Equipado con GPS / Telemetría"
              checked={assetForm.hasTelematicsGps}
              onChange={(checked) =>
                setAssetForm({ ...assetForm, hasTelematicsGps: checked })
              }
            />
          </div>

          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton
              variant="secondary"
              onClick={() => setShowAssetModal(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton type="submit" variant="primary">
              Guardar Activo
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showCategoryModal}
        onClose={() => setShowCategoryModal(false)}
        title={t('Crear Categoría de Activos Fijos')}
        maxWidthClass="max-w-lg"
      >
        <form onSubmit={handleSaveCategory} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                
                {t('Código')}
              </label>
              <VortexInput
                value={categoryForm.code}
                onChange={(val) =>
                  setCategoryForm({ ...categoryForm, code: val })
                }
                className="font-mono"
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Tasa Depreciación Anual (%)
              </label>
              <VortexInput
                type="number"
                step="0.1"
                value={categoryForm.annualDepreciationRatePercent}
                onChange={(val) =>
                  setCategoryForm({
                    ...categoryForm,
                    annualDepreciationRatePercent: Number(val),
                  })
                }
                className="font-mono"
                required
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Nombre de la Categoría
            </label>
            <VortexInput
              value={categoryForm.name}
              onChange={(val) =>
                setCategoryForm({ ...categoryForm, name: val })
              }
              required
            />
          </div>

          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Plantilla Contable
            </label>
            <VortexInput
              value={categoryForm.accountingTemplateCode}
              onChange={(val) =>
                setCategoryForm({
                  ...categoryForm,
                  accountingTemplateCode: val,
                })
              }
              className="font-mono"
            />
          </div>

          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton
              variant="secondary"
              onClick={() => setShowCategoryModal(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton type="submit" variant="primary">
              Crear Categoría
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
}
