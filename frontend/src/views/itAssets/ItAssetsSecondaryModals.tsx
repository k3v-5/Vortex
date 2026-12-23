import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
} from '../../components/vortex';
import {
  InstallVehicleTechAccessoryRequest,
  CreateAssetInvoiceRecordRequest,
  RegisterVaultFileRequest,
} from '../../types/modular-engine';

interface TokenModalProps {
  isOpen: boolean;
  onClose: () => void;
  workerId: number;
  setWorkerId: (val: number) => void;
  purpose: string;
  setPurpose: (val: string) => void;
  onSubmit: (e: React.FormEvent) => void;
  loading: boolean;
}

export const TokenModal: React.FC<TokenModalProps> = ({
  isOpen,
  onClose,
  workerId,
  setWorkerId,
  purpose,
  setPurpose,
  onSubmit,
  loading,
}) => (
  <VortexModal isOpen={isOpen} onClose={onClose} title="Emitir Token Criptográfico de Autorización (HMAC)">
    <form onSubmit={onSubmit} className="space-y-4">
      <VortexInput
        label="ID Empleado Solicitante"
        type="number"
        required
        value={workerId}
        onChange={(val) => setWorkerId(parseInt(val) || 0)}
      />
      <VortexInput
        label="Propósito / Trámite de Autorización"
        required
        value={purpose}
        onChange={(val) => setPurpose(val)}
      />
      <div className="flex justify-end gap-2 pt-4">
        <VortexButton variant="secondary" type="button" onClick={onClose}>
          Cancelar
        </VortexButton>
        <VortexButton variant="primary" type="submit" loading={loading} disabled={loading}>
          Emitir Token
        </VortexButton>
      </div>
    </form>
  </VortexModal>
);

interface VehicleTechModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: InstallVehicleTechAccessoryRequest;
  setForm: (form: InstallVehicleTechAccessoryRequest) => void;
  onSubmit: (e: React.FormEvent) => void;
  loading: boolean;
}

export const VehicleTechModal: React.FC<VehicleTechModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
  loading,
}) => (
  <VortexModal isOpen={isOpen} onClose={onClose} title="Instalar Sensor / Dispositivo Telemático en Unidad">
    <form onSubmit={onSubmit} className="space-y-4">
      <div className="grid grid-cols-2 gap-4">
        <VortexInput
          label="ID Unidad"
          type="number"
          required
          value={form.unitId}
          onChange={(val) => setForm({ ...form, unitId: parseInt(val) || 0 })}
        />
        <VortexInput
          label="No. Económico Unidad"
          required
          value={form.unitCode}
          onChange={(val) => setForm({ ...form, unitCode: val })}
        />
      </div>
      <VortexSelect
        label="Tipo de Dispositivo Telemático"
        required
        value={form.accessoryType}
        onChange={(val) => setForm({ ...form, accessoryType: val })}
        options={[
          { value: 'GPS_TRACKER', label: 'GPS Tracker 4G / LTE Satelital' },
          { value: 'DASHCAM_DOBLE_LENTE', label: 'Dashcam Dual con IA y Detección de Fatiga' },
          { value: 'SENSOR_TEMPERATURA_THERMOKING', label: 'Sensor de Temperatura ThermoKing BLE' },
          { value: 'BLOQUEADOR_MOTOR_RELE', label: 'Relé de Corte de Ignición / Paro de Motor' },
          { value: 'SENSOR_ENGANCHE_QUINTA_RUEDA', label: 'Sensor Magnético de Quinta Rueda' },
        ]}
      />
      <div className="grid grid-cols-2 gap-4">
        <VortexInput
          label="Número de Serie"
          required
          value={form.serialNumber}
          onChange={(val) => setForm({ ...form, serialNumber: val })}
        />
        <VortexInput
          label="IMEI o Dirección MAC"
          required
          value={form.imeiOrMacAddress}
          onChange={(val) => setForm({ ...form, imeiOrMacAddress: val })}
        />
      </div>
      <div className="flex justify-end gap-2 pt-4">
        <VortexButton variant="secondary" type="button" onClick={onClose}>
          Cancelar
        </VortexButton>
        <VortexButton variant="primary" type="submit" loading={loading} disabled={loading}>
          Instalar Dispositivo
        </VortexButton>
      </div>
    </form>
  </VortexModal>
);

interface InvoiceModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateAssetInvoiceRecordRequest;
  setForm: (form: CreateAssetInvoiceRecordRequest) => void;
  onSubmit: (e: React.FormEvent) => void;
  loading: boolean;
}

export const InvoiceModal: React.FC<InvoiceModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
  loading,
}) => (
  <VortexModal isOpen={isOpen} onClose={onClose} title="Registrar Factura / Póliza de Compra de Activo">
    <form onSubmit={onSubmit} className="space-y-4">
      <div className="grid grid-cols-2 gap-4">
        <VortexInput
          label="Folio Factura"
          required
          value={form.invoiceFolio}
          onChange={(val) => setForm({ ...form, invoiceFolio: val })}
        />
        <VortexInput
          label="UUID SAT CFDI"
          placeholder="UUID 36 caracteres"
          value={form.satCfdiUuid}
          onChange={(val) => setForm({ ...form, satCfdiUuid: val })}
        />
      </div>
      <div className="grid grid-cols-2 gap-4">
        <VortexInput
          label="RFC Proveedor"
          required
          value={form.vendorRfc}
          onChange={(val) => setForm({ ...form, vendorRfc: val })}
        />
        <VortexInput
          label="Razón Social Proveedor"
          required
          value={form.vendorName}
          onChange={(val) => setForm({ ...form, vendorName: val })}
        />
      </div>
      <div className="grid grid-cols-2 gap-4">
        <VortexInput
          label="Monto Total MXN"
          type="number"
          min={0}
          step="0.01"
          required
          value={form.totalAmountMxn}
          onChange={(val) => setForm({ ...form, totalAmountMxn: parseFloat(val) || 0 })}
        />
        <VortexInput
          label="Años de Depreciación"
          type="number"
          min={1}
          max={10}
          value={form.depreciationYears}
          onChange={(val) => setForm({ ...form, depreciationYears: parseInt(val) || 0 })}
        />
      </div>
      <div className="flex justify-end gap-2 pt-4">
        <VortexButton variant="secondary" type="button" onClick={onClose}>
          Cancelar
        </VortexButton>
        <VortexButton variant="primary" type="submit" loading={loading} disabled={loading}>
          Guardar Factura
        </VortexButton>
      </div>
    </form>
  </VortexModal>
);

interface VaultModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: RegisterVaultFileRequest;
  setForm: (form: RegisterVaultFileRequest) => void;
  onSubmit: (e: React.FormEvent) => void;
  loading: boolean;
}

export const VaultModal: React.FC<VaultModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
  loading,
}) => (
  <VortexModal isOpen={isOpen} onClose={onClose} title="Registrar Archivo Digital en Bóveda">
    <form onSubmit={onSubmit} className="space-y-4">
      <VortexInput
        label="Nombre Original de Archivo"
        required
        placeholder="responsiva_firmada_carlos_mendez.pdf"
        value={form.originalFileName}
        onChange={(val) => setForm({ ...form, originalFileName: val })}
      />
      <div className="grid grid-cols-2 gap-4">
        <VortexSelect
          label="Propósito / Categoría"
          required
          value={form.documentPurpose}
          onChange={(val) => setForm({ ...form, documentPurpose: val })}
          options={[
            { value: 'RESPONSIVA_FIRMADA', label: 'Responsiva Firmada' },
            { value: 'FACTURA_COMPRA', label: 'Factura de Compra / Póliza' },
            { value: 'POLIZA_GARANTIA', label: 'Póliza de Garantía de Fábrica' },
            { value: 'DICTAMEN_DEVOLUCION', label: 'Dictamen de Devolución' },
          ]}
        />
        <VortexInput
          label="Extensión"
          value={form.fileExtension}
          onChange={(val) => setForm({ ...form, fileExtension: val })}
        />
      </div>
      <VortexInput
        label="Checksum Criptográfico Control (64 caracteres)"
        required
        maxLength={64}
        placeholder="e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855"
        value={form.sha256Checksum}
        onChange={(val) => setForm({ ...form, sha256Checksum: val })}
      />
      <div className="flex justify-end gap-2 pt-4">
        <VortexButton variant="secondary" type="button" onClick={onClose}>
          Cancelar
        </VortexButton>
        <VortexButton variant="primary" type="submit" loading={loading} disabled={loading}>
          Guardar en Bóveda
        </VortexButton>
      </div>
    </form>
  </VortexModal>
);
