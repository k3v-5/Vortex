import React, { useState } from 'react';
import { Truck, Building2, MapPin } from 'lucide-react';
import { api } from '../../api/client';
import { CreateAssignmentOrderPayload, LookupItem } from '../../types/modular-engine';
import {
  useVortexTheme,
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { LookupPicker } from '../../components/modular/LookupPicker';
import { AssignmentOrderFleetResources } from './AssignmentOrderFleetResources';

export interface AssignmentOrderCreateModalProps {
  isOpen: boolean;
  onClose: () => void;
  companyId: number;
  onCreated: () => Promise<void>;
}

export const AssignmentOrderCreateModal: React.FC<AssignmentOrderCreateModalProps> = ({
  isOpen,
  onClose,
  companyId,
  onCreated,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const [createForm, setCreateForm] = useState<CreateAssignmentOrderPayload>({
    companyId,
    serie: 'OA',
    folio: '',
    tripType: 'SENCILLO',
    origin: '',
    destination: '',
    unitId: undefined,
    driverId: undefined,
    trailer1Number: '',
    trailer2Number: '',
    clientId: undefined,
    clientName: '',
    scheduledDepartureUtc: new Date().toISOString().slice(0, 16),
    scheduledArrivalUtc: new Date(Date.now() + 86400000).toISOString().slice(0, 16),
    cartaPorteFolio: '',
  });

  if (!isOpen) return null;

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsSubmitting(true);
    setError(null);

    try {
      await api.createAssignmentOrder({
        ...createForm,
        companyId,
      });
      onClose();
      await onCreated();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al crear la orden de asignación';
      setError(msg);
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={t('Nueva Orden de Asignación y Despacho de Flota')}
      subtitle={t('Asignar unidad económica, operador calificado, remolques e itinerario de ruta')}
      maxWidthClass="max-w-3xl"
    >
      <form onSubmit={handleSubmit} className="p-6 space-y-4 text-xs font-mono">
        {error && (
          <div
            className="p-3 rounded border text-xs"
            style={{
              backgroundColor: tokens.semanticCritBg,
              borderColor: tokens.semanticCritBorder,
              color: tokens.semanticCritText,
            }}
          >
            {error}
          </div>
        )}

        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          <div>
            <label className="block font-medium mb-1" style={{ color: tokens.textSecondary }}>
              
              {t('Serie:')}
            </label>
            <VortexInput
              required
              value={createForm.serie}
              onChange={(val) => setCreateForm({ ...createForm, serie: val })}
            />
          </div>

          <div>
            <label className="block font-medium mb-1" style={{ color: tokens.textSecondary }}>
              
              {t('Folio:')}
            </label>
            <VortexInput
              required
              placeholder="Ej. OA-2026-001"
              value={createForm.folio}
              onChange={(val) => setCreateForm({ ...createForm, folio: val })}
            />
          </div>

          <div>
            <label className="block font-medium mb-1" style={{ color: tokens.textSecondary }}>
              Tipo de Viaje:
            </label>
            <VortexSelect
              value={createForm.tripType}
              onChange={(val) => setCreateForm({ ...createForm, tripType: val as 'SENCILLO' | 'FULL' | 'LOCAL' })}
              options={[
                { value: 'SENCILLO', label: 'Sencillo (1 Remolque)' },
                { value: 'FULL', label: 'Full (Doblemente Articulado)' },
                { value: 'LOCAL', label: 'Traslado Logístico Local' },
              ]}
            />
          </div>
        </div>

        {/* Commercial Details */}
        <div
          className="p-4 rounded-[6px] border space-y-4"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
        >
          <h4
            className="font-mono font-bold uppercase tracking-wider flex items-center gap-1.5"
            style={{ color: tokens.textSecondary }}
          >
            <Building2 className="w-4 h-4" style={{ color: tokens.accentPrimary }} />
            <span>Cuenta Comercial y Convenio</span>
          </h4>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <LookupPicker
                lookupKey="clientes"
                label="Cliente Comercial"
                placeholder={t('Buscar cliente activo...')}
                onSelect={(item: LookupItem | null) => {
                  if (item) {
                    setCreateForm((prev: CreateAssignmentOrderPayload) => ({
                      ...prev,
                      clientId: Number(item.id),
                      clientName: item.description,
                    }));
                  } else {
                    setCreateForm((prev: CreateAssignmentOrderPayload) => ({
                      ...prev,
                      clientId: undefined,
                      clientName: '',
                    }));
                  }
                }}
              />
            </div>

            <div>
              <LookupPicker
                lookupKey="convenios-venta"
                label="Convenio Comercial"
                placeholder={t('Buscar contrato comercial activo...')}
                onSelect={(item: LookupItem | null) => {
                  if (item) {
                    setCreateForm((prev: CreateAssignmentOrderPayload) => ({
                      ...prev,
                      clientId: prev.clientId || Number(item.id),
                      clientName: prev.clientName || item.description,
                    }));
                  }
                }}
              />
            </div>
          </div>
        </div>

        {/* Itinerary Details */}
        <div
          className="p-4 rounded-[6px] border space-y-4"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
        >
          <div className="flex items-center justify-between">
            <h4
              className="font-mono font-bold uppercase tracking-wider flex items-center gap-1.5"
              style={{ color: tokens.textSecondary }}
            >
              <MapPin className="w-4 h-4" style={{ color: tokens.accentPrimary }} />
              <span>Ruta e Itinerario Operativo</span>
            </h4>
          </div>

          <div>
            <LookupPicker
              lookupKey="rutas"
              label="Ruta Operativa Autorizada"
              companyId={companyId}
              placeholder={t('Buscar ruta autorizada por localidad...')}
              onSelect={(item: LookupItem | null) => {
                if (item) {
                  const origen = (item.additionalData?.LocalidadOrigen as string) || '';
                  const destino = (item.additionalData?.LocalidadDestino as string) || '';
                  if (origen || destino) {
                    setCreateForm((prev: CreateAssignmentOrderPayload) => ({
                      ...prev,
                      origin: origen || prev.origin,
                      destination: destino || prev.destination,
                    }));
                  } else if (item.description && item.description.includes('→')) {
                    const parts = item.description.split('→').map((s) => s.trim());
                    setCreateForm((prev: CreateAssignmentOrderPayload) => ({
                      ...prev,
                      origin: parts[0] || prev.origin,
                      destination: parts[1] || prev.destination,
                    }));
                  }
                }
              }}
            />
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <label className="block font-medium mb-1" style={{ color: tokens.textSecondary }}>
                
                {t('Origen:')}
              </label>
              <VortexInput
                required
                placeholder="Ej. Monterrey, N.L."
                value={createForm.origin}
                onChange={(val) => setCreateForm({ ...createForm, origin: val })}
              />
            </div>

            <div>
              <label className="block font-medium mb-1" style={{ color: tokens.textSecondary }}>
                
                {t('Destino:')}
              </label>
              <VortexInput
                required
                placeholder="Ej. Nuevo Laredo, Tamps."
                value={createForm.destination}
                onChange={(val) => setCreateForm({ ...createForm, destination: val })}
              />
            </div>
          </div>
        </div>

        {/* Assigned Fleet Resources */}
        <AssignmentOrderFleetResources
          companyId={companyId}
          trailer1Number={createForm.trailer1Number || ''}
          trailer2Number={createForm.trailer2Number || ''}
          onUnitSelect={(unitId) => setCreateForm((prev: CreateAssignmentOrderPayload) => ({ ...prev, unitId }))}
          onDriverSelect={(driverId) => setCreateForm((prev: CreateAssignmentOrderPayload) => ({ ...prev, driverId }))}
          onTrailer1Select={(trailer1Number) => setCreateForm((prev: CreateAssignmentOrderPayload) => ({ ...prev, trailer1Number }))}
          onTrailer2Select={(trailer2Number) => setCreateForm((prev: CreateAssignmentOrderPayload) => ({ ...prev, trailer2Number }))}
        />

        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          <div>
            <label className="block font-medium mb-1" style={{ color: tokens.textSecondary }}>
              Salida Programada:
            </label>
            <VortexInput
              type="datetime-local"
              value={createForm.scheduledDepartureUtc}
              onChange={(val) =>
                setCreateForm({ ...createForm, scheduledDepartureUtc: val })
              }
            />
          </div>

          <div>
            <label className="block font-medium mb-1" style={{ color: tokens.textSecondary }}>
              Llegada Programada:
            </label>
            <VortexInput
              type="datetime-local"
              value={createForm.scheduledArrivalUtc}
              onChange={(val) =>
                setCreateForm({ ...createForm, scheduledArrivalUtc: val })
              }
            />
          </div>

          <div>
            <label className="block font-medium mb-1" style={{ color: tokens.textSecondary }}>
              Folio Carta Porte:
            </label>
            <VortexInput
              value={createForm.cartaPorteFolio}
              onChange={(val) =>
                setCreateForm({ ...createForm, cartaPorteFolio: val })
              }
            />
          </div>
        </div>

        <div
          className="pt-4 border-t flex justify-end gap-3"
          style={{ borderColor: tokens.borderDefault }}
        >
          <VortexButton
            type="button"
            variant="secondary"
            size="sm"
            onClick={onClose}
            disabled={isSubmitting}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            type="submit"
            variant="primary"
            size="sm"
            disabled={isSubmitting}
            loading={isSubmitting}
            icon={Truck}
          >
            Crear y Despachar Orden
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
