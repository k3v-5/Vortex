import { FormEvent } from 'react';
import { Plus, Trash2 } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexDataTable,
  type VortexDataTableColumn, useVortexI18n,
} from '../../components/vortex';
import type {
  UniformIssuanceOrderDto,
  UniformPpeItemDto,
  OrderFormState,
} from './employeeUniformTypes';

interface OrderCreateModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: FormEvent) => void;
  form: OrderFormState;
  setForm: React.Dispatch<React.SetStateAction<OrderFormState>>;
  items: UniformPpeItemDto[];
  onAddItem: () => void;
  onRemoveItem: (index: number) => void;
}

export function OrderCreateModal({
  isOpen,
  onClose,
  onSubmit,
  form,
  setForm,
  items,
  onAddItem,
  onRemoveItem,
}: OrderCreateModalProps) {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Registrar Dotación de Uniforme / EPP</>}
      maxWidthClass="max-w-2xl"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-3 gap-3">
          <VortexInput
            label="ID Colaborador"
            type="number"
            required
            value={form.employeeId}
            onChange={(val) => setForm({ ...form, employeeId: Number(val) })}
          />
          <VortexInput
            label={t('Nómina')}
            required
            value={form.employeeNumber}
            onChange={(val) => setForm({ ...form, employeeNumber: val })}
          />
          <VortexSelect
            label="Tipo de Dotación"
            value={form.issuanceType}
            onChange={(val) => setForm({ ...form, issuanceType: val })}
            options={[
              { value: 'PeriodicaProgramada', label: 'Periódica Programada' },
              { value: 'IngresoNuevo', label: 'Nuevo Ingreso' },
              { value: 'ReposicionDesgaste', label: 'Reposición por Desgaste' },
              { value: 'ReposicionExtraordinariaDano', label: 'Daño Extraordinario' },
              { value: 'ReposicionPerdidaExtravio', label: 'Pérdida / Extravío' },
            ]}
          />
        </div>

        <VortexInput
          label={t('Nombre Colaborador')}
          required
          value={form.employeeName}
          onChange={(val) => setForm({ ...form, employeeName: val })}
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Patio de Entrega"
            required
            value={form.deliveryYard}
            onChange={(val) => setForm({ ...form, deliveryYard: val })}
          />
          <VortexInput
            label="Entregado Por (Usuario Almacén)"
            required
            value={form.deliveredByUserId}
            onChange={(val) => setForm({ ...form, deliveredByUserId: val })}
          />
        </div>

        <div className="border border-[var(--vtx-borderDefault)] rounded-xl p-4 bg-[var(--vtx-bgElevated)] space-y-3">
          <div className="flex items-center justify-between">
            <span className="text-xs font-bold uppercase text-[var(--vtx-textSecondary)] tracking-wider">
              Prendas y Kits EPP a Entregar
            </span>
            <VortexButton
              variant="ghost"
              size="sm"
              type="button"
              onClick={onAddItem}
              icon={Plus}
            >
              Agregar Prenda
            </VortexButton>
          </div>

          {form.items.map((item, idx) => (
            <div key={idx} className="flex items-center gap-2 bg-[var(--vtx-bgSurface)] p-2.5 rounded-lg border border-[var(--vtx-borderDefault)]">
              <div className="flex-1">
                <VortexSelect
                  value={item.uniformPpeItemId.toString()}
                  onChange={(val) => {
                    const newItems = [...form.items];
                    newItems[idx].uniformPpeItemId = Number(val);
                    setForm({ ...form, items: newItems });
                  }}
                  options={items.map((it) => ({
                    value: it.id.toString(),
                    label: `${it.name} (${it.standardNorm}) - $${it.unitCost}`,
                  }))}
                />
              </div>

              <div className="w-24">
                <VortexInput
                  placeholder="Talla"
                  value={item.size}
                  onChange={(val) => {
                    const newItems = [...form.items];
                    newItems[idx].size = val;
                    setForm({ ...form, items: newItems });
                  }}
                />
              </div>

              <div className="w-20">
                <VortexInput
                  type="number"
                  min="1"
                  placeholder={t('Cant.')}
                  value={item.quantity}
                  onChange={(val) => {
                    const newItems = [...form.items];
                    newItems[idx].quantity = Number(val);
                    setForm({ ...form, items: newItems });
                  }}
                />
              </div>

              <div className="w-36">
                <VortexInput
                  placeholder={t('Lote / Serie')}
                  value={item.serialOrLotNumber}
                  onChange={(val) => {
                    const newItems = [...form.items];
                    newItems[idx].serialOrLotNumber = val;
                    setForm({ ...form, items: newItems });
                  }}
                />
              </div>

              {form.items.length > 1 && (
                <VortexButton
                  variant="ghost"
                  size="sm"
                  type="button"
                  onClick={() => onRemoveItem(idx)}
                  icon={Trash2}
                />
              )}
            </div>
          ))}
        </div>

        <VortexTextarea
          label={t('Observaciones')}
          value={form.remarks}
          onChange={(val) => setForm({ ...form, remarks: val })}
          rows={2}
        />

        <div className="flex justify-end gap-2 pt-4 border-t">
          <VortexButton
            variant="secondary"
            type="button"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            type="submit"
          >
            Emitir Dotación & Generar Acuse
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}

interface OrderDetailModalProps {
  order: UniformIssuanceOrderDto | null;
  onClose: () => void;
  detailColumns: VortexDataTableColumn<UniformIssuanceOrderDto['items'][0]>[];
}

export function OrderDetailModal({
  order,
  onClose,
  detailColumns,
}: OrderDetailModalProps) {
  const { t } = useVortexI18n();
  if (!order) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Detalle de Dotación: {order.folio}</>}
      subtitle={<>Acuse digital firmado por {order.employeeName}</>}
      maxWidthClass="max-w-xl"
    >
      <div className="space-y-3">
        <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border text-xs space-y-1">
          <div>
            <span className="font-semibold text-[var(--vtx-textSecondary)]">{t('Colaborador:')}</span> {order.employeeName} ({order.employeeNumber})
          </div>
          <div>
            <span className="font-semibold text-[var(--vtx-textSecondary)]">Fecha de Entrega:</span> {new Date(order.issuanceDate).toLocaleDateString('es-MX')}
          </div>
          <div>
            <span className="font-semibold text-[var(--vtx-textSecondary)]">Patio de Entrega:</span> {order.deliveryYard}
          </div>
          <div>
            <span className="font-semibold text-[var(--vtx-textSecondary)]">Entregado por:</span> {order.deliveredByUserId}
          </div>
          <div>
            <span className="font-semibold text-[var(--vtx-textSecondary)]">Hash Acuse Criptográfico:</span>{' '}
            <code className="bg-[var(--vtx-bgSubtle)] px-1 py-0.5 rounded text-[var(--vtx-semanticCryoText)] font-mono">
              {order.employeeSignatureAcuse}
            </code>
          </div>
        </div>

        <VortexDataTable
          columns={detailColumns}
          data={order.items}
          emptyText="Sin prendas en esta orden."
        />
      </div>

      <div className="flex justify-end pt-3 border-t">
        <VortexButton
          variant="secondary"
          onClick={onClose}
        >
          Cerrar Detalle
        </VortexButton>
      </div>
    </VortexModal>
  );
}
