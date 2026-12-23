import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  CreateTollBoothRequest,
  RegisterVehicleTollTagRequest,
} from '../../types/modular-engine';

interface TollAndManeuverBoothAndTagModalsProps {
  showBoothModal: boolean;
  setShowBoothModal: (show: boolean) => void;
  boothForm: CreateTollBoothRequest;
  setBoothForm: React.Dispatch<React.SetStateAction<CreateTollBoothRequest>>;
  handleCreateBooth: (e: React.FormEvent) => Promise<void>;

  showTagModal: boolean;
  setShowTagModal: (show: boolean) => void;
  tagForm: RegisterVehicleTollTagRequest;
  setTagForm: React.Dispatch<React.SetStateAction<RegisterVehicleTollTagRequest>>;
  handleRegisterTag: (e: React.FormEvent) => Promise<void>;
}

export const TollAndManeuverBoothAndTagModals: React.FC<TollAndManeuverBoothAndTagModalsProps> = ({
  showBoothModal,
  setShowBoothModal,
  boothForm,
  setBoothForm,
  handleCreateBooth,
  showTagModal,
  setShowTagModal,
  tagForm,
  setTagForm,
  handleRegisterTag,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showBoothModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowBoothModal(false)}
          title="Registrar Caseta de Autopista"
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={handleCreateBooth} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Clave Caseta"
                required
                value={boothForm.boothCode}
                onChange={(val) => setBoothForm({ ...boothForm, boothCode: val })}
                placeholder="ej. CAS-MEX-057-01"
              />
              <VortexInput
                label="Nombre Caseta"
                required
                value={boothForm.boothName}
                onChange={(val) => setBoothForm({ ...boothForm, boothName: val })}
                placeholder="ej. Palmillas Querétaro"
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Autopista / Ruta"
                required
                value={boothForm.highwayRoute}
                onChange={(val) => setBoothForm({ ...boothForm, highwayRoute: val })}
              />
              <VortexInput
                label="Concesionaria"
                required
                value={boothForm.concessionaireName}
                onChange={(val) => setBoothForm({ ...boothForm, concessionaireName: val })}
              />
            </div>

            <div className="grid grid-cols-3 gap-4">
              <VortexInput
                label="Kilómetro Marcador"
                type="number"
                step="0.1"
                value={boothForm.kilometerMarker.toString()}
                onChange={(val) =>
                  setBoothForm({ ...boothForm, kilometerMarker: parseFloat(val) || 0 })
                }
              />
              <VortexInput
                label="Latitud"
                type="number"
                step="0.0001"
                value={boothForm.latitude.toString()}
                onChange={(val) =>
                  setBoothForm({ ...boothForm, latitude: parseFloat(val) || 0 })
                }
              />
              <VortexInput
                label="Longitud"
                type="number"
                step="0.0001"
                value={boothForm.longitude.toString()}
                onChange={(val) =>
                  setBoothForm({ ...boothForm, longitude: parseFloat(val) || 0 })
                }
              />
            </div>

            <div className="border-t pt-3">
              <p className="text-xs font-bold text-[var(--vtx-textSecondary)] uppercase mb-2">
                Tarifario por Ejes (MXN)
              </p>
              <div className="grid grid-cols-3 sm:grid-cols-6 gap-2">
                <VortexInput
                  label="2 Ejes"
                  type="number"
                  step="0.5"
                  value={boothForm.rateAxles2.toString()}
                  onChange={(val) =>
                    setBoothForm({ ...boothForm, rateAxles2: parseFloat(val) || 0 })
                  }
                />
                <VortexInput
                  label="3 Ejes"
                  type="number"
                  step="0.5"
                  value={boothForm.rateAxles3.toString()}
                  onChange={(val) =>
                    setBoothForm({ ...boothForm, rateAxles3: parseFloat(val) || 0 })
                  }
                />
                <VortexInput
                  label="5 Ejes (T3-S2)"
                  type="number"
                  step="0.5"
                  value={boothForm.rateAxles5.toString()}
                  onChange={(val) =>
                    setBoothForm({ ...boothForm, rateAxles5: parseFloat(val) || 0 })
                  }
                />
                <VortexInput
                  label="6 Ejes"
                  type="number"
                  step="0.5"
                  value={boothForm.rateAxles6.toString()}
                  onChange={(val) =>
                    setBoothForm({ ...boothForm, rateAxles6: parseFloat(val) || 0 })
                  }
                />
                <VortexInput
                  label="8 Ejes (Full)"
                  type="number"
                  step="0.5"
                  value={boothForm.rateAxles8.toString()}
                  onChange={(val) =>
                    setBoothForm({ ...boothForm, rateAxles8: parseFloat(val) || 0 })
                  }
                />
                <VortexInput
                  label="9 Ejes (Pesado)"
                  type="number"
                  step="0.5"
                  value={boothForm.rateAxles9.toString()}
                  onChange={(val) =>
                    setBoothForm({ ...boothForm, rateAxles9: parseFloat(val) || 0 })
                  }
                />
              </div>
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => setShowBoothModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                Guardar Caseta
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showTagModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowTagModal(false)}
          title={t('Asignar Tag de Telepeaje a Unidad')}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleRegisterTag} className="space-y-4">
            <VortexInput
              label="Número de Serie Tag / RFID"
              required
              value={tagForm.tagCardNumber}
              onChange={(val) => setTagForm({ ...tagForm, tagCardNumber: val })}
              placeholder="ej. IMX-0102030405 o PASE-998877"
            />

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Unidad Económico"
                required
                value={tagForm.economicNumber}
                onChange={(val) => setTagForm({ ...tagForm, economicNumber: val })}
              />
              <VortexSelect
                label={t('Proveedor')}
                value={tagForm.tagProvider}
                onChange={(val) => setTagForm({ ...tagForm, tagProvider: val })}
                options={[
                  { value: 'IAVE', label: 'IAVE / CAPUFE' },
                  { value: 'PASE', label: 'PASE Urbano' },
                  { value: 'TELEVIA', label: 'TeleVía' },
                  { value: 'VIAPASS', label: 'Viapass' },
                ]}
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexSelect
                label="Modalidad"
                value={tagForm.tagModality}
                onChange={(val) => setTagForm({ ...tagForm, tagModality: val })}
                options={[
                  { value: 'POSTPAGO', label: 'Postpago Corporativo' },
                  { value: 'PREPAGO', label: 'Prepago con Recarga' },
                ]}
              />
              <VortexInput
                label="Límite Crédito (MXN)"
                type="number"
                value={tagForm.creditLimitAmount.toString()}
                onChange={(val) =>
                  setTagForm({ ...tagForm, creditLimitAmount: parseFloat(val) || 0 })
                }
              />
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => setShowTagModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                Asignar Tag
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
