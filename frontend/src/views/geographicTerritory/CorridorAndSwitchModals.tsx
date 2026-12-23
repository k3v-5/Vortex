import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import {
  RegisterCoordinatesRequest,
  CreateLogisticsCorridorRequest,
  LogisticsCorridorDto,
} from './types';
import { Shield } from 'lucide-react';

interface CoordinatesModalProps {
  isOpen: boolean;
  onClose: () => void;
  coordinatesForm: RegisterCoordinatesRequest;
  setCoordinatesForm: React.Dispatch<React.SetStateAction<RegisterCoordinatesRequest>>;
  onSubmit: (e: React.FormEvent) => void;
}

export const CoordinatesModal: React.FC<CoordinatesModalProps> = ({
  isOpen,
  onClose,
  coordinatesForm,
  setCoordinatesForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title="Registrar Coordenadas Geodésicas GPS"
      maxWidthClass="max-w-xl"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Tipo Entidad
            </label>
            <VortexSelect
              value={coordinatesForm.entityType}
              onChange={(val) => setCoordinatesForm({ ...coordinatesForm, entityType: String(val) })}
              options={[
                { value: 'PATIO', label: 'Patio de Maniobras' },
                { value: 'CLIENTE', label: 'Instalación Cliente' },
                { value: 'TERMINAL', label: 'Terminal Portuaria/Ferroviaria' },
                { value: 'TALLER', label: 'Taller Mecánico' },
                { value: 'CASETA', label: 'Caseta de Peaje' },
              ]}
            />
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Referencia / Identificador
            </label>
            <VortexInput
              value={coordinatesForm.entityReference}
              onChange={(val) => setCoordinatesForm({ ...coordinatesForm, entityReference: val })}
              placeholder="PATIO-APODACA-01"
            />
          </div>
        </div>
        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Latitud WGS84
            </label>
            <VortexInput
              type="number"
              step="any"
              value={String(coordinatesForm.latitude)}
              onChange={(val) => setCoordinatesForm({ ...coordinatesForm, latitude: parseFloat(val) || 0 })}
            />
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Longitud WGS84
            </label>
            <VortexInput
              type="number"
              step="any"
              value={String(coordinatesForm.longitude)}
              onChange={(val) => setCoordinatesForm({ ...coordinatesForm, longitude: parseFloat(val) || 0 })}
            />
          </div>
        </div>
        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Fuente de Geocodificación
            </label>
            <VortexInput
              value={coordinatesForm.geocodingSource}
              onChange={(val) => setCoordinatesForm({ ...coordinatesForm, geocodingSource: val })}
            />
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Radio de Precisión (metros)
            </label>
            <VortexInput
              type="number"
              value={String(coordinatesForm.accuracyRadiusMeters)}
              onChange={(val) => setCoordinatesForm({ ...coordinatesForm, accuracyRadiusMeters: parseInt(val) || 5 })}
            />
          </div>
        </div>
        <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="ghost" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Guardar Coordenadas
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface CorridorModalProps {
  isOpen: boolean;
  onClose: () => void;
  corridorForm: CreateLogisticsCorridorRequest;
  setCorridorForm: React.Dispatch<React.SetStateAction<CreateLogisticsCorridorRequest>>;
  onSubmit: (e: React.FormEvent) => void;
}

export const CorridorModal: React.FC<CorridorModalProps> = ({
  isOpen,
  onClose,
  corridorForm,
  setCorridorForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={t('Alta de Corredor Logístico Red SCT')}
      maxWidthClass="max-w-2xl"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Código Corredor
            </label>
            <VortexInput
              value={corridorForm.code}
              onChange={(val) => setCorridorForm({ ...corridorForm, code: val.toUpperCase() })}
              placeholder="CORR-MTY-NLD"
            />
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Nombre Corredor
            </label>
            <VortexInput
              value={corridorForm.name}
              onChange={(val) => setCorridorForm({ ...corridorForm, name: val })}
              placeholder={t('Corredor NAFTA Monterrey - Laredo')}
            />
          </div>
        </div>
        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Hub Origen
            </label>
            <VortexInput
              value={corridorForm.originHub}
              onChange={(val) => setCorridorForm({ ...corridorForm, originHub: val })}
            />
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Hub Destino
            </label>
            <VortexInput
              value={corridorForm.destinationHub}
              onChange={(val) => setCorridorForm({ ...corridorForm, destinationHub: val })}
            />
          </div>
        </div>
        <div className="grid grid-cols-3 gap-4">
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Clasif. SCT
            </label>
            <VortexSelect
              value={corridorForm.highwayClassification}
              onChange={(val) => setCorridorForm({ ...corridorForm, highwayClassification: String(val) })}
              options={[
                { value: 'ET', label: 'ET - Eje de Transporte' },
                { value: 'A', label: 'A - Carretera Primaria' },
                { value: 'B', label: 'B - Carretera Secundaria' },
                { value: 'C', label: 'C - Red Alimentadora' },
              ]}
            />
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Distancia (Km)
            </label>
            <VortexInput
              type="number"
              value={String(corridorForm.distanceKm)}
              onChange={(val) => setCorridorForm({ ...corridorForm, distanceKm: parseFloat(val) || 0 })}
            />
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Peaje Estimado (MXN)
            </label>
            <VortexInput
              type="number"
              value={String(corridorForm.estimatedTollCostMxn)}
              onChange={(val) => setCorridorForm({ ...corridorForm, estimatedTollCostMxn: parseFloat(val) || 0 })}
            />
          </div>
        </div>
        <div className="flex items-center gap-6 pt-2">
          <VortexCheckbox
            checked={corridorForm.allowsDoubleArticulatedFull}
            onChange={(checked) => setCorridorForm({ ...corridorForm, allowsDoubleArticulatedFull: checked })}
            label="Permite Doble Articulado (Full)"
          />
          <VortexCheckbox
            checked={corridorForm.isHazmatPermitted}
            onChange={(checked) => setCorridorForm({ ...corridorForm, isHazmatPermitted: checked })}
            label="Permite Material Peligroso (Hazmat)"
          />
        </div>
        <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="ghost" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Guardar Corredor
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface SwitchModalProps {
  isOpen: boolean;
  onClose: () => void;
  selectedCorridorToSwitch: LogisticsCorridorDto | null;
  switchReason: string;
  setSwitchReason: (val: string) => void;
  switchSupervisorNotes: string;
  setSwitchSupervisorNotes: (val: string) => void;
  onSubmit: (e: React.FormEvent) => void;
}

export const SwitchModal: React.FC<SwitchModalProps> = ({
  isOpen,
  onClose,
  selectedCorridorToSwitch,
  switchReason,
  setSwitchReason,
  switchSupervisorNotes,
  setSwitchSupervisorNotes,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={`Cambio / Switch de Corredor: ${selectedCorridorToSwitch?.name ?? ''}`}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="p-3 rounded-lg bg-[var(--vtx-bgSubtle)] text-xs text-[var(--vtx-textSecondary)] flex items-start gap-2">
          <Shield className="w-4 h-4 text-[var(--vtx-semanticWarnText)] mt-0.5 shrink-0" />
          <div>
            El cambio de corredor afecta costos de peaje y tiempos estimados de entrega. Requiere justificación operativa y visto bueno de supervisión de tráfico.
          </div>
        </div>
        <div>
          <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
            Motivo Operativo del Cambio
          </label>
          <VortexTextarea
            rows={3}
            value={switchReason}
            onChange={(val) => setSwitchReason(val)}
          />
        </div>
        <div>
          <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
            Notas de Autorización de Supervisión
          </label>
          <VortexInput
            value={switchSupervisorNotes}
            onChange={(val) => setSwitchSupervisorNotes(val)}
          />
        </div>
        <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="ghost" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Autorizar Switch
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
