import React from 'react';
import { CreateTripMasterLogRequest, LookupItem } from '../../types/modular-engine';
import {
  useVortexTheme,
  VortexModal,
  VortexButton,
  VortexInput,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import { LookupPicker } from '../../components/modular/LookupPicker';

export interface TripLogisticsMasterLogModalProps {
  isOpen: boolean;
  companyId: number;
  onClose: () => void;
  form: CreateTripMasterLogRequest;
  setForm: React.Dispatch<React.SetStateAction<CreateTripMasterLogRequest>>;
  fieldErrors?: Record<string, string>;
  onClearFieldError?: (field: string) => void;
  onSubmit: (e: React.FormEvent) => void;
}

export const TripLogisticsMasterLogModal: React.FC<TripLogisticsMasterLogModalProps> = ({
  isOpen,
  companyId,
  onClose,
  form,
  setForm,
  fieldErrors = {},
  onClearFieldError,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  const renderFieldError = (key: string) =>
    fieldErrors[key] ? (
      <p className="mt-1 text-[11px] font-medium" style={{ color: tokens.semanticCritText }}>
        {fieldErrors[key]}
      </p>
    ) : null;

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={t('Alta de Bitácora Maestra de Viaje Operativo')}
    >
      <form onSubmit={onSubmit} noValidate className="space-y-4">
        <div className="grid grid-cols-2 gap-3">
          <div>
            <VortexInput
              label="Folio Bitácora"
              required
              value={form.folio}
              onChange={(val) => {
                onClearFieldError?.('folio');
                setForm({ ...form, folio: val });
              }}
              placeholder={t('Ej. 10452')}
            />
            {renderFieldError('folio')}
          </div>
          <div>
            <LookupPicker
              lookupKey="unidades-tracto"
              companyId={companyId}
              label="Unidad Tractocamión *"
              value={form.unitEconomicNumber || undefined}
              placeholder="Seleccionar tractocamión (F2)..."
              onSelect={(item: LookupItem | null) => {
                onClearFieldError?.('unitId');
                setForm({
                  ...form,
                  unitId: item ? parseInt(item.id, 10) || 0 : 0,
                  unitEconomicNumber: item ? item.description || item.code || '' : '',
                });
              }}
            />
            {renderFieldError('unitId')}
          </div>
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <LookupPicker
              lookupKey="operadores"
              companyId={companyId}
              label="Operador Titular *"
              value={form.primaryOperatorName || undefined}
              placeholder="Seleccionar operador (F2)..."
              onSelect={(item: LookupItem | null) => {
                onClearFieldError?.('primaryOperatorId');
                setForm({
                  ...form,
                  primaryOperatorId: item ? parseInt(item.id, 10) || 0 : 0,
                  primaryOperatorName: item ? item.description || item.code || '' : '',
                });
              }}
            />
            {renderFieldError('primaryOperatorId')}
          </div>
          <div>
            <LookupPicker
              lookupKey="pick-remolques-entrada-patio"
              companyId={companyId}
              label="Remolque (Opcional)"
              value={form.trailer1Number || undefined}
              placeholder="Seleccionar remolque (F2)..."
              onSelect={(item: LookupItem | null) => {
                setForm({
                  ...form,
                  trailer1Id: item ? parseInt(item.id, 10) || null : null,
                  trailer1Number: item ? item.description || item.code || '' : '',
                });
              }}
            />
          </div>
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <VortexInput
              label="Terminal Origen"
              required
              value={form.originTerminal}
              onChange={(val) => {
                onClearFieldError?.('originTerminal');
                setForm({ ...form, originTerminal: val });
              }}
              placeholder={t('Ej. Patio México Central')}
            />
            {renderFieldError('originTerminal')}
          </div>
          <div>
            <VortexInput
              label="Terminal Destino"
              required
              value={form.destinationTerminal}
              onChange={(val) => {
                onClearFieldError?.('destinationTerminal');
                setForm({ ...form, destinationTerminal: val });
              }}
              placeholder="Ej. Monterrey Terminal Norte"
            />
            {renderFieldError('destinationTerminal')}
          </div>
        </div>

        <div className="grid grid-cols-3 gap-3">
          <VortexInput
            label="KM Estimados"
            type="number"
            min={0}
            value={form.estimatedTotalKm}
            onChange={(val) =>
              setForm({ ...form, estimatedTotalKm: parseFloat(val) || 0 })
            }
          />
          <VortexInput
            label="Diesel Estimado (L)"
            type="number"
            min={0}
            value={form.estimatedFuelLiters}
            onChange={(val) =>
              setForm({ ...form, estimatedFuelLiters: parseFloat(val) || 0 })
            }
          />
          <VortexInput
            label="Anticipo Operador ($)"
            type="number"
            min={0}
            value={form.operatorAdvanceAmount}
            onChange={(val) =>
              setForm({ ...form, operatorAdvanceAmount: parseFloat(val) || 0 })
            }
          />
        </div>

        <div className="pt-2">
          <VortexCheckbox
            id="teamCheck"
            checked={form.isTeamCrew}
            onChange={(checked) => setForm({ ...form, isTeamCrew: checked })}
            label="Tripulación en Pareja (Team Crew / Doble Operador)"
          />
        </div>

        {form.isTeamCrew && (
          <LookupPicker
            lookupKey="operadores"
            companyId={companyId}
            label="Segundo Operador (Team)"
            value={form.teamOperatorName || undefined}
            placeholder="Seleccionar segundo operador (F2)..."
            onSelect={(item: LookupItem | null) => {
              setForm({
                ...form,
                teamOperatorId: item ? parseInt(item.id, 10) || null : null,
                teamOperatorName: item ? item.description || item.code || '' : '',
              });
            }}
          />
        )}

        <div
          className="flex justify-end gap-2 pt-4 border-t"
          style={{ borderColor: tokens.borderDefault }}
        >
          <VortexButton type="button" variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Guardar Bitácora
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
