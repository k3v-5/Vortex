import React from 'react';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexModal, useVortexI18n,
} from '../../components/vortex';
import { TollAuditState } from './useTollAuditState';

interface TollAuditBoothAndTagModalsProps {
  state: TollAuditState;
  onSubmitBooth: (e: React.FormEvent) => Promise<void>;
  onSubmitTag: (e: React.FormEvent) => Promise<void>;
}

export const TollAuditBoothAndTagModals: React.FC<TollAuditBoothAndTagModalsProps> = ({
  state,
  onSubmitBooth,
  onSubmitTag,
}) => {
  const { t } = useVortexI18n();
  const {
    loading,
    showBoothModal,
    setShowBoothModal,
    editingBooth,
    boothForm,
    setBoothForm,
    showTagModal,
    setShowTagModal,
    tagForm,
    setTagForm,
  } = state;

  return (
    <>
      {showBoothModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowBoothModal(false)}
          title={editingBooth ? 'Editar Caseta de Peaje' : 'Nueva Caseta de Peaje'}
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={onSubmitBooth} className="mt-4 space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Código de Caseta"
                required
                disabled={!!editingBooth}
                value={boothForm.code}
                onChange={(val) => setBoothForm({ ...boothForm, code: val })}
              />
              <VortexInput
                label={t('Nombre Comercial')}
                required
                value={boothForm.name}
                onChange={(val) => setBoothForm({ ...boothForm, name: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Nombre Oficial SCT"
                value={boothForm.sctName}
                onChange={(val) => setBoothForm({ ...boothForm, sctName: val })}
              />
              <VortexInput
                label="Concesionaria / Proveedor"
                required
                value={boothForm.providerName}
                onChange={(val) => setBoothForm({ ...boothForm, providerName: val })}
              />
            </div>

            <div className="p-3 bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)] rounded-xl">
              <div className="text-xs font-bold text-[var(--vtx-textSecondary)] mb-2 uppercase">
                Tarifas por Número de Ejes (MXN)
              </div>
              <div className="grid grid-cols-4 gap-3 text-xs">
                <VortexInput
                  label="2 Ejes"
                  type="number"
                  step="0.01"
                  value={boothForm.rate2Axles.toString()}
                  onChange={(val) => setBoothForm({ ...boothForm, rate2Axles: Number(val) || 0 })}
                />
                <VortexInput
                  label="3 Ejes"
                  type="number"
                  step="0.01"
                  value={boothForm.rate3Axles.toString()}
                  onChange={(val) => setBoothForm({ ...boothForm, rate3Axles: Number(val) || 0 })}
                />
                <VortexInput
                  label="4 Ejes"
                  type="number"
                  step="0.01"
                  value={boothForm.rate4Axles.toString()}
                  onChange={(val) => setBoothForm({ ...boothForm, rate4Axles: Number(val) || 0 })}
                />
                <VortexInput
                  label="5 Ejes (T3-S2)"
                  type="number"
                  step="0.01"
                  value={boothForm.rate5Axles.toString()}
                  onChange={(val) => setBoothForm({ ...boothForm, rate5Axles: Number(val) || 0 })}
                />
                <VortexInput
                  label="6 Ejes"
                  type="number"
                  step="0.01"
                  value={boothForm.rate6Axles.toString()}
                  onChange={(val) => setBoothForm({ ...boothForm, rate6Axles: Number(val) || 0 })}
                />
                <VortexInput
                  label="7 Ejes"
                  type="number"
                  step="0.01"
                  value={boothForm.rate7Axles.toString()}
                  onChange={(val) => setBoothForm({ ...boothForm, rate7Axles: Number(val) || 0 })}
                />
                <VortexInput
                  label="8 Ejes"
                  type="number"
                  step="0.01"
                  value={boothForm.rate8Axles.toString()}
                  onChange={(val) => setBoothForm({ ...boothForm, rate8Axles: Number(val) || 0 })}
                />
                <VortexInput
                  label="9 Ejes (Full)"
                  type="number"
                  step="0.01"
                  value={boothForm.rate9Axles.toString()}
                  onChange={(val) => setBoothForm({ ...boothForm, rate9Axles: Number(val) || 0 })}
                />
              </div>
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowBoothModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                loading={loading} disabled={loading}
                variant="primary"
              >
                {loading ? 'Guardando...' : 'Guardar Caseta'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showTagModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowTagModal(false)}
          title="Registrar Nuevo TAG"
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSubmitTag} className="mt-4 space-y-4">
            <VortexInput
              label="Número de TAG (Código de Barras/RFID)"
              required
              placeholder="ej. IAVE-8849201"
              value={tagForm.tagNumber}
              onChange={(val) => setTagForm({ ...tagForm, tagNumber: val })}
            />
            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label={t('Proveedor')}
                value={tagForm.provider}
                onChange={(val) => setTagForm({ ...tagForm, provider: val })}
                options={[
                  { value: 'IAVE', label: 'IAVE' },
                  { value: 'PASE', label: 'PASE' },
                  { value: 'TeleVía', label: 'TeleVía' },
                  { value: 'ViaPass', label: 'ViaPass' },
                ]}
              />
              <VortexInput
                label="Saldo Inicial (MXN)"
                type="number"
                step="0.01"
                required
                value={tagForm.initialBalance.toString()}
                onChange={(val) => setTagForm({ ...tagForm, initialBalance: Number(val) || 0 })}
              />
            </div>
            <VortexInput
              label="Número de Serie del Dispositivo"
              required
              placeholder="SN-99882200"
              value={tagForm.serialNumber}
              onChange={(val) => setTagForm({ ...tagForm, serialNumber: val })}
            />
            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowTagModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                loading={loading} disabled={loading}
                variant="primary"
              >
                {loading ? 'Registrando...' : 'Registrar TAG'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
