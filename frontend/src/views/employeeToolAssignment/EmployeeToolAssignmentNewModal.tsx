import React from 'react';
import { Plus, X } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import type {
  ToolEquipmentItemDto,
  AssignmentFormState,
} from './employeeToolAssignmentTypes';

interface NewModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  items: ToolEquipmentItemDto[];
  assignmentForm: AssignmentFormState;
  setAssignmentForm: React.Dispatch<React.SetStateAction<AssignmentFormState>>;
}

export function EmployeeToolAssignmentNewModal({
  isOpen,
  onClose,
  onSubmit,
  items,
  assignmentForm,
  setAssignmentForm,
}: NewModalProps) {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  const handleAddItemRow = () => {
    const available = items.filter((i) => i.status === 1 || i.statusName === 'Disponible');
    if (available.length > 0) {
      setAssignmentForm((prev) => ({
        ...prev,
        selectedItems: [
          ...prev.selectedItems,
          {
            toolEquipmentItemId: available[0].id,
            quantity: 1,
            unitCost: available[0].replacementCost,
            condition: 1,
            obs: '',
          },
        ],
      }));
    }
  };

  const handleItemChange = (idx: number, itId: number) => {
    const it = items.find((i) => i.id === itId);
    const next = [...assignmentForm.selectedItems];
    next[idx].toolEquipmentItemId = itId;
    if (it) next[idx].unitCost = it.replacementCost;
    setAssignmentForm({ ...assignmentForm, selectedItems: next });
  };

  const handleQuantityChange = (idx: number, qty: number) => {
    const next = [...assignmentForm.selectedItems];
    next[idx].quantity = qty;
    setAssignmentForm({ ...assignmentForm, selectedItems: next });
  };

  const handleRemoveItem = (idx: number) => {
    const next = assignmentForm.selectedItems.filter((_, i) => i !== idx);
    setAssignmentForm({ ...assignmentForm, selectedItems: next });
  };

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={t('Generar Acta de Resguardo de Herramientas')}
      maxWidthClass="max-w-2xl"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexSelect
            label="Tipo de Resguardo"
            value={String(assignmentForm.assignmentType)}
            onChange={(val) => setAssignmentForm({ ...assignmentForm, assignmentType: Number(val) })}
            options={[
              { value: '1', label: 'A Colaborador Directo' },
              { value: '2', label: 'A Unidad de Transporte' },
              { value: '3', label: 'Mixto (Colaborador + Unidad)' },
            ]}
          />

          <VortexInput
            label="Económico / Unidad"
            value={assignmentForm.unitPlateOrEco}
            onChange={(val) => setAssignmentForm({ ...assignmentForm, unitPlateOrEco: val })}
            placeholder="Ej. T-101"
          />
        </div>

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label={t('ID Empleado')}
            type="number"
            min="1"
            value={assignmentForm.employeeId ? String(assignmentForm.employeeId) : ''}
            onChange={(val) => setAssignmentForm({ ...assignmentForm, employeeId: Number(val) || 0 })}
            required
          />

          <VortexInput
            label={t('ID Unidad')}
            type="number"
            min="1"
            value={assignmentForm.unitId ? String(assignmentForm.unitId) : ''}
            onChange={(val) => setAssignmentForm({ ...assignmentForm, unitId: Number(val) || 0 })}
          />
        </div>

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Nombre del Colaborador"
            value={assignmentForm.employeeFullName}
            onChange={(val) => setAssignmentForm({ ...assignmentForm, employeeFullName: val })}
            required
          />

          <VortexInput
            label="Puesto del Colaborador"
            value={assignmentForm.employeePosition}
            onChange={(val) => setAssignmentForm({ ...assignmentForm, employeePosition: val })}
          />
        </div>

        <VortexInput
          label="Firmante / Custodio Responsable"
          value={assignmentForm.responsibleSignerName}
          onChange={(val) => setAssignmentForm({ ...assignmentForm, responsibleSignerName: val })}
          required
        />

        <VortexTextarea
          label="Notas / Observaciones del Resguardo"
          value={assignmentForm.notes}
          onChange={(val) => setAssignmentForm({ ...assignmentForm, notes: val })}
          rows={2}
        />

        <div className="space-y-2 border-t pt-3">
          <div className="flex justify-between items-center">
            <span className="text-sm font-bold text-[var(--vtx-textPrimary)]">Herramientas / Accesorios para Entregar</span>
            <VortexButton
              variant="secondary"
              size="sm"
              icon={Plus}
              onClick={handleAddItemRow}
            >
              Agregar Renglón
            </VortexButton>
          </div>

          {assignmentForm.selectedItems.map((row, idx) => (
            <div key={idx} className="flex gap-2 items-center bg-[var(--vtx-bgElevated)] p-2 rounded border text-xs">
              <VortexSelect
                value={String(row.toolEquipmentItemId)}
                onChange={(val) => handleItemChange(idx, Number(val))}
                options={items.map((it) => ({
                  value: String(it.id),
                  label: `${it.itemCode} - ${it.name} ($${it.replacementCost})`,
                }))}
                className="flex-1"
              />

              <VortexInput
                type="number"
                min="1"
                value={String(row.quantity)}
                onChange={(val) => handleQuantityChange(idx, Number(val))}
                className="w-20 text-center"
              />

              <VortexButton
                variant="danger"
                size="sm"
                icon={X}
                onClick={() => handleRemoveItem(idx)}
              />
            </div>
          ))}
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
            Firmar Digitalmente y Emitir Responsiva
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}
