import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
} from '../../components/vortex';
import {
  ComputerAssetDto,
  ComputerTypeDto,
  CreateComputerAssetRequest,
  CreateComputerAccessoryRequest,
  AssignComputerAssetRequest,
  ReturnComputerAssetRequest,
  ComputerAssignmentDto,
} from '../../types/modular-engine';

interface ComputerModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateComputerAssetRequest;
  setForm: (form: CreateComputerAssetRequest) => void;
  onSubmit: (e: React.FormEvent) => void;
  computerTypes: ComputerTypeDto[];
  loading: boolean;
}

export const ComputerModal: React.FC<ComputerModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
  computerTypes,
  loading,
}) => (
  <VortexModal isOpen={isOpen} onClose={onClose} title="Registrar Nuevo Equipo de Cómputo">
    <form onSubmit={onSubmit} className="space-y-4">
      <div className="grid grid-cols-2 gap-4">
        <VortexInput
          label="Número de Serie"
          required
          value={form.serialNumber}
          onChange={(val) => setForm({ ...form, serialNumber: val })}
        />
        <VortexInput
          label="Hostname / Red"
          value={form.hostname}
          onChange={(val) => setForm({ ...form, hostname: val })}
        />
      </div>
      <div className="grid grid-cols-2 gap-4">
        <VortexInput
          label="Marca"
          required
          value={form.brand}
          onChange={(val) => setForm({ ...form, brand: val })}
        />
        <VortexInput
          label="Modelo"
          required
          value={form.model}
          onChange={(val) => setForm({ ...form, model: val })}
        />
      </div>
      <div className="grid grid-cols-2 gap-4">
        <VortexInput
          label="Procesador"
          value={form.processor}
          onChange={(val) => setForm({ ...form, processor: val })}
        />
        <VortexInput
          label="Memoria RAM (GB)"
          type="number"
          min={4}
          max={512}
          required
          value={form.ramGb}
          onChange={(val) => setForm({ ...form, ramGb: parseInt(val) || 0 })}
        />
      </div>
      <div className="grid grid-cols-2 gap-4">
        <VortexInput
          label="Valor Comercial (MXN)"
          type="number"
          min={0}
          step="100"
          required
          value={form.commercialValue}
          onChange={(val) => setForm({ ...form, commercialValue: parseFloat(val) || 0 })}
        />
        <VortexSelect
          label="Tipo de Equipo"
          required
          value={form.computerTypeId}
          onChange={(val) => setForm({ ...form, computerTypeId: parseInt(val) || 0 })}
          options={computerTypes.map((ct) => ({ value: ct.id, label: ct.description }))}
        />
      </div>
      <div className="flex justify-end gap-2 pt-4">
        <VortexButton variant="secondary" type="button" onClick={onClose}>
          Cancelar
        </VortexButton>
        <VortexButton variant="primary" type="submit" loading={loading} disabled={loading}>
          Guardar Equipo
        </VortexButton>
      </div>
    </form>
  </VortexModal>
);

interface AccessoryModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateComputerAccessoryRequest;
  setForm: (form: CreateComputerAccessoryRequest) => void;
  onSubmit: (e: React.FormEvent) => void;
  loading: boolean;
}

export const AccessoryModal: React.FC<AccessoryModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
  loading,
}) => (
  <VortexModal isOpen={isOpen} onClose={onClose} title="Registrar Periférico o Accesorio">
    <form onSubmit={onSubmit} className="space-y-4">
      <VortexSelect
        label="Tipo de Accesorio"
        required
        value={form.accessoryType}
        onChange={(val) => setForm({ ...form, accessoryType: val })}
        options={[
          { value: 'MONITOR', label: 'Monitor FHD / 4K' },
          { value: 'DOCKING_STATION', label: 'Docking Station Thunderbolt' },
          { value: 'DIADEMA', label: 'Diadema Stereo Call Center' },
          { value: 'TECLADO_MOUSE', label: 'Combo Teclado & Mouse Inalámbrico' },
          { value: 'NOBREAK', label: 'No-Break / Regulador UPS' },
          { value: 'IMPRESORA_ETIQUETAS', label: 'Impresora Térmica de Etiquetas' },
        ]}
      />
      <div className="grid grid-cols-2 gap-4">
        <VortexInput
          label="Marca"
          required
          value={form.brand}
          onChange={(val) => setForm({ ...form, brand: val })}
        />
        <VortexInput
          label="Modelo"
          required
          value={form.model}
          onChange={(val) => setForm({ ...form, model: val })}
        />
      </div>
      <div className="grid grid-cols-2 gap-4">
        <VortexInput
          label="No. Serie"
          value={form.serialNumber}
          onChange={(val) => setForm({ ...form, serialNumber: val })}
        />
        <VortexInput
          label="Valor Comercial (MXN)"
          type="number"
          min={0}
          value={form.commercialValue}
          onChange={(val) => setForm({ ...form, commercialValue: parseFloat(val) || 0 })}
        />
      </div>
      <div className="flex justify-end gap-2 pt-4">
        <VortexButton variant="secondary" type="button" onClick={onClose}>
          Cancelar
        </VortexButton>
        <VortexButton variant="primary" type="submit" loading={loading} disabled={loading}>
          Guardar Accesorio
        </VortexButton>
      </div>
    </form>
  </VortexModal>
);

interface AssignModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: AssignComputerAssetRequest;
  setForm: (form: AssignComputerAssetRequest) => void;
  onSubmit: (e: React.FormEvent) => void;
  computers: ComputerAssetDto[];
  loading: boolean;
}

export const AssignModal: React.FC<AssignModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
  computers,
  loading,
}) => (
  <VortexModal isOpen={isOpen} onClose={onClose} title="Asignar Equipo de Cómputo a Colaborador">
    <form onSubmit={onSubmit} className="space-y-4">
      <div className="grid grid-cols-2 gap-4">
        <VortexInput
          label="ID Empleado"
          type="number"
          required
          value={form.workerId}
          onChange={(val) => setForm({ ...form, workerId: parseInt(val) || 0 })}
        />
        <VortexInput
          label="Nombre Completo del Colaborador"
          required
          value={form.workerName}
          onChange={(val) => setForm({ ...form, workerName: val })}
        />
      </div>
      <VortexSelect
        label="Equipo a Asignar"
        required
        value={form.computerAssetId}
        onChange={(val) => setForm({ ...form, computerAssetId: parseInt(val) || 0 })}
        options={computers
          .filter((c) => c.status !== 'ASIGNADO')
          .map((c) => ({
            value: c.id,
            label: `${c.serialNumber} - ${c.brand} ${c.model} (${c.hostname})`,
          }))}
      />
      <VortexInput
        label="Token de Firma Digital Auditoría (Opcional)"
        placeholder="VTX-RESP-TOKEN-..."
        value={form.signedResponsibilityToken || ''}
        onChange={(val) => setForm({ ...form, signedResponsibilityToken: val })}
      />
      <VortexTextarea
        label="Observaciones"
        rows={2}
        value={form.observations}
        onChange={(val) => setForm({ ...form, observations: val })}
      />
      <div className="flex justify-end gap-2 pt-4">
        <VortexButton variant="secondary" type="button" onClick={onClose}>
          Cancelar
        </VortexButton>
        <VortexButton variant="primary" type="submit" loading={loading} disabled={loading}>
          Confirmar Asignación
        </VortexButton>
      </div>
    </form>
  </VortexModal>
);

interface ReturnModalProps {
  isOpen: boolean;
  onClose: () => void;
  assignment: ComputerAssignmentDto | null;
  form: ReturnComputerAssetRequest;
  setForm: (form: ReturnComputerAssetRequest) => void;
  onSubmit: (e: React.FormEvent) => void;
  loading: boolean;
}

export const ReturnModal: React.FC<ReturnModalProps> = ({
  isOpen,
  onClose,
  assignment,
  form,
  setForm,
  onSubmit,
  loading,
}) => (
  <VortexModal isOpen={isOpen} onClose={onClose} title="Procesar Devolución y Resguardo de Equipo">
    <form onSubmit={onSubmit} className="space-y-4">
      <p className="text-xs text-[var(--vtx-textSecondary)]">
        Devolución de equipo para <strong>{assignment?.workerName}</strong> ({assignment?.assetSerialNumber}).
      </p>
      <VortexSelect
        label="Estatus del Activo Posterior a Devolución"
        value={form.assetStatusAfterReturn}
        onChange={(val) => setForm({ ...form, assetStatusAfterReturn: val })}
        options={[
          { value: 'DISPONIBLE', label: 'DISPONIBLE (Listo para reasignar)' },
          { value: 'EN_MANTENIMIENTO', label: 'EN_MANTENIMIENTO (Requiere limpieza/revisión)' },
          { value: 'OBSOLETO', label: 'OBSOLETO (Baja de inventario)' },
        ]}
      />
      <VortexTextarea
        label="Dictamen de Estado Físico y Accesorios"
        required
        rows={3}
        value={form.returnConditionNotes}
        onChange={(val) => setForm({ ...form, returnConditionNotes: val })}
      />
      <div className="flex justify-end gap-2 pt-4">
        <VortexButton variant="secondary" type="button" onClick={onClose}>
          Cancelar
        </VortexButton>
        <VortexButton variant="primary" type="submit" loading={loading} disabled={loading}>
          Completar Devolución
        </VortexButton>
      </div>
    </form>
  </VortexModal>
);
