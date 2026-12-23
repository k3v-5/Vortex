import React from 'react';
import {
  useVortexTheme,
  VortexButton,
  VortexValidatedInput,
  VortexModal,
  VortexSelect,
  VortexCheckbox, useVortexI18n } from '../../components/vortex';
import { LookupPicker } from '../../components/modular/LookupPicker';
import type { useTireLifecycleAndRetreadState } from './useTireLifecycleAndRetreadState';
import type { useTireLifecycleAndRetreadOperations } from './useTireLifecycleAndRetreadOperations';

interface TireLifecycleInventoryAndMountModalsProps {
  state: ReturnType<typeof useTireLifecycleAndRetreadState>;
  operations: ReturnType<typeof useTireLifecycleAndRetreadOperations>;
}

export const TireLifecycleInventoryAndMountModals: React.FC<TireLifecycleInventoryAndMountModalsProps> = ({
  state,
  operations
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  const {
    showCreateModal,
    setShowCreateModal,
    createForm,
    setCreateForm,
    showMountModal,
    setShowMountModal,
    mountForm,
    setMountForm,
    showUnmountModal,
    setShowUnmountModal,
    unmountForm,
    setUnmountForm,
    savingAction
  } = state;

  const {
    handleCreateTire,
    handleMountTire,
    handleUnmountTire
  } = operations;

  return (
    <>
      <VortexModal
        isOpen={showCreateModal}
        onClose={() => setShowCreateModal(false)}
        title="Registrar Neumático en Almacén"
        maxWidthClass="max-w-2xl"
      >
        <form onSubmit={handleCreateTire} className="space-y-4">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Número Económico"
              value={createForm.economicNumber}
              onChange={(val) => setCreateForm({ ...createForm, economicNumber: val })}
              placeholder="Ej. LL-1025"
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label="Número de Serie / DOT"
              value={createForm.serialNumber}
              onChange={(val) => setCreateForm({ ...createForm, serialNumber: val })}
              placeholder="Ej. SR-8932014"
              ruleType="REQUIRED"
            />
          </div>

          <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>{t('Marca')}</label>
              <LookupPicker
                lookupKey="pick-marca-llantas"
                value={createForm.brandId ? String(createForm.brandId) : ''}
                onSelect={(item) => {
                  if (item) setCreateForm({ ...createForm, brandId: Number(item.id), brandName: item.description });
                }}
                placeholder="Seleccionar marca..."
              />
            </div>

            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>{t('Modelo')}</label>
              <LookupPicker
                lookupKey="pick-modelo-llantas"
                value={createForm.modelId ? String(createForm.modelId) : ''}
                onSelect={(item) => {
                  if (item) setCreateForm({ ...createForm, modelId: Number(item.id), modelName: item.description });
                }}
                placeholder="Seleccionar modelo..."
              />
            </div>

            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Medida</label>
              <LookupPicker
                lookupKey="pick-medidas-llantas"
                value={createForm.sizeId ? String(createForm.sizeId) : ''}
                onSelect={(item) => {
                  if (item) setCreateForm({ ...createForm, sizeId: Number(item.id), sizeName: item.description });
                }}
                placeholder="Seleccionar medida..."
              />
            </div>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Tipo de Llanta</label>
              <VortexSelect
                value={createForm.tireType}
                onChange={(val) => setCreateForm({ ...createForm, tireType: val })}
              >
                <option value="ORIGINAL">ORIGINAL (Nueva)</option>
                <option value="RENOVADO_R1">RENOVADO R1</option>
                <option value="RENOVADO_R2">RENOVADO R2</option>
              </VortexSelect>
            </div>

            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Diseño Banda</label>
              <VortexSelect
                value={createForm.treadPatternType}
                onChange={(val) => setCreateForm({ ...createForm, treadPatternType: val })}
              >
                <option value="TRACCION">TRACCIÓN</option>
                <option value="DIRECCION">DIRECCIÓN</option>
                <option value="ARRASTRE">ARRASTRE</option>
              </VortexSelect>
            </div>

            <VortexValidatedInput
              label="Profundidad Original (mm)"
              value={String(createForm.originalTreadDepthMm)}
              onChange={(val) => setCreateForm({ ...createForm, originalTreadDepthMm: parseFloat(val) || 0 })}
              ruleType="DECIMAL"
            />
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Presión Inicial (PSI)"
              value={String(createForm.currentPressurePsi)}
              onChange={(val) => setCreateForm({ ...createForm, currentPressurePsi: parseFloat(val) || 0 })}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Costo de Adquisición ($)"
              value={String(createForm.totalCost)}
              onChange={(val) => setCreateForm({ ...createForm, totalCost: parseFloat(val) || 0 })}
              ruleType="DECIMAL"
            />
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
            <VortexButton variant="secondary" onClick={() => setShowCreateModal(false)} type="button">
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={savingAction} disabled={savingAction}>
              {savingAction ? 'Registrando...' : 'Registrar Neumático'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showMountModal}
        onClose={() => setShowMountModal(false)}
        title={t('Montar Neumático en Unidad Vehicular')}
        maxWidthClass="max-w-2xl"
      >
        <form onSubmit={handleMountTire} className="space-y-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Neumático en Almacén</label>
            <LookupPicker
              lookupKey="pick-asigna-llanta"
              value={mountForm.tireId ? String(mountForm.tireId) : ''}
              onSelect={(item) => {
                if (item) setMountForm({ ...mountForm, tireId: Number(item.id) });
              }}
              placeholder={t('Buscar neumático disponible...')}
            />
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Unidad Vehicular</label>
              <LookupPicker
                lookupKey="pick-unidades-llantas"
                value={mountForm.unitId ? String(mountForm.unitId) : ''}
                onSelect={(item) => {
                  if (item) setMountForm({ ...mountForm, unitId: Number(item.id), unitEconomicNumber: item.code || item.description });
                }}
                placeholder={t('Buscar unidad...')}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Posición de Eje</label>
              <LookupPicker
                lookupKey="pick-posiciones-llantas"
                value={mountForm.positionCode}
                onSelect={(item) => {
                  if (item) setMountForm({ ...mountForm, positionCode: item.code || item.description });
                }}
                placeholder={t('Ej. 1DI, 2EII, etc.')}
              />
            </div>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
            <VortexValidatedInput
              label="Número de Eje"
              value={String(mountForm.axleNumber)}
              onChange={(val) => setMountForm({ ...mountForm, axleNumber: parseInt(val) || 1 })}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Odómetro de Unidad (km)"
              value={String(mountForm.mountOdometerKm)}
              onChange={(val) => setMountForm({ ...mountForm, mountOdometerKm: parseFloat(val) || 0 })}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Profundidad de Montaje (mm)"
              value={String(mountForm.mountTreadDepthMm)}
              onChange={(val) => setMountForm({ ...mountForm, mountTreadDepthMm: parseFloat(val) || 0 })}
              ruleType="DECIMAL"
            />
          </div>

          <div className="p-3.5 rounded-lg border space-y-3" style={{ borderColor: tokens.borderDefault, backgroundColor: tokens.bgElevated }}>
            <VortexCheckbox
              checked={mountForm.isDualPosition}
              onChange={(chk) => setMountForm({ ...mountForm, isDualPosition: chk })}
              label="Es montaje en posición dual (pareo con llanta gemela)"
            />

            {mountForm.isDualPosition && (
              <div>
                <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Neumático Gemelo (Dual Mate)</label>
                <LookupPicker
                  lookupKey="pick-llantas-maestro"
                  value={mountForm.dualMateTireId ? String(mountForm.dualMateTireId) : ''}
                  onSelect={(item) => {
                    if (item) setMountForm({ ...mountForm, dualMateTireId: Number(item.id), dualMateEconomicNumber: item.code || item.description });
                  }}
                  placeholder="Seleccionar neumático dual para validación de milimetraje..."
                />
              </div>
            )}
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
            <VortexButton variant="secondary" onClick={() => setShowMountModal(false)} type="button">
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={savingAction} disabled={savingAction}>
              {savingAction ? 'Montando...' : 'Confirmar Montaje'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showUnmountModal}
        onClose={() => setShowUnmountModal(false)}
        title={t('Desmontar Neumático de Unidad')}
        maxWidthClass="max-w-xl"
      >
        <form onSubmit={handleUnmountTire} className="space-y-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Neumático Montado</label>
            <LookupPicker
              lookupKey="pick-desasignar-llanta"
              value={unmountForm.mountId ? String(unmountForm.mountId) : ''}
              onSelect={(item) => {
                if (item) setUnmountForm({ ...unmountForm, mountId: Number(item.id) });
              }}
              placeholder={t('Buscar llanta actualmente montada...')}
            />
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <VortexValidatedInput
              label={t('Odómetro Actual (km)')}
              value={String(unmountForm.unmountOdometerKm)}
              onChange={(val) => setUnmountForm({ ...unmountForm, unmountOdometerKm: parseFloat(val) || 0 })}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Profundidad Remanente (mm)"
              value={String(unmountForm.unmountTreadDepthMm)}
              onChange={(val) => setUnmountForm({ ...unmountForm, unmountTreadDepthMm: parseFloat(val) || 0 })}
              ruleType="DECIMAL"
            />
          </div>

          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Motivo de Desmontaje</label>
            <VortexSelect
              value={unmountForm.unmountReason}
              onChange={(val) => setUnmountForm({ ...unmountForm, unmountReason: val })}
            >
              <option value="ROTACION_PREVENTIVA">ROTACIÓN PREVENTIVA</option>
              <option value="DESGASTE_NORMAL">DESGASTE NORMAL (PARA ALMACÉN)</option>
              <option value="ENVIO_RENOVADO">ENVÍO A RENOVADO</option>
              <option value="DESECHO_IRREVERSIBLE">BAJA DEFINITIVA A DESECHO</option>
            </VortexSelect>
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
            <VortexButton variant="secondary" onClick={() => setShowUnmountModal(false)} type="button">
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="danger" type="submit" loading={savingAction} disabled={savingAction}>
              {savingAction ? 'Desmontando...' : 'Confirmar Desmontaje'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
