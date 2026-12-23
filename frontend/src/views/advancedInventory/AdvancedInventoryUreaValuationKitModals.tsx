import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexValidatedInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { LookupPicker } from '../../components/modular/LookupPicker';
import type { LookupItem } from '../../types/modular-engine';
import {
  DispatchUreaRequest,
  RunInventoryValuationRequest,
  CreateProductKitRequest,
} from '../../types/modular-engine';

interface AdvancedInventoryUreaValuationKitModalsProps {
  selectedCompanyId: number;
  isSubmitting: boolean;
  modalError?: string | null;
  onClearError?: () => void;
  // Urea Modal
  isUreaModalOpen: boolean;
  setIsUreaModalOpen: (open: boolean) => void;
  ureaForm: DispatchUreaRequest;
  setUreaForm: React.Dispatch<React.SetStateAction<DispatchUreaRequest>>;
  handleDispatchUrea: (e: React.FormEvent) => Promise<void>;
  // Valuation Modal
  isValuationModalOpen: boolean;
  setIsValuationModalOpen: (open: boolean) => void;
  valuationForm: RunInventoryValuationRequest;
  setValuationForm: React.Dispatch<React.SetStateAction<RunInventoryValuationRequest>>;
  handleRunValuation: (e: React.FormEvent) => Promise<void>;
  // Kit Modal
  isKitModalOpen: boolean;
  setIsKitModalOpen: (open: boolean) => void;
  kitForm: CreateProductKitRequest;
  setKitForm: React.Dispatch<React.SetStateAction<CreateProductKitRequest>>;
  handleCreateKit: (e: React.FormEvent) => Promise<void>;
}

export const AdvancedInventoryUreaValuationKitModals: React.FC<
  AdvancedInventoryUreaValuationKitModalsProps
> = ({
  selectedCompanyId,
  isSubmitting,
  modalError,
  onClearError,
  isUreaModalOpen,
  setIsUreaModalOpen,
  ureaForm,
  setUreaForm,
  handleDispatchUrea,
  isValuationModalOpen,
  setIsValuationModalOpen,
  valuationForm,
  setValuationForm,
  handleRunValuation,
  isKitModalOpen,
  setIsKitModalOpen,
  kitForm,
  setKitForm,
  handleCreateKit,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={isUreaModalOpen}
        onClose={() => setIsUreaModalOpen(false)}
        title="Registrar Despacho de Urea Líquida (AdBlue)"
        errorMessage={modalError}
        onClearError={onClearError}
      >
        <form onSubmit={handleDispatchUrea} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Tanque Emisor"
              ruleType="REQUIRED"
              value={ureaForm.originWarehouseName}
              onChange={(val) => setUreaForm({ ...ureaForm, originWarehouseName: String(val) })}
            />
            <LookupPicker
              lookupKey="unidades-tracto"
              label="Unidad / Cisterna Destino"
              companyId={selectedCompanyId}
              value={ureaForm.targetVehicleEconomicNumber}
              placeholder="Seleccionar unidad destino..."
              onSelect={(item: LookupItem | null) =>
                setUreaForm({ ...ureaForm, targetVehicleEconomicNumber: item ? (item.code || item.description || item.id) : '' })
              }
            />
          </div>
          <div className="grid grid-cols-3 gap-3">
            <VortexValidatedInput
              label={t('Litros Despachados')}
              ruleType="DECIMAL"
              value={String(ureaForm.litersDispatched)}
              onChange={(val) => setUreaForm({ ...ureaForm, litersDispatched: Number(val) || 0 })}
            />
            <VortexValidatedInput
              label="Densidad (g/cm³)"
              ruleType="DECIMAL"
              value={String(ureaForm.liquidDensityGramsCm3)}
              onChange={(val) => setUreaForm({ ...ureaForm, liquidDensityGramsCm3: Number(val) || 0 })}
            />
            <VortexValidatedInput
              label="Precio / Litro (MXN)"
              ruleType="DECIMAL"
              value={String(ureaForm.unitPricePerLiter)}
              onChange={(val) => setUreaForm({ ...ureaForm, unitPricePerLiter: Number(val) || 0 })}
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Lote Fabricante"
              ruleType="REQUIRED"
              value={ureaForm.manufacturerBatchNumber}
              onChange={(val) => setUreaForm({ ...ureaForm, manufacturerBatchNumber: String(val) })}
            />
            <LookupPicker
              lookupKey="operadores"
              label="Operador / Receptor"
              companyId={selectedCompanyId}
              value={ureaForm.operatorOrReceiverName}
              placeholder={t('Seleccionar operador...')}
              onSelect={(item: LookupItem | null) =>
                setUreaForm({ ...ureaForm, operatorOrReceiverName: item ? (item.description || item.code || item.id) : '' })
              }
            />
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" type="button" onClick={() => setIsUreaModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={isSubmitting} disabled={isSubmitting}>
              Registrar Despacho
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isValuationModalOpen}
        onClose={() => setIsValuationModalOpen(false)}
        title={t('Certificación de Valuación de Inventario')}
        errorMessage={modalError}
        onClearError={onClearError}
      >
        <form onSubmit={handleRunValuation} className="space-y-4">
          <VortexValidatedInput
            label="Almacén a Valuar"
            ruleType="REQUIRED"
            value={valuationForm.warehouseName}
            onChange={(val) => setValuationForm({ ...valuationForm, warehouseName: String(val) })}
          />
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Método de Valuación
            </label>
            <VortexSelect
              size="sm"
              value={valuationForm.valuationMethod}
              onChange={(val) => setValuationForm({ ...valuationForm, valuationMethod: val })}
              className="w-full"
            >
              <option value="AVERAGE_COST">Costo Promedio Ponderado (CPP - Estándar NIF C-4)</option>
              <option value="FIFO_PEPS">PEPS / FIFO (Primeras Entradas Primeras Salidas - Fiscal SAT)</option>
            </VortexSelect>
          </div>
          <VortexValidatedInput
            label="Auditor Certificador"
            ruleType="REQUIRED"
            value={valuationForm.performedByUserName}
            onChange={(val) => setValuationForm({ ...valuationForm, performedByUserName: String(val) })}
          />
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" type="button" onClick={() => setIsValuationModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={isSubmitting} disabled={isSubmitting}>
              Certificar Valuación
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isKitModalOpen}
        onClose={() => setIsKitModalOpen(false)}
        title={t('Crear Kit de Refacciones para Flota')}
        errorMessage={modalError}
        onClearError={onClearError}
      >
        <form onSubmit={handleCreateKit} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Código del Kit"
              ruleType="REQUIRED"
              value={kitForm.kitCode}
              onChange={(val) => setKitForm({ ...kitForm, kitCode: String(val) })}
            />
            <VortexValidatedInput
              label="Categoría Mtto"
              ruleType="REQUIRED"
              value={kitForm.maintenanceCategory}
              onChange={(val) => setKitForm({ ...kitForm, maintenanceCategory: String(val) })}
            />
          </div>
          <VortexValidatedInput
            label="Nombre del Kit"
            ruleType="REQUIRED"
            value={kitForm.kitName}
            onChange={(val) => setKitForm({ ...kitForm, kitName: String(val) })}
          />
          <VortexValidatedInput
            label="Descripción del Ensamble"
            value={kitForm.description}
            onChange={(val) => setKitForm({ ...kitForm, description: String(val) })}
          />
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" type="button" onClick={() => setIsKitModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={isSubmitting} disabled={isSubmitting}>
              Registrar Kit
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
