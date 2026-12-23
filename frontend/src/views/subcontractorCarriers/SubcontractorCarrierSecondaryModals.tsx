import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import {
  SubcontractorCarrierDto,
  SubcontractorTripAgreementDto,
  AssignSubcontractorVehicleRequest,
  ReconcileTripInvoiceRequest,
} from '../../types/modular-engine';
import { formatCurrency } from './types';

interface VehicleModalProps {
  isOpen: boolean;
  onClose: () => void;
  carriers: SubcontractorCarrierDto[];
  form: AssignSubcontractorVehicleRequest;
  setForm: React.Dispatch<React.SetStateAction<AssignSubcontractorVehicleRequest>>;
  onSubmit: (e: React.FormEvent) => void;
}

export const VehicleModal: React.FC<VehicleModalProps> = ({
  isOpen,
  onClose,
  carriers,
  form,
  setForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Asignar Unidad y Operador Permisionario</>}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-xs">
        <VortexSelect
          label="Permisionario"
          value={form.subcontractorCarrierId}
          onChange={(val) =>
            setForm((prev) => ({ ...prev, subcontractorCarrierId: Number(val) }))
          }
          options={[
            { value: 0, label: 'Seleccione un permisionario...' },
            ...carriers.map((c) => ({
              value: c.id,
              label: `${c.code} - ${c.legalName}`,
            })),
          ]}
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label={t('No. Económico Unidad')}
            required
            value={form.unitEconomicNumber}
            onChange={(val) =>
              setForm((prev) => ({ ...prev, unitEconomicNumber: val.toUpperCase() }))
            }
            placeholder="ECO-P01"
          />
          <VortexInput
            label="Placas Federales"
            required
            value={form.unitPlate}
            onChange={(val) =>
              setForm((prev) => ({ ...prev, unitPlate: val.toUpperCase() }))
            }
            placeholder="78-AA-1A"
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Aseguradora"
            required
            value={form.insuranceCompany}
            onChange={(val) =>
              setForm((prev) => ({ ...prev, insuranceCompany: val }))
            }
            placeholder="Qualitas Seguros"
          />
          <VortexInput
            label="Póliza de Seguro"
            required
            value={form.insurancePolicyNumber}
            onChange={(val) =>
              setForm((prev) => ({ ...prev, insurancePolicyNumber: val }))
            }
            placeholder="POL-884910"
          />
        </div>

        <VortexInput
          label="Fecha Vencimiento Póliza Seguro"
          type="date"
          required
          value={form.insuranceExpirationUtc}
          onChange={(val) =>
            setForm((prev) => ({ ...prev, insuranceExpirationUtc: val }))
          }
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label={t('Nombre Operador')}
            required
            value={form.operatorFullName}
            onChange={(val) =>
              setForm((prev) => ({ ...prev, operatorFullName: val }))
            }
            placeholder="Juan Pérez"
          />
          <VortexInput
            label="Licencia Federal SCT"
            required
            value={form.operatorLicenseNumber}
            onChange={(val) =>
              setForm((prev) => ({ ...prev, operatorLicenseNumber: val.toUpperCase() }))
            }
            placeholder="LIC-FED-998811"
          />
        </div>

        <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="primary">
            
            {t('Confirmar Asignación')}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface ReconcileModalProps {
  isOpen: boolean;
  onClose: () => void;
  reconcilingAgreement: SubcontractorTripAgreementDto | null;
  form: ReconcileTripInvoiceRequest;
  setForm: React.Dispatch<React.SetStateAction<ReconcileTripInvoiceRequest>>;
  onSubmit: (e: React.FormEvent) => void;
}

export const ReconcileModal: React.FC<ReconcileModalProps> = ({
  isOpen,
  onClose,
  reconcilingAgreement,
  form,
  setForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen || !reconcilingAgreement) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Conciliar Factura SAT Permisionario</>}
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-xs">
        <div className="bg-[var(--vtx-bgSurface)] p-3 rounded-xl border border-[var(--vtx-borderDefault)]">
          <div className="font-semibold text-[var(--vtx-semanticCryoText)]">
            Convenio: {reconcilingAgreement.orderFolio}
          </div>
          <div className="text-[var(--vtx-textSecondary)] mt-1">
            Permisionario: {reconcilingAgreement.carrierName}
          </div>
          <div className="font-bold text-[var(--vtx-textPrimary)] mt-1">
            Monto Convenido: {formatCurrency(reconcilingAgreement.totalAgreedAmount)}
          </div>
        </div>

        <VortexInput
          label="UUID SAT del Comprobante Fiscal (36 caracteres)"
          required
          maxLength={36}
          value={form.providerInvoiceUuid}
          onChange={(val) =>
            setForm((prev) => ({ ...prev, providerInvoiceUuid: val.toUpperCase() }))
          }
          placeholder="A1B2C3D4-E5F6-7A8B-9C0D-1E2F3A4B5C6D"
        />

        <VortexInput
          label="Importe de la Factura de Proveedor ($)"
          type="number"
          step="0.01"
          required
          value={String(form.providerInvoiceAmount)}
          onChange={(val) =>
            setForm((prev) => ({ ...prev, providerInvoiceAmount: parseFloat(val) || 0 }))
          }
        />

        <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="primary">
            Validar & Conciliar
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
