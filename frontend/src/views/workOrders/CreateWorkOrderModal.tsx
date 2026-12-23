import React from 'react';
import { Plus, Gauge } from 'lucide-react';
import {
  useVortexTheme,
  useVortexI18n,
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
} from '../../components/vortex';
import { LookupPicker } from '../../components/modular/LookupPicker';
import type { LookupItem } from './types';
import type { WorkOrdersFormsReturn } from './useWorkOrdersForms';

interface CreateWorkOrderModalProps {
  companyId: number;
  forms: WorkOrdersFormsReturn;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
}

export const CreateWorkOrderModal: React.FC<CreateWorkOrderModalProps> = ({
  companyId,
  forms,
  onClose,
  onSubmit,
}) => {
  const { tokens } = useVortexTheme();
  const { t } = useVortexI18n();

  return (
    <VortexModal
      isOpen={forms.isCreateOpen}
      onClose={onClose}
      title={t('workOrders.newOrder', 'Nueva Orden de Trabajo')}
      subtitle={t(
        'workOrders.newOrderSubtitle',
        'Apertura de orden de mantenimiento con validación presupuestal automatizada.'
      )}
      maxWidthClass="max-w-2xl"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <div>
            <label
              style={{ color: tokens.textSecondary }}
              className="block text-xs font-semibold mb-1"
            >
              {t('common.folio', 'Folio')}
            </label>
            <VortexInput
              size="sm"
              type="text"
              targetKey="workshop.wo.folio"
              value={forms.createForm.folio}
              onChange={(val) => forms.setCreateForm({ ...forms.createForm, folio: val })}
              required
              className="w-full font-mono"
            />
          </div>

          <div>
            <label
              style={{ color: tokens.textSecondary }}
              className="block text-xs font-semibold mb-1"
            >
              {t('common.type', 'Tipo de Orden')}
            </label>
            <VortexSelect
              size="sm"
              targetKey="workshop.wo.type"
              value={forms.createForm.orderType}
              onChange={(val) => forms.setCreateForm({ ...forms.createForm, orderType: val })}
              className="w-full"
            >
              <option value="PREVENTIVO">{t('orderType.preventive', 'Preventivo')}</option>
              <option value="CORRECTIVO">{t('orderType.corrective', 'Correctivo')}</option>
              <option value="AUXILIO_VIAL">{t('orderType.roadside', 'Auxilio Vial')}</option>
            </VortexSelect>
          </div>
        </div>

        <div className="grid grid-cols-2 gap-4">
          <div>
            <label
              style={{ color: tokens.textSecondary }}
              className="block text-xs font-semibold mb-1"
            >
              {t('workOrders.unit', 'Unidad de Flota')}{' '}
              <span style={{ color: tokens.semanticCritText }}>*</span>
            </label>
            <LookupPicker
              lookupKey="unidades-tracto"
              companyId={companyId}
              placeholder={t('workOrders.searchUnit', 'Buscar unidad por número económico...')}
              onSelect={(item: LookupItem | null) => {
                forms.setCreateForm({
                  ...forms.createForm,
                  unitId: item ? parseInt(item.id, 10) : 0,
                  unitEconomicNumber: item ? item.code || item.description : '',
                });
              }}
            />
          </div>

          <div>
            <label
              style={{ color: tokens.textSecondary }}
              className="block text-xs font-semibold mb-1"
            >
              {t('workOrders.workshop', 'Taller Asignado')}{' '}
              <span style={{ color: tokens.semanticCritText }}>*</span>
            </label>
            <LookupPicker
              lookupKey="talleres"
              companyId={companyId}
              placeholder={t('workOrders.searchWorkshop', 'Buscar taller...')}
              onSelect={(item: LookupItem | null) => {
                forms.setCreateForm({
                  ...forms.createForm,
                  workshopId: item ? parseInt(item.id, 10) : 0,
                  workshopName: item ? item.description : '',
                });
              }}
            />
          </div>
        </div>

        <div className="grid grid-cols-2 gap-4">
          <div>
            <label
              style={{ color: tokens.textSecondary }}
              className="block text-xs font-semibold mb-1"
            >
              {t('workOrders.odometer', 'Odómetro Actual (km)')}
            </label>
            <div className="relative">
              <VortexInput
                size="sm"
                type="number"
                targetKey="workshop.wo.odometer"
                value={forms.createForm.mileage}
                onChange={(val) =>
                  forms.setCreateForm({ ...forms.createForm, mileage: parseInt(val, 10) || 0 })
                }
                required
                className="w-full font-mono pl-8"
              />
              <Gauge
                style={{ color: tokens.textMuted }}
                className="w-3.5 h-3.5 absolute left-2.5 top-2.5"
              />
            </div>
          </div>

          <div>
            <label
              style={{ color: tokens.textSecondary }}
              className="block text-xs font-semibold mb-1"
            >
              {t('workOrders.scheduledDate', 'Fecha Programada')}
            </label>
            <VortexInput
              size="sm"
              type="datetime-local"
              value={forms.createForm.scheduledDate}
              onChange={(val) =>
                forms.setCreateForm({ ...forms.createForm, scheduledDate: val })
              }
              required
              className="w-full font-mono"
            />
          </div>
        </div>

        <div>
          <label
            style={{ color: tokens.textSecondary }}
            className="block text-xs font-semibold mb-1"
          >
            {t('workOrders.reportedIssueTitle', 'Falla Reportada / Síntomas')}
          </label>
          <VortexTextarea
            size="sm"
            rows={2}
            placeholder={t(
              'workOrders.issuePlaceholder',
              'Fallas o síntomas reportados por el operador o supervisor...'
            )}
            value={forms.createForm.failureReported || ''}
            onChange={(val) =>
              forms.setCreateForm({ ...forms.createForm, failureReported: val })
            }
            className="w-full"
          />
        </div>

        <div>
          <label
            style={{ color: tokens.textSecondary }}
            className="block text-xs font-semibold mb-1"
          >
            {t('workOrders.notes', 'Comentarios y Notas')}
          </label>
          <VortexTextarea
            size="sm"
            rows={2}
            placeholder={t('workOrders.notesPlaceholder', 'Notas internas de mantenimiento...')}
            value={forms.createForm.comments || ''}
            onChange={(val) => forms.setCreateForm({ ...forms.createForm, comments: val })}
            className="w-full"
          />
        </div>

        <div
          style={{ borderColor: tokens.borderDefault }}
          className="pt-4 border-t flex items-center justify-end gap-3"
        >
          <VortexButton type="button" variant="ghost" size="sm" onClick={onClose}>
            {t('common.cancel', 'Cancelar')}
          </VortexButton>
          <VortexButton
            type="submit"
            variant="primary"
            size="sm"
            disabled={forms.isSubmitting}
            loading={forms.isSubmitting}
            icon={Plus}
          >
            {t('workOrders.createOrder', 'Crear Orden de Trabajo')}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
