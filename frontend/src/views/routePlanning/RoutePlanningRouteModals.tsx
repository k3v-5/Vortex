import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import {
  MasterRouteDto,
  CreateMasterRouteCommand,
  RouteCategory,
} from '../../types/modular-engine';
import { routeTypeOptions } from './routePlanningColumns';

interface RoutePlanningRouteModalsProps {
  showRouteModal: boolean;
  editingRoute: MasterRouteDto | null;
  routeForm: CreateMasterRouteCommand;
  loading: boolean;
  onCloseRouteModal: () => void;
  onChangeRouteForm: (form: CreateMasterRouteCommand) => void;
  onSubmitRoute: (e: React.FormEvent) => void;

  showApproveModal: boolean;
  approvingRoute: MasterRouteDto | null;
  approveUser: string;
  approveComments: string;
  onCloseApproveModal: () => void;
  onChangeApproveUser: (val: string) => void;
  onChangeApproveComments: (val: string) => void;
  onConfirmApprove: () => void;
}

export const RoutePlanningRouteModals: React.FC<RoutePlanningRouteModalsProps> = ({
  showRouteModal,
  editingRoute,
  routeForm,
  loading,
  onCloseRouteModal,
  onChangeRouteForm,
  onSubmitRoute,
  showApproveModal,
  approvingRoute,
  approveUser,
  approveComments,
  onCloseApproveModal,
  onChangeApproveUser,
  onChangeApproveComments,
  onConfirmApprove,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showRouteModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseRouteModal}
          title={<>{editingRoute ? 'Editar Ruta Maestra' : 'Nueva Ruta Maestra Troncal'}</>}
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={onSubmitRoute} className="mt-4 space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Código de Ruta</label>
                <VortexInput
                  value={routeForm.routeCode}
                  onChange={(val) => onChangeRouteForm({ ...routeForm, routeCode: String(val) })}
                  disabled={!!editingRoute}
                  placeholder="Ej. RUT-MTY-CDMX-01"
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">{t('Nombre Descriptivo')}</label>
                <VortexInput
                  value={routeForm.routeName}
                  onChange={(val) => onChangeRouteForm({ ...routeForm, routeName: String(val) })}
                  placeholder={t('Ej. Monterrey a CDMX Directo Troncal')}
                  required
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Localidad de Origen</label>
                <VortexInput
                  value={routeForm.originLocationName}
                  onChange={(val) => onChangeRouteForm({ ...routeForm, originLocationName: String(val) })}
                  placeholder="Ej. Monterrey Terminal"
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Localidad de Destino</label>
                <VortexInput
                  value={routeForm.destinationLocationName}
                  onChange={(val) => onChangeRouteForm({ ...routeForm, destinationLocationName: String(val) })}
                  placeholder={t('Ej. CDMX Central Norte')}
                  required
                />
              </div>
            </div>

            <div className="grid grid-cols-3 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">{t('Distancia Total (km)')}</label>
                <VortexInput
                  type="number"
                  value={routeForm.totalDistanceKm}
                  onChange={(val) => onChangeRouteForm({ ...routeForm, totalDistanceKm: Number(val) })}
                  min={1}
                  step={0.1}
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Duración Est. (min)</label>
                <VortexInput
                  type="number"
                  value={routeForm.estimatedDurationMinutes}
                  onChange={(val) => onChangeRouteForm({ ...routeForm, estimatedDurationMinutes: Number(val) })}
                  min={1}
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Total Casetas</label>
                <VortexInput
                  type="number"
                  value={routeForm.tollBoothsCount}
                  onChange={(val) => onChangeRouteForm({ ...routeForm, tollBoothsCount: Number(val) })}
                  min={0}
                  required
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Costo Peaje Sencillo</label>
                <VortexInput
                  type="number"
                  value={routeForm.estimatedTollCostSingle}
                  onChange={(val) => onChangeRouteForm({ ...routeForm, estimatedTollCostSingle: Number(val) })}
                  min={0}
                  step={0.01}
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Costo Peaje Full</label>
                <VortexInput
                  type="number"
                  value={routeForm.estimatedTollCostFull}
                  onChange={(val) => onChangeRouteForm({ ...routeForm, estimatedTollCostFull: Number(val) })}
                  min={0}
                  step={0.01}
                  required
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Tipo de Ruta</label>
                <VortexSelect
                  value={String(routeForm.routeType)}
                  options={routeTypeOptions}
                  onChange={(val) => onChangeRouteForm({ ...routeForm, routeType: Number(val) as RouteCategory })}
                />
              </div>
              <div className="flex items-center pt-6">
                <VortexCheckbox
                  label="Ruta Crítica (Protocolo de Vigilancia)"
                  checked={routeForm.isCriticalRoute}
                  onChange={(checked) => onChangeRouteForm({ ...routeForm, isCriticalRoute: checked })}
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Comentarios / Observaciones</label>
              <VortexTextarea
                value={routeForm.comments || ''}
                onChange={(val) => onChangeRouteForm({ ...routeForm, comments: String(val) })}
                rows={2}
              />
            </div>

            <div className="pt-4 border-t border-[var(--vtx-borderDefault)] flex justify-end gap-3">
              <VortexButton
                variant="secondary"
                onClick={onCloseRouteModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={loading} disabled={loading}
              >
                Guardar Ruta Maestra
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showApproveModal && approvingRoute && (
        <VortexModal
          isOpen={true}
          onClose={onCloseApproveModal}
          title={<>Aprobación Técnica de Ruta</>}
          maxWidthClass="max-w-md"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mt-1">
            
            {t('Ruta:')} <span className="font-semibold">{approvingRoute.routeCode}</span> - {approvingRoute.routeName}
          </p>

          <div className="mt-4 space-y-4">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Usuario Supervisor Autorizador</label>
              <VortexInput
                value={approveUser}
                onChange={(val) => onChangeApproveUser(String(val))}
                required
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">Notas de Aprobación</label>
              <VortexTextarea
                value={approveComments}
                onChange={(val) => onChangeApproveComments(String(val))}
                rows={3}
              />
            </div>

            <div className="pt-4 border-t border-[var(--vtx-borderDefault)] flex justify-end gap-3">
              <VortexButton
                variant="secondary"
                onClick={onCloseApproveModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="success"
                onClick={onConfirmApprove}
                loading={loading} disabled={loading || !approveUser}
              >
                Confirmar Aprobación
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
