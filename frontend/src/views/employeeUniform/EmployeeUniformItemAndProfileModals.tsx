import { FormEvent } from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import type {
  UniformPpeItemDto,
  CreateUniformPpeItemRequest,
  SaveEmployeeUniformProfileRequest,
} from './employeeUniformTypes';

interface ItemModalProps {
  isOpen: boolean;
  editingItem: UniformPpeItemDto | null;
  onClose: () => void;
  onSubmit: (e: FormEvent) => void;
  form: CreateUniformPpeItemRequest;
  setForm: React.Dispatch<React.SetStateAction<CreateUniformPpeItemRequest>>;
}

export function ItemModal({
  isOpen,
  editingItem,
  onClose,
  onSubmit,
  form,
  setForm,
}: ItemModalProps) {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>{editingItem ? 'Editar Prenda / EPP' : 'Nueva Prenda o Equipo de Protección (EPP)'}</>}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Código de Prenda"
            required
            value={form.itemCode}
            onChange={(val) => setForm({ ...form, itemCode: val })}
            placeholder="UNI-CAM-01"
          />
          <VortexSelect
            label={t('Categoría')}
            value={form.category as string}
            onChange={(val) => setForm({ ...form, category: val })}
            options={[
              { value: 'Camisa', label: 'Camisa' },
              { value: 'Pantalon', label: 'Pantalón' },
              { value: 'Calzado', label: 'Calzado Industrial' },
              { value: 'ChalecoReflejante', label: 'Chaleco Reflejante' },
              { value: 'ChamarraTermica', label: 'Chamarra Térmica Reefer' },
              { value: 'CascoProteccion', label: 'Casco de Protección' },
              { value: 'LentesSeguridad', label: 'Lentes de Seguridad' },
              { value: 'GuantesCarnaza', label: 'Guantes de Carnaza' },
            ]}
          />
        </div>

        <VortexInput
          label="Nombre / Descripción Oficial"
          required
          value={form.name}
          onChange={(val) => setForm({ ...form, name: val })}
          placeholder={t('Camisa de Operador Manga Larga con Logotipo y Seguridad')}
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Norma Oficial STPS / SCT"
            required
            value={form.standardNorm}
            onChange={(val) => setForm({ ...form, standardNorm: val })}
            placeholder="NOM-017-STPS-2008"
          />
          <VortexInput
            label="Costo Unitario ($MXN)"
            type="number"
            step="0.01"
            required
            value={form.unitCost}
            onChange={(val) => setForm({ ...form, unitCost: Number(val) })}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Ciclo Renovación (Meses)"
            type="number"
            required
            value={form.replacementCycleMonths}
            onChange={(val) => setForm({ ...form, replacementCycleMonths: Number(val) })}
          />
          <VortexInput
            label="Ubicación Patio"
            required
            value={form.yardLocation}
            onChange={(val) => setForm({ ...form, yardLocation: val })}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Stock Inicial"
            type="number"
            required
            value={form.stockQuantity}
            onChange={(val) => setForm({ ...form, stockQuantity: Number(val) })}
          />
          <VortexInput
            label="Punto de Reorden"
            type="number"
            required
            value={form.reorderPoint}
            onChange={(val) => setForm({ ...form, reorderPoint: Number(val) })}
          />
        </div>

        <div className="pt-2">
          <VortexCheckbox
            label="Devolución obligatoria en baja laboral (Seguridad Patrimonial Seguridad)"
            checked={form.isMandatoryReturnOnSeparation}
            onChange={(checked) => setForm({ ...form, isMandatoryReturnOnSeparation: checked })}
          />
        </div>

        <div className="flex justify-end gap-2 pt-4 border-t">
          <VortexButton
            variant="secondary"
            type="button"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            type="submit"
          >
            {editingItem ? 'Guardar Cambios' : 'Registrar Prenda'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}

interface ProfileModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: FormEvent) => void;
  form: SaveEmployeeUniformProfileRequest;
  setForm: React.Dispatch<React.SetStateAction<SaveEmployeeUniformProfileRequest>>;
}

export function ProfileModal({
  isOpen,
  onClose,
  onSubmit,
  form,
  setForm,
}: ProfileModalProps) {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Perfil Antropométrico de Tallas</>}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="ID Colaborador"
            type="number"
            required
            value={form.employeeId}
            onChange={(val) => setForm({ ...form, employeeId: Number(val) })}
          />
          <VortexInput
            label="Número de Nómina"
            required
            value={form.employeeNumber}
            onChange={(val) => setForm({ ...form, employeeNumber: val })}
          />
        </div>

        <VortexInput
          label={t('Nombre Completo')}
          required
          value={form.employeeName}
          onChange={(val) => setForm({ ...form, employeeName: val })}
        />

        <VortexSelect
          label={t('Departamento')}
          value={form.department}
          onChange={(val) => setForm({ ...form, department: val })}
          options={[
            { value: 'Operaciones', label: 'Operaciones / Tráfico' },
            { value: 'Mantenimiento', label: 'Taller Mecánico / Patio' },
            { value: 'Seguridad', label: 'Seguridad Patrimonial' },
            { value: 'Administracion', label: 'Administración' },
          ]}
        />

        <div className="grid grid-cols-3 gap-3">
          <VortexInput
            label="Talla Camisa"
            required
            value={form.shirtSize}
            onChange={(val) => setForm({ ...form, shirtSize: val })}
            placeholder="M / G / XL"
          />
          <VortexInput
            label="Talla Pantalón"
            required
            value={form.pantsSize}
            onChange={(val) => setForm({ ...form, pantsSize: val })}
            placeholder="32 / 34 / 36"
          />
          <VortexInput
            label="Calzado (MX)"
            required
            value={form.shoeSize}
            onChange={(val) => setForm({ ...form, shoeSize: val })}
            placeholder="27 / 27.5 / 28"
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Talla Chaleco Reflejante"
            required
            value={form.reflectiveVestSize}
            onChange={(val) => setForm({ ...form, reflectiveVestSize: val })}
            placeholder="G / XL"
          />
          <VortexInput
            label="Talla Chamarra Térmica"
            required
            value={form.jacketSize}
            onChange={(val) => setForm({ ...form, jacketSize: val })}
            placeholder="XL / XXL"
          />
        </div>

        <VortexTextarea
          label={t('Observaciones')}
          value={form.remarks || ''}
          onChange={(val) => setForm({ ...form, remarks: val })}
          rows={2}
        />

        <div className="flex justify-end gap-2 pt-4 border-t">
          <VortexButton
            variant="secondary"
            type="button"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            type="submit"
          >
            Guardar Perfil de Tallas
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}
