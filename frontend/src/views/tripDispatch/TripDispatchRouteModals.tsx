import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexCheckbox,
  VortexTextarea,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import {
  TripRouteStretchLogDto,
  RegisterYardExpressDepartureDto,
  AddTripRouteStretchDto,
  RecordCheckpointArrivalDto,
} from '../../types/modular-engine';

interface TripDispatchRouteModalsProps {
  showExpressModal: boolean;
  onCloseExpress: () => void;
  expressForm: RegisterYardExpressDepartureDto;
  setExpressForm: React.Dispatch<React.SetStateAction<RegisterYardExpressDepartureDto>>;
  onSubmitExpress: (e: React.FormEvent) => void;

  showStretchModal: boolean;
  onCloseStretch: () => void;
  stretchForm: AddTripRouteStretchDto;
  setStretchForm: React.Dispatch<React.SetStateAction<AddTripRouteStretchDto>>;
  onSubmitStretch: (e: React.FormEvent) => void;

  showCheckpointModal: boolean;
  onCloseCheckpoint: () => void;
  checkpointForm: RecordCheckpointArrivalDto;
  setCheckpointForm: React.Dispatch<React.SetStateAction<RecordCheckpointArrivalDto>>;
  onSubmitCheckpoint: (e: React.FormEvent) => void;
  selectedStretch: TripRouteStretchLogDto | null;
}

export const TripDispatchRouteModals: React.FC<TripDispatchRouteModalsProps> = ({
  showExpressModal,
  onCloseExpress,
  expressForm,
  setExpressForm,
  onSubmitExpress,
  showStretchModal,
  onCloseStretch,
  stretchForm,
  setStretchForm,
  onSubmitStretch,
  showCheckpointModal,
  onCloseCheckpoint,
  checkpointForm,
  setCheckpointForm,
  onSubmitCheckpoint,
  selectedStretch,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showExpressModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseExpress}
          title={<>Registrar Salida Express</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSubmitExpress} className="space-y-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">Tracto</label>
              <VortexInput
                required
                value={expressForm.tractorUnitCode}
                onChange={(val) => setExpressForm(prev => ({ ...prev, tractorUnitCode: val }))}
              />
            </div>

            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">{t('Remolque')}</label>
              <VortexInput
                required
                value={expressForm.trailerCode}
                onChange={(val) => setExpressForm(prev => ({ ...prev, trailerCode: val }))}
              />
            </div>

            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">{t('Operador')}</label>
              <VortexInput
                required
                value={expressForm.driverFullName}
                onChange={(val) => setExpressForm(prev => ({ ...prev, driverFullName: val }))}
              />
            </div>

            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                Odómetro de Salida
              </label>
              <VortexInput
                type="number"
                required
                value={String(expressForm.departureOdometerKm || '')}
                onChange={(val) =>
                  setExpressForm(prev => ({ ...prev, departureOdometerKm: Number(val) }))
                }
              />
            </div>

            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                Sello de Seguridad
              </label>
              <VortexInput
                required
                value={expressForm.securitySealNumber}
                onChange={(val) => setExpressForm(prev => ({ ...prev, securitySealNumber: val }))}
              />
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton variant="secondary" size="sm" onClick={onCloseExpress}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" size="sm" type="submit">
                Generar Ticket Salida Express
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showStretchModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseStretch}
          title={<>{t('Agregar Tramo de Ruta')}</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSubmitStretch} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1"># Orden</label>
                <VortexInput
                  type="number"
                  required
                  value={String(stretchForm.stretchOrder || '')}
                  onChange={(val) =>
                    setStretchForm(prev => ({ ...prev, stretchOrder: Number(val) }))
                  }
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                  Distancia (Km)
                </label>
                <VortexInput
                  type="number"
                  required
                  value={String(stretchForm.distanceKm || '')}
                  onChange={(val) =>
                    setStretchForm(prev => ({ ...prev, distanceKm: Number(val) }))
                  }
                />
              </div>
            </div>

            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                Origen del Tramo
              </label>
              <VortexInput
                required
                value={stretchForm.originLocationName}
                onChange={(val) => setStretchForm(prev => ({ ...prev, originLocationName: val }))}
              />
            </div>

            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                Destino del Tramo
              </label>
              <VortexInput
                required
                value={stretchForm.destinationLocationName}
                onChange={(val) =>
                  setStretchForm(prev => ({ ...prev, destinationLocationName: val }))
                }
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                  Tiempo Est. (Hrs)
                </label>
                <VortexInput
                  type="number"
                  step="0.1"
                  required
                  value={String(stretchForm.estimatedHours || '')}
                  onChange={(val) =>
                    setStretchForm(prev => ({ ...prev, estimatedHours: Number(val) }))
                  }
                />
              </div>
              <div className="flex items-center pt-6">
                <VortexCheckbox
                  label="Autopista Cuota"
                  checked={stretchForm.isTollHighway}
                  onChange={(checked) =>
                    setStretchForm(prev => ({ ...prev, isTollHighway: checked }))
                  }
                />
              </div>
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton variant="secondary" size="sm" onClick={onCloseStretch}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" size="sm" type="submit">
                Guardar Tramo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCheckpointModal && selectedStretch && (
        <VortexModal
          isOpen={true}
          onClose={onCloseCheckpoint}
          title={
            <>
              Check In: {selectedStretch.originLocationName} → {selectedStretch.destinationLocationName}
            </>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSubmitCheckpoint} className="space-y-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                Reportado Por
              </label>
              <VortexInput
                required
                value={checkpointForm.reportedByUser}
                onChange={(val) => setCheckpointForm(prev => ({ ...prev, reportedByUser: val }))}
              />
            </div>

            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                Comentarios de Caseta / Punto de Control
              </label>
              <VortexTextarea
                required
                value={checkpointForm.checkpointComments}
                onChange={(val) =>
                  setCheckpointForm(prev => ({ ...prev, checkpointComments: val }))
                }
                rows={3}
              />
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton variant="secondary" size="sm" onClick={onCloseCheckpoint}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" size="sm" type="submit">
                Confirmar Llegada
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
