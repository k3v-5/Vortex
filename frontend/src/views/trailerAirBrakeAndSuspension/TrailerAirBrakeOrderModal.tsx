import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { CreateTrailerBrakeOrderRequest } from '../../types/modular-engine';
import { Wrench } from 'lucide-react';

interface TrailerAirBrakeOrderModalProps {
  isOpen: boolean;
  onClose: () => void;
  orderForm: CreateTrailerBrakeOrderRequest;
  setOrderForm: React.Dispatch<React.SetStateAction<CreateTrailerBrakeOrderRequest>>;
  handleCreateOrder: (e: React.FormEvent) => Promise<void>;
  loading: boolean;
}

export function TrailerAirBrakeOrderModal({
  isOpen,
  onClose,
  orderForm,
  setOrderForm,
  handleCreateOrder,
  loading,
}: TrailerAirBrakeOrderModalProps) {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={
        <>
          <Wrench className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
          Nueva Orden de Mantenimiento de Remolque
        </>
      }
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={handleCreateOrder} className="space-y-4">
        <VortexInput
          label="No. Económico Remolque *"
          type="text"
          required
          placeholder="ej. REM-5301"
          value={orderForm.trailerNumber}
          onChange={(val) => setOrderForm({ ...orderForm, trailerNumber: val })}
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexSelect
            label="Tipo Remolque"
            value={orderForm.trailerType}
            onChange={(val) => setOrderForm({ ...orderForm, trailerType: val })}
            options={[
              { label: 'Caja Seca 53ft', value: 'CajaSeca53' },
              { label: 'Caja Refrigerada', value: 'Refrigerada53' },
              { label: 'Plataforma', value: 'Plataforma' },
              { label: 'Dolly Tipo H', value: 'DollyH' },
              { label: 'Dolly Tipo A', value: 'DollyA' },
            ]}
          />
          <VortexSelect
            label="Tipo Mtto"
            value={orderForm.maintenanceType}
            onChange={(val) => setOrderForm({ ...orderForm, maintenanceType: val })}
            options={[
              { label: 'Preventivo Programado', value: 'Preventivo' },
              { label: 'Correctivo Falla', value: 'Correctivo' },
              { label: 'Emergencia en Ruta', value: 'Emergencia' },
            ]}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Taller *"
            type="text"
            required
            value={orderForm.workshopName}
            onChange={(val) => setOrderForm({ ...orderForm, workshopName: val })}
          />
          <VortexInput
            label="Mecánico Asignado"
            type="text"
            value={orderForm.mechanicName}
            onChange={(val) => setOrderForm({ ...orderForm, mechanicName: val })}
          />
        </div>

        <VortexTextarea
          label={t('Observaciones')}
          rows={2}
          value={orderForm.observations ?? ''}
          onChange={(val) => setOrderForm({ ...orderForm, observations: val })}
          placeholder={t('Detalle de trabajos a realizar...')}
        />

        <div className="flex justify-end gap-2 pt-2">
          <VortexButton
            variant="ghost"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            type="submit"
            loading={loading} disabled={loading}
          >
            Crear Orden
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}
