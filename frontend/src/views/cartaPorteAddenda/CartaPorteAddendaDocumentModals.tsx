import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import {
  CreateCartaPorteDocumentDto,
  CartaPorteCfdiType,
  AddCargoItemDto,
} from '../../types/modular-engine';

interface CreateDocumentModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateCartaPorteDocumentDto;
  setForm: React.Dispatch<React.SetStateAction<CreateCartaPorteDocumentDto>>;
  onSubmit: () => void;
}

export const CreateDocumentModal = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}: CreateDocumentModalProps) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title="Nueva Carta Porte SAT 3.1"
      maxWidthClass="max-w-xl"
      footer={
        <div className="flex justify-end gap-2">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton onClick={onSubmit}>
            Guardar Borrador
          </VortexButton>
        </div>
      }
    >
      <div className="space-y-3 text-xs">
        <div className="grid grid-cols-3 gap-3">
          <VortexInput
            label={t('Serie')}
            required
            value={form.series}
            onChange={(val) => setForm({ ...form, series: val })}
          />
          <VortexInput
            label={t('Folio')}
            required
            value={form.folio}
            onChange={(val) => setForm({ ...form, folio: val })}
          />
          <VortexSelect
            label="Tipo CFDI"
            value={form.cfdiType}
            onChange={(val) => setForm({ ...form, cfdiType: val as CartaPorteCfdiType })}
            options={[
              { value: 'Ingreso', label: 'Ingreso' },
              { value: 'Traslado', label: 'Traslado' },
            ]}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Cliente / Remitente"
            required
            value={form.customerBusinessName}
            onChange={(val) => setForm({ ...form, customerBusinessName: val })}
          />
          <VortexInput
            label={t('RFC Cliente')}
            required
            value={form.customerRfc}
            onChange={(val) => setForm({ ...form, customerRfc: val.toUpperCase() })}
          />
        </div>

        <div className="grid grid-cols-3 gap-3">
          <VortexInput
            label={t('Placas Tractor')}
            required
            value={form.vehicleLicensePlate}
            onChange={(val) => setForm({ ...form, vehicleLicensePlate: val.toUpperCase() })}
          />
          <VortexInput
            label="Placas Remolque"
            value={form.trailerLicensePlate}
            onChange={(val) => setForm({ ...form, trailerLicensePlate: val.toUpperCase() })}
          />
          <VortexInput
            label="Configuración SCT"
            value={form.vehicleConfigurationCode}
            onChange={(val) => setForm({ ...form, vehicleConfigurationCode: val })}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label={t('Operador')}
            required
            value={form.driverFullName}
            onChange={(val) => setForm({ ...form, driverFullName: val })}
          />
          <VortexInput
            label="RFC Operador"
            required
            value={form.driverRfc}
            onChange={(val) => setForm({ ...form, driverRfc: val.toUpperCase() })}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Distancia Recorrida (Km)"
            type="number"
            value={String(form.totalDistanceCoveredKm)}
            onChange={(val) => setForm({ ...form, totalDistanceCoveredKm: Number(val) })}
          />
          <VortexInput
            label="Flete Bruto Facturado ($)"
            type="number"
            value={String(form.totalFreightAmount)}
            onChange={(val) => setForm({ ...form, totalFreightAmount: Number(val) })}
          />
        </div>
      </div>
    </VortexModal>
  );
};

interface AddCargoModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: AddCargoItemDto;
  setForm: React.Dispatch<React.SetStateAction<AddCargoItemDto>>;
  onSubmit: () => void;
}

export const AddCargoModal = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}: AddCargoModalProps) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={t('Agregar Mercancía al Embarque')}
      maxWidthClass="max-w-lg"
      footer={
        <div className="flex justify-end gap-2">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton onClick={onSubmit}>
            
            {t('Guardar Partida')}
          </VortexButton>
        </div>
      }
    >
      <div className="space-y-3 text-xs">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Clave Prod/Serv SAT (8 dígitos)"
            required
            maxLength={8}
            value={form.satProductServiceCode}
            onChange={(val) => setForm({ ...form, satProductServiceCode: val })}
          />
          <VortexInput
            label="Clave STCC (Opcional)"
            value={form.stccCode || ''}
            onChange={(val) => setForm({ ...form, stccCode: val })}
          />
        </div>

        <VortexInput
          label="Descripción de la Mercancía"
          required
          value={form.description}
          onChange={(val) => setForm({ ...form, description: val })}
        />

        <div className="grid grid-cols-3 gap-3">
          <VortexInput
            label={t('Cantidad')}
            type="number"
            required
            value={String(form.quantity)}
            onChange={(val) => setForm({ ...form, quantity: Number(val) })}
          />
          <VortexInput
            label={t('Unidad SAT')}
            required
            value={form.satUnitCode}
            onChange={(val) => setForm({ ...form, satUnitCode: val.toUpperCase() })}
          />
          <VortexInput
            label="Peso en Kg"
            type="number"
            required
            value={String(form.weightInKg)}
            onChange={(val) => setForm({ ...form, weightInKg: Number(val) })}
          />
        </div>

        <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderStrong)] space-y-2">
          <VortexCheckbox
            checked={form.isHazardousMaterial}
            onChange={(checked) => setForm({ ...form, isHazardousMaterial: checked })}
            label="¿Es Material Peligroso / HazMat (NOM-002-SCT)?"
          />

          {form.isHazardousMaterial && (
            <div className="grid grid-cols-2 gap-3 pt-2">
              <VortexInput
                label="Clave ONU (4 dígitos)"
                required
                placeholder={t('Ej. 1203')}
                value={form.hazardousMaterialKey || ''}
                onChange={(val) => setForm({ ...form, hazardousMaterialKey: val })}
              />
              <VortexInput
                label="Tipo Embalaje SAT"
                required
                placeholder={t('Ej. 1A1, 4H2')}
                value={form.packagingTypeKey || ''}
                onChange={(val) => setForm({ ...form, packagingTypeKey: val })}
              />
            </div>
          )}
        </div>
      </div>
    </VortexModal>
  );
};
