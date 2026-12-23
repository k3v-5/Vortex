import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { AddLocationStopDto } from '../../types/modular-engine';

interface AddStopModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: AddLocationStopDto;
  setForm: React.Dispatch<React.SetStateAction<AddLocationStopDto>>;
  onSubmit: () => void;
}

export const AddStopModal = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}: AddStopModalProps) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title="Registrar Parada / Ubicación SAT"
      maxWidthClass="max-w-lg"
      footer={
        <div className="flex justify-end gap-2">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton onClick={onSubmit}>
            Registrar Parada
          </VortexButton>
        </div>
      }
    >
      <div className="space-y-3 text-xs">
        <div className="grid grid-cols-3 gap-3">
          <VortexSelect
            label="Tipo de Parada"
            value={form.locationType}
            onChange={(val) => setForm({ ...form, locationType: val })}
            options={[
              { value: 'Origen', label: 'Origen' },
              { value: 'Destino', label: 'Destino' },
              { value: 'Paso', label: 'Intermedia / Paso' },
            ]}
          />
          <VortexInput
            label="ID Ubicación SAT"
            required
            placeholder="OR000001 / DE000001"
            value={form.locationIdSat}
            onChange={(val) => setForm({ ...form, locationIdSat: val.toUpperCase() })}
          />
          <VortexInput
            label="Distancia Recorrida (Km)"
            type="number"
            required
            value={String(form.distanceCoveredKm)}
            onChange={(val) => setForm({ ...form, distanceCoveredKm: Number(val) })}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Nombre Remitente / Destinatario"
            required
            placeholder="Razón Social o Nombre"
            value={form.senderReceiverName}
            onChange={(val) => setForm({ ...form, senderReceiverName: val })}
          />
          <VortexInput
            label="RFC Remitente / Destinatario"
            required
            placeholder="RFC 12 o 13 caracteres"
            value={form.senderReceiverRfc}
            onChange={(val) => setForm({ ...form, senderReceiverRfc: val.toUpperCase() })}
          />
        </div>

        <VortexInput
          label="Fecha / Hora Estimada (Salida / Llegada)"
          type="datetime-local"
          required
          value={form.estimatedDepartureArrivalUtc ? form.estimatedDepartureArrivalUtc.substring(0, 16) : ''}
          onChange={(val) => setForm({ ...form, estimatedDepartureArrivalUtc: new Date(val).toISOString() })}
        />

        <div className="grid grid-cols-3 gap-3">
          <div className="col-span-2">
            <VortexInput
              label="Calle / Dirección"
              required
              placeholder="Av. Industrial / Carretera"
              value={form.streetAddress}
              onChange={(val) => setForm({ ...form, streetAddress: val })}
            />
          </div>
          <VortexInput
            label="No. Exterior"
            placeholder="1234 / SN"
            value={form.exteriorNumber}
            onChange={(val) => setForm({ ...form, exteriorNumber: val })}
          />
        </div>

        <div className="grid grid-cols-4 gap-3">
          <div className="col-span-2">
            <VortexInput
              label="Colonia"
              placeholder={t('Colonia o Parque Industrial')}
              value={form.neighborhoodColonia}
              onChange={(val) => setForm({ ...form, neighborhoodColonia: val })}
            />
          </div>
          <VortexInput
            label="C.P."
            required
            placeholder="64000"
            value={form.postalCode}
            onChange={(val) => setForm({ ...form, postalCode: val })}
          />
          <VortexInput
            label="Estado SAT"
            required
            placeholder="NLE"
            value={form.stateCodeSat}
            onChange={(val) => setForm({ ...form, stateCodeSat: val.toUpperCase() })}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Municipio / Ciudad"
            required
            placeholder="Monterrey / Apodaca"
            value={form.municipalityCity}
            onChange={(val) => setForm({ ...form, municipalityCity: val })}
          />
          <VortexInput
            label="País SAT"
            required
            placeholder="MEX"
            value={form.countryCodeSat}
            onChange={(val) => setForm({ ...form, countryCodeSat: val.toUpperCase() })}
          />
        </div>
      </div>
    </VortexModal>
  );
};
