import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import {
  CreateDriverTripSettlementDto,
  AddRouteLegPaymentDto,
  AddPerceptionDto,
  AddDeductionDto,
} from '../../types/modular-engine';

interface CreateSettlementModalProps {
  isOpen: boolean;
  onClose: () => void;
  newSettlement: CreateDriverTripSettlementDto;
  setNewSettlement: React.Dispatch<React.SetStateAction<CreateDriverTripSettlementDto>>;
  onSubmit: (e: React.FormEvent) => Promise<void>;
}

export const CreateSettlementModal: React.FC<CreateSettlementModalProps> = ({
  isOpen,
  onClose,
  newSettlement,
  setNewSettlement,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title="Nueva Liquidación de Operador"
      maxWidthClass="max-w-xl"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-sm">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Nombre Operador: *"
            required
            value={newSettlement.operatorName}
            onChange={(val) => setNewSettlement({ ...newSettlement, operatorName: val })}
          />
          <VortexInput
            label="RFC Operador: *"
            className="font-mono uppercase"
            required
            value={newSettlement.operatorRfc}
            onChange={(val) => setNewSettlement({ ...newSettlement, operatorRfc: val })}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexSelect
            label="Modalidad de Destajo:"
            value={newSettlement.settlementType}
            onChange={(val) => setNewSettlement({ ...newSettlement, settlementType: val })}
            options={[
              { value: 'COMISION_FLETE', label: 'Comisión sobre Flete (15%)' },
              { value: 'KILOMETRAJE_DESTADO', label: 'Cuotas por Kilómetro Cargado/Vacío' }
            ]}
          />
          <VortexSelect
            label="Método de Dispersión:"
            value={newSettlement.paymentMethod}
            onChange={(val) => setNewSettlement({ ...newSettlement, paymentMethod: val })}
            options={[
              { value: 'SPEI', label: 'SPEI Interbancario' },
              { value: 'TARJETA_MONEDERO', label: 'Monedero Electrónico' }
            ]}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Odómetro Inicial (km): *"
            type="number"
            className="font-mono"
            required
            value={String(newSettlement.initialOdometerKm)}
            onChange={(val) => setNewSettlement({ ...newSettlement, initialOdometerKm: Number(val) })}
          />
          <VortexInput
            label="Odómetro Final (km): *"
            type="number"
            className="font-mono"
            required
            value={String(newSettlement.finalOdometerKm)}
            onChange={(val) => setNewSettlement({ ...newSettlement, finalOdometerKm: Number(val) })}
          />
        </div>

        <VortexInput
          label="Cuenta CLABE: *"
          className="font-mono"
          required
          value={newSettlement.bankAccountOrClabe}
          onChange={(val) => setNewSettlement({ ...newSettlement, bankAccountOrClabe: val })}
        />

        <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Guardar Liquidación
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface AddRouteLegModalProps {
  isOpen: boolean;
  onClose: () => void;
  newRouteLeg: AddRouteLegPaymentDto;
  setNewRouteLeg: React.Dispatch<React.SetStateAction<AddRouteLegPaymentDto>>;
  onSubmit: (e: React.FormEvent) => Promise<void>;
}

export const AddRouteLegModal: React.FC<AddRouteLegModalProps> = ({
  isOpen,
  onClose,
  newRouteLeg,
  setNewRouteLeg,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={t('Agregar Tramo de Ruta')}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-sm">
        <VortexInput
          label="Folio Orden Asignación: *"
          required
          value={newRouteLeg.assignmentOrderFolio}
          onChange={(val) => setNewRouteLeg({ ...newRouteLeg, assignmentOrderFolio: val })}
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Origen: *"
            required
            value={newRouteLeg.routeOrigin}
            onChange={(val) => setNewRouteLeg({ ...newRouteLeg, routeOrigin: val })}
          />
          <VortexInput
            label="Destino: *"
            required
            value={newRouteLeg.routeDestination}
            onChange={(val) => setNewRouteLeg({ ...newRouteLeg, routeDestination: val })}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Distancia (km): *"
            type="number"
            className="font-mono"
            required
            value={String(newRouteLeg.distanceKm)}
            onChange={(val) => setNewRouteLeg({ ...newRouteLeg, distanceKm: Number(val) })}
          />
          <VortexInput
            label="Flete Facturado ($): *"
            type="number"
            className="font-mono"
            required
            value={String(newRouteLeg.freightBilledAmount)}
            onChange={(val) => setNewRouteLeg({ ...newRouteLeg, freightBilledAmount: Number(val) })}
          />
        </div>

        <VortexCheckbox
          label="Tramo Cargado (desmarcar para tramo vacío)"
          checked={newRouteLeg.isLoadedLeg}
          onChange={(checked) => setNewRouteLeg({ ...newRouteLeg, isLoadedLeg: checked })}
        />

        <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Agregar Tramo
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface AddPerceptionModalProps {
  isOpen: boolean;
  onClose: () => void;
  newPerception: AddPerceptionDto;
  setNewPerception: React.Dispatch<React.SetStateAction<AddPerceptionDto>>;
  onSubmit: (e: React.FormEvent) => Promise<void>;
}

export const AddPerceptionModal: React.FC<AddPerceptionModalProps> = ({
  isOpen,
  onClose,
  newPerception,
  setNewPerception,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={t('Agregar Percepción')}
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-sm">
        <VortexSelect
          label="Tipo de Percepción:"
          value={newPerception.perceptionType}
          onChange={(val) => setNewPerception({ ...newPerception, perceptionType: val })}
          options={[
            { value: 'COMISION_FLETE', label: 'Comisión sobre Flete' },
            { value: 'KM_VACIO', label: 'Kilómetros en Vacío' },
            { value: 'BONO_MANIOBRA', label: 'Bono Maniobra / Carga y Descarga' },
            { value: 'BONO_PUNTUALIDAD', label: 'Bono de Puntualidad' },
            { value: 'SUELDO_BASE_GARANTIZADO', label: 'Sueldo Base Garantizado (LFT Art. 257)' }
          ]}
        />

        <VortexInput
          label="Descripción: *"
          required
          value={newPerception.description}
          onChange={(val) => setNewPerception({ ...newPerception, description: val })}
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Cantidad: *"
            type="number"
            step="0.01"
            className="font-mono"
            required
            value={String(newPerception.quantity)}
            onChange={(val) => setNewPerception({ ...newPerception, quantity: Number(val) })}
          />
          <VortexInput
            label="Tarifa / Importe Unitario ($): *"
            type="number"
            step="0.01"
            className="font-mono"
            required
            value={String(newPerception.unitRate)}
            onChange={(val) => setNewPerception({ ...newPerception, unitRate: Number(val) })}
          />
        </div>

        <VortexInput
          label="Clave SAT Percepción Nómina: *"
          className="font-mono"
          required
          value={newPerception.satPerceptionCode}
          onChange={(val) => setNewPerception({ ...newPerception, satPerceptionCode: val })}
        />

        <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Guardar Percepción
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface AddDeductionModalProps {
  isOpen: boolean;
  onClose: () => void;
  newDeduction: AddDeductionDto;
  setNewDeduction: React.Dispatch<React.SetStateAction<AddDeductionDto>>;
  onSubmit: (e: React.FormEvent) => Promise<void>;
}

export const AddDeductionModal: React.FC<AddDeductionModalProps> = ({
  isOpen,
  onClose,
  newDeduction,
  setNewDeduction,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={t('Agregar Deducción')}
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-sm">
        <VortexSelect
          label="Tipo de Deducción:"
          value={newDeduction.deductionType}
          onChange={(val) => setNewDeduction({ ...newDeduction, deductionType: val })}
          options={[
            { value: 'AMORTIZACION_ANTICIPO', label: 'Amortización Anticipo de Viáticos' },
            { value: 'DIESEL_THERMO_EXCESO', label: 'Exceso de Diésel Thermo' },
            { value: 'INFRACCION_VIAL', label: 'Infracción / Multa Vial' },
            { value: 'DANO_MERCANCIA', label: 'Dédalo / Daño a Mercancía' },
            { value: 'PRESTAMO_PERSONAL', label: 'Descuento Préstamo Personal' }
          ]}
        />

        <VortexInput
          label="Descripción: *"
          required
          value={newDeduction.description}
          onChange={(val) => setNewDeduction({ ...newDeduction, description: val })}
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Monto ($): *"
            type="number"
            step="0.01"
            className="font-mono"
            required
            value={String(newDeduction.amount)}
            onChange={(val) => setNewDeduction({ ...newDeduction, amount: Number(val) })}
          />
          <VortexInput
            label="Folio Referencia:"
            className="font-mono"
            value={newDeduction.sourceReferenceFolio || ''}
            onChange={(val) => setNewDeduction({ ...newDeduction, sourceReferenceFolio: val })}
          />
        </div>

        <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="danger" type="submit">
            Guardar Deducción
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
