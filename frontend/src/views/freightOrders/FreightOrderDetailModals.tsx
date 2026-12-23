import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import type {
  CustomerFreightOrderDto,
  AddFreightOrderProductDto,
  AddFreightOrderChargeDto,
  AddFreightOrderAttachmentDto,
} from '../../types/modular-engine';

interface FreightOrderDetailModalsProps {
  selectedOrder: CustomerFreightOrderDto | null;

  // Add Product
  showAddProductModal: boolean;
  onCloseAddProduct: () => void;
  productForm: AddFreightOrderProductDto;
  setProductForm: React.Dispatch<React.SetStateAction<AddFreightOrderProductDto>>;
  onAddProduct: () => Promise<void>;

  // Add Charge
  showAddChargeModal: boolean;
  onCloseAddCharge: () => void;
  chargeForm: AddFreightOrderChargeDto;
  setChargeForm: React.Dispatch<React.SetStateAction<AddFreightOrderChargeDto>>;
  onAddCharge: () => Promise<void>;

  // Add Attachment
  showAddAttachmentModal: boolean;
  onCloseAddAttachment: () => void;
  attachmentForm: AddFreightOrderAttachmentDto;
  setAttachmentForm: React.Dispatch<React.SetStateAction<AddFreightOrderAttachmentDto>>;
  onAddAttachment: () => Promise<void>;

  loading: boolean;
}

export const FreightOrderDetailModals: React.FC<FreightOrderDetailModalsProps> = ({
  selectedOrder,
  showAddProductModal,
  onCloseAddProduct,
  productForm,
  setProductForm,
  onAddProduct,

  showAddChargeModal,
  onCloseAddCharge,
  chargeForm,
  setChargeForm,
  onAddCharge,

  showAddAttachmentModal,
  onCloseAddAttachment,
  attachmentForm,
  setAttachmentForm,
  onAddAttachment,

  loading,
}) => {
  const { t } = useVortexI18n();
  if (!selectedOrder) return null;

  return (
    <>
      {showAddProductModal && (
        <VortexModal
          isOpen={showAddProductModal}
          onClose={onCloseAddProduct}
          title={<>Agregar Mercancía al Pedido {selectedOrder.folio}</>}
          maxWidthClass="max-w-xl"
        >
          <div className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Clave ProdServ SAT (8 dígitos):"
                required
                value={productForm.satProductServiceCode}
                onChange={(val) => setProductForm({ ...productForm, satProductServiceCode: val })}
              />
              <VortexInput
                label="Descripción del Producto:"
                required
                value={productForm.description}
                onChange={(val) => setProductForm({ ...productForm, description: val })}
              />
            </div>

            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                label="Cantidad:"
                type="number"
                required
                min={1}
                value={productForm.quantity}
                onChange={(val) => setProductForm({ ...productForm, quantity: Number(val) })}
              />
              <VortexInput
                label="Unidad de Medida:"
                required
                value={productForm.unitOfMeasure}
                onChange={(val) => setProductForm({ ...productForm, unitOfMeasure: val })}
              />
              <VortexInput
                label="Clave Unidad SAT:"
                required
                value={productForm.satUnitCode}
                onChange={(val) => setProductForm({ ...productForm, satUnitCode: val })}
              />
            </div>

            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                label="Peso (kg):"
                type="number"
                required
                min={1}
                value={productForm.weightKg}
                onChange={(val) => setProductForm({ ...productForm, weightKg: Number(val) })}
              />
              <VortexInput
                label="Volumen (m³):"
                type="number"
                required
                min={0}
                step="0.1"
                value={productForm.volumeM3}
                onChange={(val) => setProductForm({ ...productForm, volumeM3: Number(val) })}
              />
              <VortexInput
                label="Valor Estimado MXN:"
                type="number"
                required
                min={1}
                value={productForm.estimatedValueMxn}
                onChange={(val) => setProductForm({ ...productForm, estimatedValueMxn: Number(val) })}
              />
            </div>

            <div className="pt-2">
              <VortexCheckbox
                id="isHazmat"
                checked={productForm.isHazardousMaterial}
                onChange={(checked) => setProductForm({ ...productForm, isHazardousMaterial: checked })}
                label="¿Es Material Peligroso (HazMat / NOM-002-SCT)?"
              />
            </div>

            {productForm.isHazardousMaterial && (
              <VortexInput
                label="Código ONU / Clave HazMat:"
                required
                placeholder="ej. UN1203"
                value={productForm.hazMatCode || ''}
                onChange={(val) => setProductForm({ ...productForm, hazMatCode: val })}
              />
            )}

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                variant="secondary"
                onClick={onCloseAddProduct}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                onClick={onAddProduct}
                loading={loading} disabled={loading}
              >
                Guardar Mercancía
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {showAddChargeModal && (
        <VortexModal
          isOpen={showAddChargeModal}
          onClose={onCloseAddCharge}
          title={<>Agregar Cargo Comercial Adicional</>}
          maxWidthClass="max-w-md"
        >
          <div className="space-y-3 text-xs">
            <VortexInput
              label="Código Concepto:"
              required
              value={chargeForm.conceptCode}
              onChange={(val) => setChargeForm({ ...chargeForm, conceptCode: val })}
            />

            <VortexInput
              label="Descripción del Cargo:"
              required
              value={chargeForm.conceptDescription}
              onChange={(val) => setChargeForm({ ...chargeForm, conceptDescription: val })}
            />

            <VortexInput
              label="Importe Subtotal (MXN):"
              type="number"
              required
              min={1}
              value={chargeForm.subtotal}
              onChange={(val) => setChargeForm({ ...chargeForm, subtotal: Number(val) })}
            />

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                variant="secondary"
                onClick={onCloseAddCharge}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="success"
                onClick={onAddCharge}
                loading={loading} disabled={loading}
              >
                Registrar Cargo
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {showAddAttachmentModal && (
        <VortexModal
          isOpen={showAddAttachmentModal}
          onClose={onCloseAddAttachment}
          title={<>Adjuntar Archivo al Pedido</>}
          maxWidthClass="max-w-md"
        >
          <div className="space-y-3 text-xs">
            <VortexSelect
              label="Tipo de Documento:"
              value={attachmentForm.documentTypeName}
              onChange={(val) => setAttachmentForm({ ...attachmentForm, documentTypeName: val })}
              options={[
                { value: 'CartaPorteFirmada', label: 'Carta Porte Firmada por Cliente' },
                { value: 'OrdenDeCompraCliente', label: 'Orden de Compra del Cliente' },
                { value: 'PedimentoAduanal', label: 'Pedimento Aduanal / DODA' },
                { value: 'EvidenciaEntregaFotografica', label: 'Evidencia de Entrega / Fotografía' },
                { value: 'HojaSeguridadHazMat', label: 'Hoja de Seguridad HazMat' },
              ]}
            />

            <VortexInput
              label="Nombre de Archivo:"
              required
              value={attachmentForm.fileName}
              onChange={(val) => setAttachmentForm({ ...attachmentForm, fileName: val })}
            />

            <VortexInput
              label="URL / Ubicación de Almacenamiento:"
              required
              value={attachmentForm.storageUrl}
              onChange={(val) => setAttachmentForm({ ...attachmentForm, storageUrl: val })}
            />

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                variant="secondary"
                onClick={onCloseAddAttachment}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                onClick={onAddAttachment}
                loading={loading} disabled={loading}
              >
                Adjuntar Documento
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
