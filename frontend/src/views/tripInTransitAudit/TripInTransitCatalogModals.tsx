import React from 'react';
import {
  CreateTripRequiredSupplyRequest,
  DisperseSupplyToTripRequest,
  CreateTripMovementTypeRequest,
  CreateTripEmptyConceptRequest,
} from '../../types/modular-engine';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';

export interface TripInTransitCatalogModalsProps {
  isSupplyModalOpen: boolean;
  onCloseSupply: () => void;
  supplyForm: CreateTripRequiredSupplyRequest;
  setSupplyForm: React.Dispatch<React.SetStateAction<CreateTripRequiredSupplyRequest>>;
  onSubmitSupply: (e: React.FormEvent) => void;

  isDispersionModalOpen: boolean;
  onCloseDispersion: () => void;
  dispersionForm: DisperseSupplyToTripRequest;
  setDispersionForm: React.Dispatch<React.SetStateAction<DisperseSupplyToTripRequest>>;
  onSubmitDispersion: (e: React.FormEvent) => void;

  isMovementModalOpen: boolean;
  onCloseMovement: () => void;
  movementForm: CreateTripMovementTypeRequest;
  setMovementForm: React.Dispatch<React.SetStateAction<CreateTripMovementTypeRequest>>;
  onSubmitMovement: (e: React.FormEvent) => void;

  isEmptyConceptModalOpen: boolean;
  onCloseEmptyConcept: () => void;
  emptyConceptForm: CreateTripEmptyConceptRequest;
  setEmptyConceptForm: React.Dispatch<React.SetStateAction<CreateTripEmptyConceptRequest>>;
  onSubmitEmptyConcept: (e: React.FormEvent) => void;

  loading: boolean;
}

export const TripInTransitCatalogModals: React.FC<TripInTransitCatalogModalsProps> = ({
  isSupplyModalOpen,
  onCloseSupply,
  supplyForm,
  setSupplyForm,
  onSubmitSupply,
  isDispersionModalOpen,
  onCloseDispersion,
  dispersionForm,
  setDispersionForm,
  onSubmitDispersion,
  isMovementModalOpen,
  onCloseMovement,
  movementForm,
  setMovementForm,
  onSubmitMovement,
  isEmptyConceptModalOpen,
  onCloseEmptyConcept,
  emptyConceptForm,
  setEmptyConceptForm,
  onSubmitEmptyConcept,
  loading,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {isDispersionModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={onCloseDispersion}
          title={<>Dispersión de Insumos y Sellos Fiscales</>}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onSubmitDispersion} className="p-6 space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">{t('Folio Viaje')}</label>
                <VortexInput
                  value={dispersionForm.waybillNumber}
                  onChange={(val) => setDispersionForm({ ...dispersionForm, waybillNumber: val })}
                  required
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Artículo a Dispersar</label>
                <VortexInput
                  value={dispersionForm.supplyName}
                  onChange={(val) => setDispersionForm({ ...dispersionForm, supplyName: val })}
                  required
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">{t('Cantidad')}</label>
                <VortexInput
                  type="number"
                  value={String(dispersionForm.dispersedQuantity ?? '')}
                  onChange={(val) => setDispersionForm({ ...dispersionForm, dispersedQuantity: Number(val) })}
                  min={1}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">{t('Unidad de Medida')}</label>
                <VortexInput
                  value={dispersionForm.unitOfMeasure}
                  onChange={(val) => setDispersionForm({ ...dispersionForm, unitOfMeasure: val })}
                />
              </div>
            </div>

            <div>
              <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">
                Series de Sellos Fiscales (Para Logística Especializada debe incluir prefijo &quot;ISO17712&quot;)
              </label>
              <VortexInput
                value={dispersionForm.serialNumbersOrTags || ''}
                onChange={(val) => setDispersionForm({ ...dispersionForm, serialNumbersOrTags: val })}
                placeholder="ej. ISO17712-BOLT-MX2026-8801, ISO17712-BOLT-MX2026-8802"
              />
            </div>

            <div>
              <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Operador Receptor</label>
              <VortexInput
                value={dispersionForm.dispersedToOperatorName || ''}
                onChange={(val) => setDispersionForm({ ...dispersionForm, dispersedToOperatorName: val })}
              />
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="secondary"
                onClick={onCloseDispersion}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
              >
                Dispersar al Viaje
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {isSupplyModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={onCloseSupply}
          title={<>Alta de Artículo Requerido por Viaje</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSubmitSupply} className="p-6 space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Código del Artículo</label>
                <VortexInput
                  value={supplyForm.itemCode}
                  onChange={(val) => setSupplyForm({ ...supplyForm, itemCode: val.toUpperCase() })}
                  required
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">{t('Categoría')}</label>
                <VortexSelect
                  value={supplyForm.itemCategory}
                  onChange={(val) => setSupplyForm({ ...supplyForm, itemCategory: val as any })}
                  options={[
                    { value: 'SECURITY_SEAL', label: 'Sello de Seguridad Fiscal' },
                    { value: 'CARGO_SECURING', label: 'Equipo de Sujeción (Bandas/Cadenas)' },
                    { value: 'PPE', label: 'EPP de Operador' },
                    { value: 'TARPAULIN_STRAPS', label: 'Lonas y Accesorios' },
                  ]}
                />
              </div>
            </div>

            <div>
              <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Descripción / Nombre</label>
              <VortexInput
                value={supplyForm.itemName}
                onChange={(val) => setSupplyForm({ ...supplyForm, itemName: val })}
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Cantidad Requerida</label>
                <VortexInput
                  type="number"
                  value={String(supplyForm.defaultRequiredQuantity ?? '')}
                  onChange={(val) => setSupplyForm({ ...supplyForm, defaultRequiredQuantity: Number(val) })}
                  min={1}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">{t('Unidad de Medida')}</label>
                <VortexInput
                  value={supplyForm.unitOfMeasure}
                  onChange={(val) => setSupplyForm({ ...supplyForm, unitOfMeasure: val.toUpperCase() })}
                />
              </div>
            </div>

            <VortexCheckbox
              checked={supplyForm.requiresSerialNumberAudit || false}
              onChange={(checked) => setSupplyForm({ ...supplyForm, requiresSerialNumberAudit: checked })}
              label="Requiere auditoría obligatoria de número de serie"
            />

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="secondary"
                onClick={onCloseSupply}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
              >
                Guardar en Catálogo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {isMovementModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={onCloseMovement}
          title={<>Nuevo Tipo de Movimiento de Viaje</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSubmitMovement} className="p-6 space-y-4 text-xs">
            <div>
              <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Código de Movimiento</label>
              <VortexInput
                value={movementForm.movementCode}
                onChange={(val) => setMovementForm({ ...movementForm, movementCode: val.toUpperCase() })}
                required
              />
            </div>
            <div>
              <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">{t('Descripción')}</label>
              <VortexInput
                value={movementForm.description}
                onChange={(val) => setMovementForm({ ...movementForm, description: val })}
                required
              />
            </div>
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Tarifa Operador ($ MXN)</label>
                <VortexInput
                  type="number"
                  value={String(movementForm.operatorRateAmount ?? '')}
                  onChange={(val) => setMovementForm({ ...movementForm, operatorRateAmount: Number(val) })}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Estado de Carga</label>
                <VortexSelect
                  value={movementForm.isLoaded ? '1' : '0'}
                  onChange={(val) => setMovementForm({ ...movementForm, isLoaded: val === '1' })}
                  options={[
                    { value: '1', label: 'Cargado' },
                    { value: '0', label: 'Vacío' },
                  ]}
                />
              </div>
            </div>
            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="secondary"
                onClick={onCloseMovement}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
              >
                
                {t('Guardar Movimiento')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {isEmptyConceptModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={onCloseEmptyConcept}
          title={<>Nuevo Concepto de Viaje Vacío</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSubmitEmptyConcept} className="p-6 space-y-4 text-xs">
            <div>
              <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Código de Concepto</label>
              <VortexInput
                value={emptyConceptForm.conceptCode}
                onChange={(val) => setEmptyConceptForm({ ...emptyConceptForm, conceptCode: val.toUpperCase() })}
                required
              />
            </div>
            <div>
              <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">{t('Descripción')}</label>
              <VortexInput
                value={emptyConceptForm.description}
                onChange={(val) => setEmptyConceptForm({ ...emptyConceptForm, description: val })}
                required
              />
            </div>
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Cuota / Tarifa ($ MXN)</label>
                <VortexInput
                  type="number"
                  value={String(emptyConceptForm.defaultRate ?? '')}
                  onChange={(val) => setEmptyConceptForm({ ...emptyConceptForm, defaultRate: Number(val) })}
                />
              </div>
              <div>
                <label className="block text-[var(--vtx-textSecondary)] font-medium mb-1">Pago a Operador</label>
                <VortexSelect
                  value={emptyConceptForm.isPayableToDriver ? '1' : '0'}
                  onChange={(val) => setEmptyConceptForm({ ...emptyConceptForm, isPayableToDriver: val === '1' })}
                  options={[
                    { value: '1', label: 'Pagable' },
                    { value: '0', label: 'Sin Pago' },
                  ]}
                />
              </div>
            </div>
            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="secondary"
                onClick={onCloseEmptyConcept}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
              >
                Guardar Concepto
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
