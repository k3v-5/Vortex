import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';
import type {
  CreateOrUpdateSupplyItemRequest,
  CreateSupplyRequisitionRequest,
  AuthorizeRequisitionRequest,
  DispenseRequisitionItemRequest,
  SupplyRequisitionItemDto,
} from '../../types/modular-engine';

interface SupplyItemModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateOrUpdateSupplyItemRequest;
  setForm: (form: CreateOrUpdateSupplyItemRequest) => void;
  onSubmit: (e: React.FormEvent) => void;
  actionLoading: boolean;
}

export const SupplyItemModal: React.FC<SupplyItemModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
  actionLoading,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal isOpen={isOpen} onClose={onClose} title={t('Alta de Insumo, Refacción o Fluido Operativo')}>
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Código Insumo"
            type="text"
            required
            value={form.itemCode}
            onChange={(val) => setForm({ ...form, itemCode: val })}
          />
          <VortexInput
            label={t('Categoría')}
            type="text"
            required
            value={form.category}
            onChange={(val) => setForm({ ...form, category: val })}
          />
        </div>

        <VortexInput
          label="Descripción Completa"
          type="text"
          required
          value={form.name}
          onChange={(val) => setForm({ ...form, name: val })}
        />

        <div className="grid grid-cols-3 gap-3">
          <VortexSelect
            label="Unidad Medida"
            value={form.unitOfMeasure}
            onChange={(val) => setForm({ ...form, unitOfMeasure: val })}
            options={[
              { value: 'PZA', label: 'Pieza (PZA)' },
              { value: 'JGO', label: 'Juego (JGO)' },
              { value: 'LTS', label: 'Litros (LTS)' },
              { value: 'GAL', label: 'Galón (GAL)' },
              { value: 'MTR', label: 'Metro (MTR)' },
              { value: 'KG', label: 'Kilogramo (KG)' },
            ]}
          />
          <VortexInput
            label="Costo Promedio ($)"
            type="number"
            step="0.01"
            min="0"
            required
            value={String(form.averageCost)}
            onChange={(val) => setForm({ ...form, averageCost: Number(val) })}
          />
          <VortexInput
            label="Stock Inicial"
            type="number"
            step="1"
            min="0"
            value={String(form.currentStock)}
            onChange={(val) => setForm({ ...form, currentStock: Number(val) })}
          />
        </div>

        <div className="grid grid-cols-3 gap-3">
          <VortexInput
            label="Stock Mínimo"
            type="number"
            step="1"
            min="0"
            value={String(form.minStock)}
            onChange={(val) => setForm({ ...form, minStock: Number(val) })}
          />
          <VortexInput
            label="Stock Máximo"
            type="number"
            step="1"
            min="1"
            value={String(form.maxStock)}
            onChange={(val) => setForm({ ...form, maxStock: Number(val) })}
          />
          <VortexInput
            label="Días Garantía"
            type="number"
            step="1"
            min="0"
            value={String(form.warrantyDays)}
            onChange={(val) => setForm({ ...form, warrantyDays: Number(val) })}
          />
        </div>

        <div className="flex justify-end gap-2 pt-2">
          <VortexButton variant="secondary" size="sm" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" size="sm" type="submit" loading={actionLoading} disabled={actionLoading}>
            {actionLoading ? 'Guardando...' : 'Guardar Insumo'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface RequisitionModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateSupplyRequisitionRequest;
  setForm: (form: CreateSupplyRequisitionRequest) => void;
  onSubmit: (e: React.FormEvent) => void;
  actionLoading: boolean;
}

export const RequisitionModal: React.FC<RequisitionModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
  actionLoading,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal isOpen={isOpen} onClose={onClose} title={t('Crear Requisición de Insumos y Repuestos')}>
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Folio Requisición"
            type="text"
            required
            value={form.requisitionFolio}
            onChange={(val) => setForm({ ...form, requisitionFolio: val })}
          />
          <VortexSelect
            label={t('Prioridad')}
            value={form.priority}
            onChange={(val) => setForm({ ...form, priority: val })}
            options={[
              { value: 'NORMAL', label: 'Normal (Mantenimiento Programado)' },
              { value: 'ALTA', label: 'Alta (Taller Preventivo)' },
              { value: 'URGENTE', label: 'Urgente (Unidad Detenida)' },
              { value: 'EMERGENCIA_EN_RUTA', label: 'Emergencia en Ruta (Auxilio Vial)' },
            ]}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Trabajador Solicitante"
            type="text"
            required
            value={form.requestedByWorkerName}
            onChange={(val) => setForm({ ...form, requestedByWorkerName: val })}
          />
          <VortexInput
            label="Departamento / Cuadrilla"
            type="text"
            required
            value={form.department}
            onChange={(val) => setForm({ ...form, department: val })}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Unidad Objetivo (Económico)"
            type="text"
            placeholder={t('Ej. TR-104 o dejar vacío si es general')}
            value={form.targetUnitEconomicNumber || ''}
            onChange={(val) => setForm({ ...form, targetUnitEconomicNumber: val })}
          />
          <VortexInput
            label="Fecha Requerida de Entrega"
            type="date"
            required
            value={form.requiredDate}
            onChange={(val) => setForm({ ...form, requiredDate: val })}
          />
        </div>

        <VortexTextarea
          label="Justificación Operativa"
          rows={2}
          required
          value={form.justification || ''}
          onChange={(val) => setForm({ ...form, justification: val })}
        />

        <div className="flex justify-end gap-2 pt-2">
          <VortexButton variant="secondary" size="sm" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" size="sm" type="submit" loading={actionLoading} disabled={actionLoading}>
            {actionLoading ? 'Creando...' : 'Crear Requisición'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface AuthorizeModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: AuthorizeRequisitionRequest;
  setForm: (form: AuthorizeRequisitionRequest) => void;
  onSubmit: (e: React.FormEvent) => void;
  actionLoading: boolean;
}

export const AuthorizeModal: React.FC<AuthorizeModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
  actionLoading,
}) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && form.authorizedBy !== sessionAuthorizer) {
      setForm({ ...form, authorizedBy: sessionAuthorizer });
    }
  }, [sessionAuthorizer, form.authorizedBy]);

  return (
    <VortexModal isOpen={isOpen} onClose={onClose} title={t('Dictamen y Autorización de Requisición')}>
      <form onSubmit={onSubmit} className="space-y-4">
        <VortexSelect
          label="Resolución"
          value={form.approve ? '1' : '0'}
          onChange={(val) => setForm({ ...form, approve: val === '1' })}
          options={[
            { value: '1', label: 'Autorizar Requisición para Despacho' },
            { value: '0', label: 'Rechazar Solicitud' },
          ]}
        />

        <VortexInput
          label="Autorizado / Revisado Por"
          type="text"
          required
          readOnly
          disabled
          value={sessionAuthorizer}
        />

        <VortexTextarea
          label="Observaciones / Dictamen Técnico"
          rows={3}
          value={form.justification || ''}
          onChange={(val) => setForm({ ...form, justification: val })}
        />

        <div className="flex justify-end gap-2 pt-2">
          <VortexButton variant="secondary" size="sm" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" size="sm" type="submit" loading={actionLoading} disabled={actionLoading}>
            {actionLoading ? 'Procesando...' : 'Registrar Dictamen'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface DispenseModalProps {
  isOpen: boolean;
  onClose: () => void;
  selectedDispenseItem: SupplyRequisitionItemDto | null;
  form: DispenseRequisitionItemRequest;
  setForm: (form: DispenseRequisitionItemRequest) => void;
  onSubmit: (e: React.FormEvent) => void;
  actionLoading: boolean;
}

export const DispenseModal: React.FC<DispenseModalProps> = ({
  isOpen,
  onClose,
  selectedDispenseItem,
  form,
  setForm,
  onSubmit,
  actionLoading,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={selectedDispenseItem ? `Despachar ${selectedDispenseItem.supplyItemName}` : 'Despacho de Insumo'}
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <VortexInput
          label="Cantidad a Despachar"
          type="number"
          step="1"
          min="1"
          required
          value={String(form.quantityToDispense)}
          onChange={(val) => setForm({ ...form, quantityToDispense: Number(val) })}
        />

        <VortexTextarea
          label="Notas de Entrega / Firma Almacén"
          rows={2}
          value={form.notes || ''}
          onChange={(val) => setForm({ ...form, notes: val })}
        />

        <div className="flex justify-end gap-2 pt-2">
          <VortexButton variant="secondary" size="sm" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" size="sm" type="submit" loading={actionLoading} disabled={actionLoading}>
            {actionLoading ? 'Surtir...' : 'Confirmar Entrega'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
