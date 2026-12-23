import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import type {
  CreateToolEquipmentItemRequest,
  CreateToolEquipmentCategoryRequest,
  ToolEquipmentCategoryDto,
} from './employeeToolAssignmentTypes';

interface NewItemModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  itemForm: CreateToolEquipmentItemRequest;
  setItemForm: React.Dispatch<React.SetStateAction<CreateToolEquipmentItemRequest>>;
  categories: ToolEquipmentCategoryDto[];
}

export function NewItemModal({
  isOpen,
  onClose,
  onSubmit,
  itemForm,
  setItemForm,
  categories,
}: NewItemModalProps) {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title="Registrar Herramienta / Dispositivo"
      maxWidthClass="max-w-xl"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexSelect
            label={t('Categoría')}
            value={String(itemForm.categoryId)}
            onChange={(val) => setItemForm({ ...itemForm, categoryId: Number(val) })}
            options={categories.map((c) => ({ value: String(c.id), label: c.name }))}
          />

          <VortexInput
            label="Código del Activo"
            value={itemForm.itemCode}
            onChange={(val) => setItemForm({ ...itemForm, itemCode: val })}
            required
            placeholder="Ej. TORQ-2026"
          />
        </div>

        <VortexInput
          label="Nombre / Descripción de Herramienta"
          value={itemForm.name}
          onChange={(val) => setItemForm({ ...itemForm, name: val })}
          required
          placeholder={t('Ej. Pistola Neumática de Impacto 1/2 pulgada')}
        />

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label={t('Marca')}
            value={itemForm.brand || ''}
            onChange={(val) => setItemForm({ ...itemForm, brand: val })}
          />
          <VortexInput
            label={t('Modelo')}
            value={itemForm.model || ''}
            onChange={(val) => setItemForm({ ...itemForm, model: val })}
          />
        </div>

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label={t('Número de Serie')}
            value={itemForm.serialNumber || ''}
            onChange={(val) => setItemForm({ ...itemForm, serialNumber: val })}
          />
          <VortexInput
            label="Costo de Reposición ($ MXN)"
            type="number"
            value={String(itemForm.replacementCost)}
            onChange={(val) => setItemForm({ ...itemForm, replacementCost: Number(val), commercialValue: Number(val) })}
            required
          />
        </div>

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="IMEI Móvil (Opcional)"
            value={itemForm.imeiNumber || ''}
            onChange={(val) => setItemForm({ ...itemForm, imeiNumber: val })}
            maxLength={15}
            placeholder={t('15 dígitos numéricos')}
          />
          <VortexInput
            label="Ubicación Almacén"
            value={itemForm.warehouseLocation || ''}
            onChange={(val) => setItemForm({ ...itemForm, warehouseLocation: val })}
          />
        </div>

        <div className="flex justify-end gap-3 pt-4 border-t">
          <VortexButton
            variant="secondary"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            type="submit"
          >
            Guardar en Catálogo
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}

interface NewCategoryModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  categoryForm: CreateToolEquipmentCategoryRequest;
  setCategoryForm: React.Dispatch<React.SetStateAction<CreateToolEquipmentCategoryRequest>>;
}

export function NewCategoryModal({
  isOpen,
  onClose,
  onSubmit,
  categoryForm,
  setCategoryForm,
}: NewCategoryModalProps) {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={t('Alta de Categoría / Clasificación')}
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <VortexInput
          label="Código de Categoría"
          value={categoryForm.code}
          onChange={(val) => setCategoryForm({ ...categoryForm, code: val })}
          required
          placeholder={t('Ej. CAT-SEG-01')}
        />

        <VortexInput
          label={t('Nombre')}
          value={categoryForm.name}
          onChange={(val) => setCategoryForm({ ...categoryForm, name: val })}
          required
          placeholder={t('Ej. Equipos de Seguridad Vial y Rescate')}
        />

        <VortexSelect
          label="Tipo de Activo"
          value={String(categoryForm.categoryType)}
          onChange={(val) => setCategoryForm({ ...categoryForm, categoryType: Number(val) })}
          options={[
            { value: '1', label: 'Herramientas Mecánicas de Taller' },
            { value: '2', label: 'Accesorios de Cabina' },
            { value: '3', label: 'Telefonía Celular y SIMs' },
            { value: '4', label: 'Equipos de Cómputo y Scanners OBD' },
            { value: '5', label: 'Seguridad Vial y Emergencias' },
          ]}
        />

        <div className="flex items-center gap-4 text-xs font-semibold text-[var(--vtx-textSecondary)]">
          <VortexCheckbox
            label="Requiere No. Serie"
            checked={categoryForm.requiresSerialNumber}
            onChange={(checked) => setCategoryForm({ ...categoryForm, requiresSerialNumber: checked })}
          />
          <VortexCheckbox
            label="Inspección Periódica"
            checked={categoryForm.requiresNom068Inspection}
            onChange={(checked) => setCategoryForm({ ...categoryForm, requiresNom068Inspection: checked })}
          />
        </div>

        <div className="flex justify-end gap-3 pt-4 border-t">
          <VortexButton
            variant="secondary"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            type="submit"
          >
            Guardar Categoría
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}
