import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import {
  FleetTireRetreadOrderDto,
  CreateRetreadOrderPayload,
  ReceiveRetreadRequest,
  RegisterScrapPayload,
} from '../../types/modular-engine';

export interface FleetTireLifecycleRetreadAndScrapModalsProps {
  showRetreadModal: boolean;
  onCloseRetreadModal: () => void;
  retreadForm: CreateRetreadOrderPayload;
  setRetreadForm: (form: CreateRetreadOrderPayload) => void;
  onCreateRetreadOrder: (e: React.FormEvent) => void;

  showReceiveRetreadModal: boolean;
  onCloseReceiveRetreadModal: () => void;
  selectedRetreadOrder: FleetTireRetreadOrderDto | null;
  receiveRetreadForm: ReceiveRetreadRequest;
  setReceiveRetreadForm: (form: ReceiveRetreadRequest) => void;
  onReceiveRetreadOrder: (e: React.FormEvent) => void;

  showScrapModal: boolean;
  onCloseScrapModal: () => void;
  scrapForm: RegisterScrapPayload;
  setScrapForm: (form: RegisterScrapPayload) => void;
  onRegisterScrap: (e: React.FormEvent) => void;
}

export function FleetTireLifecycleRetreadAndScrapModals({
  showRetreadModal,
  onCloseRetreadModal,
  retreadForm,
  setRetreadForm,
  onCreateRetreadOrder,
  showReceiveRetreadModal,
  onCloseReceiveRetreadModal,
  selectedRetreadOrder,
  receiveRetreadForm,
  setReceiveRetreadForm,
  onReceiveRetreadOrder,
  showScrapModal,
  onCloseScrapModal,
  scrapForm,
  setScrapForm,
  onRegisterScrap,
}: FleetTireLifecycleRetreadAndScrapModalsProps) {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showRetreadModal}
        onClose={onCloseRetreadModal}
        title={t('Enviar Casco a Planta de Renovado / Recauchutado')}
      >
        <form onSubmit={onCreateRetreadOrder} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Planta Renovadora"
              required
              value={retreadForm.vendorProviderName}
              onChange={(val) => setRetreadForm({ ...retreadForm, vendorProviderName: val })}
            />
            <VortexInput
              label="Token / Folio Rastreo Casco"
              required
              value={retreadForm.casingTrackingToken}
              onChange={(val) => setRetreadForm({ ...retreadForm, casingTrackingToken: val })}
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Diseño de Banda"
              required
              value={retreadForm.treadPatternModel}
              onChange={(val) => setRetreadForm({ ...retreadForm, treadPatternModel: val })}
            />
            <VortexInput
              label="Costo Renovado (MXN)"
              type="number"
              step="0.01"
              required
              value={String(retreadForm.retreadCostMxn)}
              onChange={(val) => setRetreadForm({ ...retreadForm, retreadCostMxn: parseFloat(val) || 0 })}
            />
          </div>

          <VortexInput
            label={t('Observaciones')}
            value={retreadForm.remarks || ''}
            onChange={(val) => setRetreadForm({ ...retreadForm, remarks: val })}
          />

          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" onClick={onCloseRetreadModal}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" type="submit">Generar Orden de Renovado</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showReceiveRetreadModal}
        onClose={onCloseReceiveRetreadModal}
        title="Recepción e Inspección de Neumático Renovado"
      >
        <form onSubmit={onReceiveRetreadOrder} className="space-y-4">
          <div className="p-3 bg-vtx-bg rounded-lg border border-vtx-border text-xs space-y-1">
            <div className="font-semibold text-vtx-text-primary">{t('Orden:')} {selectedRetreadOrder?.retreadFolio}</div>
            <div className="text-vtx-text-secondary">
              
              {t('Neumático:')} {selectedRetreadOrder?.tireCode} | Planta: {selectedRetreadOrder?.vendorProviderName}
            </div>
          </div>

          <div>
            <VortexCheckbox
              label="Casco aprobó inspección no destructiva (Vulcanizado Conforme)"
              checked={receiveRetreadForm.passedInspection}
              onChange={(checked) => setReceiveRetreadForm({ ...receiveRetreadForm, passedInspection: checked })}
            />
            <p className="text-xs text-vtx-text-muted mt-1">
              Si se desmarca, la orden se marcará como rechazada y el neumático pasará a estatus de desecho.
            </p>
          </div>

          {receiveRetreadForm.passedInspection && (
            <VortexInput
              label="Nueva Profundidad Banda Rodado (mm)"
              type="number"
              step="0.1"
              required
              value={String(receiveRetreadForm.newTreadDepthMm)}
              onChange={(val) => setReceiveRetreadForm({ ...receiveRetreadForm, newTreadDepthMm: parseFloat(val) || 0 })}
            />
          )}

          <VortexInput
            label="Observaciones / Dictamen de Recepción"
            required
            value={receiveRetreadForm.remarks || ''}
            onChange={(val) => setReceiveRetreadForm({ ...receiveRetreadForm, remarks: val })}
          />

          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" onClick={onCloseReceiveRetreadModal}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" type="submit">{t('Confirmar Recepción')}</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showScrapModal}
        onClose={onCloseScrapModal}
        title={t('Dictamen Técnico de Desecho y Confinamiento Ecológico')}
      >
        <form onSubmit={onRegisterScrap} className="space-y-4">
          <VortexSelect
            label="Motivo Técnico de Desecho"
            value={scrapForm.technicalScrapReason}
            onChange={(val) => setScrapForm({ ...scrapForm, technicalScrapReason: val })}
            options={[
              { value: 'FATIGA_ESTRUCTURAL_CASCO', label: 'Fatiga Estructural del Casco' },
              { value: 'ROTURA_CUERDAS_CORONA', label: 'Rotura de Cuerdas en Corona' },
              { value: 'CORTE_SEPARACION_COSTADO', label: 'Corte o Separación de Costado' },
              { value: 'DESPRENDIMIENTO_BANDA_RODADO', label: 'Desprendimiento de Banda de Rodado' },
              { value: 'FIN_CICLOS_MAXIMOS_VIDA', label: 'Fin de Vida Útil (Máximo de Renovados)' },
            ]}
          />

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Profundidad Final (mm)"
              type="number"
              step="0.1"
              required
              value={String(scrapForm.finalTreadDepthMm)}
              onChange={(val) => setScrapForm({ ...scrapForm, finalTreadDepthMm: parseFloat(val) || 0 })}
            />
            <VortexInput
              label="Perito / Inspector Dictaminador"
              required
              placeholder="Nombre del técnico calificado"
              value={scrapForm.certifiedInspectorName}
              onChange={(val) => setScrapForm({ ...scrapForm, certifiedInspectorName: val })}
            />
          </div>

          <VortexInput
            label="Método de Disposición Final"
            required
            value={scrapForm.disposalMethod}
            onChange={(val) => setScrapForm({ ...scrapForm, disposalMethod: val })}
          />

          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" onClick={onCloseScrapModal}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" type="submit">Emitir Dictamen de Desecho</VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
}
