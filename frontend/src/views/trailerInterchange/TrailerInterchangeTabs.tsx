import React from 'react';
import {
  Search,
  Plus
} from 'lucide-react';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexDataTable,
  VortexStatusBadge, useVortexI18n } from '../../components/vortex';
import {
  TrailerInterchangeRecordDto,
  TrailerDamageRecordDto,
  ForeignTrailerYardMovementDto,
  InterchangeAuthorizedTractorDto
} from '../../types/modular-engine';
import { TrailerInterchangeState } from './useTrailerInterchangeState';
import { getInterchangeColumns, getDamageColumns } from './trailerInterchangeColumns';
import { getYardMovementColumns, getTractorColumns } from './trailerInterchangeSecondaryColumns';

interface TrailerInterchangeTabsProps {
  state: TrailerInterchangeState;
  onCalculateDemurrage: (mov: ForeignTrailerYardMovementDto) => void;
  formatCurrency: (amount: number) => string;
}

export const TrailerInterchangeTabs: React.FC<TrailerInterchangeTabsProps> = ({
  state,
  onCalculateDemurrage,
  formatCurrency
}) => {
  const { t } = useVortexI18n();
  const interchangeColumns = getInterchangeColumns(state, formatCurrency);
  const damageColumns = getDamageColumns(formatCurrency);
  const yardMovementColumns = getYardMovementColumns(onCalculateDemurrage, formatCurrency);
  const tractorColumns = getTractorColumns();

  return (
    <>
      {state.activeTab === 'interchanges' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row justify-between items-center gap-3 bg-[var(--vtx-bgSurface)] bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] shadow-xs">
            <div className="flex flex-wrap items-center gap-3 w-full sm:w-auto">
              <div className="w-full sm:w-72">
                <VortexInput
                  type="text"
                  value={state.searchTerm}
                  onChange={(val) => state.setSearchTerm(val)}
                  placeholder={t('Buscar folio, remolque, placa, operador...')}
                  icon={Search}
                />
              </div>
              <div className="w-48">
                <VortexSelect
                  value={state.typeFilter}
                  onChange={(val) => state.setTypeFilter(val)}
                  options={[
                    { label: 'Todos los Tipos', value: '' },
                    { label: 'Entrada a Patio', value: 'ENTRADA_PATIO' },
                    { label: 'Salida a Carretera', value: 'SALIDA_CARRETERA' },
                    { label: 'Transfer Cruce Binacional', value: 'TRANSFER_CROSS_BORDER' },
                    { label: 'Devolución a Línea', value: 'DEVOLUCION_LINEA' },
                  ]}
                />
              </div>
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => state.setShowInterchangeModal(true)}
            >
              Nuevo Intercambio EIR
            </VortexButton>
          </div>

          <VortexDataTable<TrailerInterchangeRecordDto>
            data={state.interchanges}
            rowKey="id"
            emptyText="No hay registros de intercambio EIR con los filtros seleccionados."
            columns={interchangeColumns}
          />
        </div>
      )}

      {state.activeTab === 'damages' && (
        <div className="space-y-4">
          <div className="bg-[var(--vtx-bgSurface)] bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] shadow-xs flex justify-between items-center">
            <div>
              <h3 className="font-bold text-[var(--vtx-textPrimary)] text-base">Inspección Anatómica de Daños (TIR)</h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">Historial de daños físicos detectados en remolques y deslinde de responsabilidades</p>
            </div>
            <span className="text-xs font-semibold px-2.5 py-1 bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)] rounded-full">
              {state.damages.length} Daños Registrados
            </span>
          </div>

          <VortexDataTable<TrailerDamageRecordDto>
            data={state.damages}
            rowKey="id"
            emptyText="No hay daños registrados actualmente."
            columns={damageColumns}
          />
        </div>
      )}

      {state.activeTab === 'yard' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center bg-[var(--vtx-bgSurface)] bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] shadow-xs">
            <div>
              <h3 className="font-bold text-[var(--vtx-textPrimary)] text-base">Movimientos en Patio y Control de Estadías / Demoras</h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">Trazabilidad de bahías, enganches, días en patio y cálculo automático de per diem</p>
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => state.setShowMovementModal(true)}
            >
              
              {t('Registrar Movimiento')}
            </VortexButton>
          </div>

          {state.availability.length > 0 && (
            <div className="grid grid-cols-2 sm:grid-cols-4 gap-3">
              <div className="bg-[var(--vtx-bgSurface)] bg-[var(--vtx-bgElevated)] p-3 rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] shadow-xs flex items-center justify-between">
                <div>
                  <span className="text-[11px] font-semibold text-[var(--vtx-textMuted)] uppercase">Total en Patio</span>
                  <div className="text-lg font-black text-[var(--vtx-textPrimary)]">{state.availability.length} remolques</div>
                </div>
                <span className="text-xs font-mono text-[var(--vtx-semanticCryoText)] font-bold">100%</span>
              </div>
              <div className="bg-[var(--vtx-bgSurface)] bg-[var(--vtx-bgElevated)] p-3 rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] shadow-xs flex items-center justify-between">
                <div>
                  <span className="text-[11px] font-semibold text-[var(--vtx-semanticOkText)] uppercase">Disponibles</span>
                  <div className="text-lg font-black text-[var(--vtx-semanticOkText)]">
                    {state.availability.filter(a => a.yardStatus === 'DISPONIBLE').length} remolques
                  </div>
                </div>
                <span className="text-xs font-mono text-[var(--vtx-semanticOkText)] font-bold">
                  {((state.availability.filter(a => a.yardStatus === 'DISPONIBLE').length / state.availability.length) * 100).toFixed(0)}%
                </span>
              </div>
              <div className="bg-[var(--vtx-bgSurface)] bg-[var(--vtx-bgElevated)] p-3 rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] shadow-xs flex items-center justify-between">
                <div>
                  <span className="text-[11px] font-semibold text-[var(--vtx-semanticWarnText)] uppercase">Cargados / Andén</span>
                  <div className="text-lg font-black text-[var(--vtx-semanticWarnText)]">
                    {state.availability.filter(a => a.yardStatus !== 'DISPONIBLE' && !a.isInDemurrage).length} remolques
                  </div>
                </div>
                <span className="text-xs font-mono text-[var(--vtx-semanticWarnText)] font-bold">
                  {((state.availability.filter(a => a.yardStatus !== 'DISPONIBLE' && !a.isInDemurrage).length / state.availability.length) * 100).toFixed(0)}%
                </span>
              </div>
              <div className="bg-[var(--vtx-bgSurface)] bg-[var(--vtx-bgElevated)] p-3 rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] shadow-xs flex items-center justify-between">
                <div>
                  <span className="text-[11px] font-semibold text-[var(--vtx-semanticCritText)] uppercase">{t('En Demoras')}</span>
                  <div className="text-lg font-black text-[var(--vtx-semanticCritText)]">
                    {state.availability.filter(a => a.isInDemurrage).length} remolques
                  </div>
                </div>
                <span className="text-xs font-mono text-[var(--vtx-semanticCritText)] font-bold">
                  {((state.availability.filter(a => a.isInDemurrage).length / state.availability.length) * 100).toFixed(0)}%
                </span>
              </div>
            </div>
          )}

          <VortexDataTable<ForeignTrailerYardMovementDto>
            data={state.yardMovements}
            rowKey="id"
            emptyText="No hay movimientos registrados en patio."
            columns={yardMovementColumns}
          />
        </div>
      )}

      {state.activeTab === 'lines' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center bg-[var(--vtx-bgSurface)] bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] shadow-xs">
            <div>
              <h3 className="font-bold text-[var(--vtx-textPrimary)] text-base">Catálogo de Líneas de Remolques Propietarias y Arrendadoras</h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">Configuración de código SCAC, días libres convenidos y tarifas per diem diarias</p>
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => state.setShowLineModal(true)}
            >
              Nueva Línea de Remolques
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {state.trailerLines.map((line) => (
              <div key={line.id} className="bg-[var(--vtx-bgSurface)] bg-[var(--vtx-bgElevated)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] shadow-xs space-y-3">
                <div className="flex justify-between items-start">
                  <div>
                    <span className="text-xs font-mono font-bold px-2 py-0.5 bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)] text-[var(--vtx-textPrimary)] rounded">
                      SCAC: {line.scacCode}
                    </span>
                    <h4 className="font-bold text-base text-[var(--vtx-textPrimary)] mt-1">{line.lineName}</h4>
                    <p className="text-xs text-[var(--vtx-textMuted)]">{t('Código:')} {line.lineCode} • País: {line.country}</p>
                  </div>
                  <VortexStatusBadge status={line.isActive ? 'success' : 'neutral'}>
                    {line.isActive ? 'ACTIVA' : 'INACTIVA'}
                  </VortexStatusBadge>
                </div>

                <div className="p-3 bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSubtle)] rounded-xl space-y-1.5 text-xs text-[var(--vtx-textSecondary)]">
                  <div className="flex justify-between">
                    <span className="text-[var(--vtx-textMuted)]">Días Libres de Estadía:</span>
                    <span className="font-bold text-[var(--vtx-textPrimary)]">{line.freeDaysAllowed} días</span>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-[var(--vtx-textMuted)]">Tarifa Per Diem Diaria:</span>
                    <span className="font-bold text-[var(--vtx-semanticOkText)]">{formatCurrency(line.defaultDailyPerDiemUsd)} / día</span>
                  </div>
                  {line.contactEmail && (
                    <div className="flex justify-between">
                      <span className="text-[var(--vtx-textMuted)]">Contacto:</span>
                      <span className="truncate max-w-[180px]">{line.contactEmail}</span>
                    </div>
                  )}
                </div>
              </div>
            ))}
          </div>
        </div>
      )}

      {state.activeTab === 'tractors' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center bg-[var(--vtx-bgSurface)] bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] shadow-xs">
            <div>
              <h3 className="font-bold text-[var(--vtx-textPrimary)] text-base">Tractos y Unidades Habilitadas para Maniobra EIR</h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">Unidades motrices con certificaciones Seguridad y permiso FAST Card para cruces y patios</p>
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => state.setShowTractorModal(true)}
            >
              Registrar Tracto Autorizado
            </VortexButton>
          </div>

          <VortexDataTable<InterchangeAuthorizedTractorDto>
            data={state.tractors}
            rowKey="id"
            emptyText="No hay tractores registrados para intercambio."
            columns={tractorColumns}
          />
        </div>
      )}
    </>
  );
};
