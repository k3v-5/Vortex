import React from 'react';
import { VortexModal, VortexInput, VortexButton, useVortexI18n } from '../../components/vortex';
import {
  CreateIndustrialFormulaRequest,
  CreateProductionBatchMixRequest,
  ConfirmMixPreparationRequest,
  CreateProductKitMasterRequest,
  CreateWarrantyCardCgiRequest,
} from '../../types/modular-engine';

interface IndustrialFormulasWarehouseModalsProps {
  tokens: any;
  actionLoading: boolean;
  // Formula modal
  showFormulaModal: boolean;
  setShowFormulaModal: (show: boolean) => void;
  formulaForm: CreateIndustrialFormulaRequest;
  setFormulaForm: React.Dispatch<React.SetStateAction<CreateIndustrialFormulaRequest>>;
  handleCreateFormula: (e: React.FormEvent) => Promise<void>;
  // Mix modal
  showMixModal: boolean;
  setShowMixModal: (show: boolean) => void;
  mixForm: CreateProductionBatchMixRequest;
  setMixForm: React.Dispatch<React.SetStateAction<CreateProductionBatchMixRequest>>;
  handleCreateMix: (e: React.FormEvent) => Promise<void>;
  // Confirm mix modal
  showConfirmMixModal: boolean;
  setShowConfirmMixModal: (show: boolean) => void;
  confirmMixId: number;
  setConfirmMixId: (id: number) => void;
  confirmForm: ConfirmMixPreparationRequest;
  setConfirmForm: React.Dispatch<React.SetStateAction<ConfirmMixPreparationRequest>>;
  handleConfirmMix: (e: React.FormEvent) => Promise<void>;
  // Kit modal
  showKitModal: boolean;
  setShowKitModal: (show: boolean) => void;
  kitForm: CreateProductKitMasterRequest;
  setKitForm: React.Dispatch<React.SetStateAction<CreateProductKitMasterRequest>>;
  handleCreateKit: (e: React.FormEvent) => Promise<void>;
  // CGI modal
  showCgiModal: boolean;
  setShowCgiModal: (show: boolean) => void;
  cgiForm: CreateWarrantyCardCgiRequest;
  setCgiForm: React.Dispatch<React.SetStateAction<CreateWarrantyCardCgiRequest>>;
  handleCreateCgi: (e: React.FormEvent) => Promise<void>;
}

export const IndustrialFormulasWarehouseModals: React.FC<IndustrialFormulasWarehouseModalsProps> = ({
  tokens,
  actionLoading,
  showFormulaModal,
  setShowFormulaModal,
  formulaForm,
  setFormulaForm,
  handleCreateFormula,
  showMixModal,
  setShowMixModal,
  mixForm,
  setMixForm,
  handleCreateMix,
  showConfirmMixModal,
  setShowConfirmMixModal,
  confirmMixId,
  setConfirmMixId,
  confirmForm,
  setConfirmForm,
  handleConfirmMix,
  showKitModal,
  setShowKitModal,
  kitForm,
  setKitForm,
  handleCreateKit,
  showCgiModal,
  setShowCgiModal,
  cgiForm,
  setCgiForm,
  handleCreateCgi,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showFormulaModal}
        onClose={() => setShowFormulaModal(false)}
        title={t('Crear Fórmula Maestra de Transformación (BOM)')}
      >
        <form onSubmit={handleCreateFormula} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>{t('Código')}</label>
              <VortexInput
                value={formulaForm.code}
                onChange={(val) => setFormulaForm({ ...formulaForm, code: val })}
                placeholder="FORM-001"
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>Nombre de la Fórmula</label>
              <VortexInput
                value={formulaForm.name}
                onChange={(val) => setFormulaForm({ ...formulaForm, name: val })}
                placeholder="Solvente Desengrasante 200L"
                required
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>Producto Compuesto</label>
              <VortexInput
                value={formulaForm.outputProductName}
                onChange={(val) => setFormulaForm({ ...formulaForm, outputProductName: val })}
                placeholder="Tambor 200L"
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>Cantidad Base</label>
              <VortexInput
                type="number"
                value={formulaForm.quantity}
                onChange={(val) => setFormulaForm({ ...formulaForm, quantity: parseFloat(val) || 0 })}
                required
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>{t('Unidad de Medida')}</label>
              <VortexInput
                value={formulaForm.measurementUnitCode}
                onChange={(val) => setFormulaForm({ ...formulaForm, measurementUnitCode: val })}
                placeholder="LT / KG / PZA"
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>Peso Esperado (Kg)</label>
              <VortexInput
                type="number"
                value={formulaForm.totalWeightKg}
                onChange={(val) => setFormulaForm({ ...formulaForm, totalWeightKg: parseFloat(val) || 0 })}
                required
              />
            </div>
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" onClick={() => setShowFormulaModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={actionLoading}>
              Guardar Fórmula
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showMixModal}
        onClose={() => setShowMixModal(false)}
        title="Programar Orden de Revoltura y Mezcla"
      >
        <form onSubmit={handleCreateMix} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>ID Fórmula Base</label>
              <VortexInput
                type="number"
                value={mixForm.formulaId}
                onChange={(val) => setMixForm({ ...mixForm, formulaId: parseInt(val, 10) || 1 })}
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>{t('Almacén')}</label>
              <VortexInput
                value={mixForm.warehouseName}
                onChange={(val) => setMixForm({ ...mixForm, warehouseName: val })}
                required
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>Cantidad Programada</label>
              <VortexInput
                type="number"
                value={mixForm.scheduledQuantity}
                onChange={(val) => setMixForm({ ...mixForm, scheduledQuantity: parseFloat(val) || 0 })}
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>Fecha de Preparación</label>
              <VortexInput
                type="date"
                value={mixForm.preparationDate}
                onChange={(val) => setMixForm({ ...mixForm, preparationDate: val })}
                required
              />
            </div>
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" onClick={() => setShowMixModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={actionLoading}>
              Programar Lote
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showConfirmMixModal}
        onClose={() => setShowConfirmMixModal(false)}
        title={t('Confirmar y Finalizar Lote de Revoltura')}
      >
        <form onSubmit={handleConfirmMix} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>ID Lote Revoltura</label>
              <VortexInput
                type="number"
                value={confirmMixId}
                onChange={(val) => setConfirmMixId(parseInt(val, 10) || 1)}
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>Cantidad Final Confirmada</label>
              <VortexInput
                type="number"
                value={confirmForm.confirmedQuantity}
                onChange={(val) => setConfirmForm({ ...confirmForm, confirmedQuantity: parseFloat(val) || 0 })}
                required
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>Código de Autorización de Supervisión</label>
            <VortexInput
              value={confirmForm.supervisorAuthorizationCode || ''}
              onChange={(val) => setConfirmForm({ ...confirmForm, supervisorAuthorizationCode: val })}
              placeholder="SUP-AUTH-XXXX (si hay variación de mezcla)"
            />
          </div>

          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>Observaciones / Bitácora</label>
            <VortexInput
              value={confirmForm.comments || ''}
              onChange={(val) => setConfirmForm({ ...confirmForm, comments: val })}
              placeholder={t('Condiciones de mezclado y prueba de densidad...')}
            />
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" onClick={() => setShowConfirmMixModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={actionLoading}>
              Confirmar Mezcla
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showKitModal}
        onClose={() => setShowKitModal(false)}
        title={t('Crear Kit Maestro de Componentes y Refacciones')}
      >
        <form onSubmit={handleCreateKit} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>Código del Kit</label>
              <VortexInput
                value={kitForm.kitCode}
                onChange={(val) => setKitForm({ ...kitForm, kitCode: val })}
                placeholder="KIT-AFIN-01"
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>Nombre del Kit</label>
              <VortexInput
                value={kitForm.name}
                onChange={(val) => setKitForm({ ...kitForm, name: val })}
                placeholder={t('Kit Afinación Mayor Tracto')}
                required
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>Descripción y Aplicación</label>
            <VortexInput
              value={kitForm.description}
              onChange={(val) => setKitForm({ ...kitForm, description: val })}
              placeholder={t('Filtros y empaques para motor Cummins...')}
              required
            />
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" onClick={() => setShowKitModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={actionLoading}>
              Guardar Kit
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showCgiModal}
        onClose={() => setShowCgiModal(false)}
        title="Registrar Certificado / Tarjeta CGI de Garantía"
      >
        <form onSubmit={handleCreateCgi} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>Número CGI</label>
              <VortexInput
                value={cgiForm.cardNumber}
                onChange={(val) => setCgiForm({ ...cgiForm, cardNumber: val })}
                placeholder="CGI-2026-XXXX"
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>Fecha de Activación</label>
              <VortexInput
                type="date"
                value={cgiForm.activationDate}
                onChange={(val) => setCgiForm({ ...cgiForm, activationDate: val })}
                required
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>Componente Garantizado</label>
              <VortexInput
                value={cgiForm.associatedProductName || ''}
                onChange={(val) => setCgiForm({ ...cgiForm, associatedProductName: val })}
                placeholder="Transmisión Eaton Fuller"
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>Fabricante / Proveedor</label>
              <VortexInput
                value={cgiForm.supplierOrVendor}
                onChange={(val) => setCgiForm({ ...cgiForm, supplierOrVendor: val })}
                placeholder="Eaton Corporation"
              />
            </div>
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" onClick={() => setShowCgiModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={actionLoading}>
              Activar Tarjeta CGI
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
