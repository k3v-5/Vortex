import React from 'react';
import { Plus } from 'lucide-react';
import type { VortexThemeTokens, VortexDataGridColumn } from '../../components/vortex';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
  VortexSpinner,
  VortexEmptyState,
  VortexEnterpriseDataGrid,
 useVortexI18n, } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import { LookupPicker } from '../../components/modular/LookupPicker';
import type {
  CartaPorteInstructionLetterDto,
  TransitDamageRecordDto,
} from '../../types/modular-engine';
import type { CfdiCartaPorteTab } from './types';

interface SecondaryTabsProps {
  tokens: VortexThemeTokens;
  activeTab: CfdiCartaPorteTab;
  loading: boolean;
  instructions: CartaPorteInstructionLetterDto[];
  instructionColumns: VortexDataGridColumn<CartaPorteInstructionLetterDto>[];
  onOpenNewInstruction: () => void;
  damages: TransitDamageRecordDto[];
  damageColumns: VortexDataGridColumn<TransitDamageRecordDto>[];
  onOpenNewDamage: () => void;
  selectedBrowserKey: string;
  setSelectedBrowserKey: (val: string) => void;
  selectedLookupKey: string;
  setSelectedLookupKey: (val: string) => void;
  selectedLookupItem: { id: string | number; description: string } | null;
  setSelectedLookupItem: (item: { id: string | number; description: string } | null) => void;
}

export const CfdiCartaPorteSecondaryTabs: React.FC<SecondaryTabsProps> = ({
  tokens,
  activeTab,
  loading,
  instructions,
  instructionColumns,
  onOpenNewInstruction,
  damages,
  damageColumns,
  onOpenNewDamage,
  selectedBrowserKey,
  setSelectedBrowserKey,
  selectedLookupKey,
  setSelectedLookupKey,
  selectedLookupItem,
  setSelectedLookupItem,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {activeTab === 'instructions' && (
        <VortexBlockShell
          blockId="blk-carta-porte-instructions"
          title={t('Cartas de Instrucciones de Carga y Ruta')}
          tokens={tokens}
          headerExtra={
            <VortexButton tokens={tokens} variant="primary" size="xs" icon={Plus} onClick={onOpenNewInstruction}>
              Nueva Carta de Instrucción
            </VortexButton>
          }
        >
          {loading ? (
            <div className="p-8 flex justify-center">
              <VortexSpinner tokens={tokens} size="lg" />
            </div>
          ) : instructions.length === 0 ? (
            <VortexEmptyState
              tokens={tokens}
              title="Sin cartas de instrucción emitidas"
              description="No hay directivas de carga ni rutas especiales registradas."
            />
          ) : (
            <VortexEnterpriseDataGrid
              tokens={tokens}
              data={instructions}
              columns={instructionColumns}
              rowKey="id"
            />
          )}
        </VortexBlockShell>
      )}

      {activeTab === 'damages' && (
        <VortexBlockShell
          blockId="blk-carta-porte-damages"
          title={t('Bitácora de Daños y Siniestros en Tránsito')}
          tokens={tokens}
          headerExtra={
            <VortexButton tokens={tokens} variant="primary" size="xs" icon={Plus} onClick={onOpenNewDamage}>
              
              {t('Registrar Incidencia')}
            </VortexButton>
          }
        >
          {loading ? (
            <div className="p-8 flex justify-center">
              <VortexSpinner tokens={tokens} size="lg" />
            </div>
          ) : damages.length === 0 ? (
            <VortexEmptyState
              tokens={tokens}
              title="Sin incidentes o daños registrados"
              description="La bitácora de siniestros se encuentra al día y libre de incidencias."
            />
          ) : (
            <VortexEnterpriseDataGrid
              tokens={tokens}
              data={damages}
              columns={damageColumns}
              rowKey="id"
            />
          )}
        </VortexBlockShell>
      )}

      {activeTab === 'browsers' && (
        <VortexBlockShell
          blockId="blk-carta-porte-browsers"
          title={t('Navegadores y Consultas Especializadas de Carta Porte')}
          tokens={tokens}
          headerExtra={
            <div className="flex items-center gap-2">
              <span className="text-xs text-[var(--vtx-textMuted)]">Consulta Activa:</span>
              <VortexSelect
                tokens={tokens}
                size="xs"
                value={selectedBrowserKey}
                onChange={(val) => setSelectedBrowserKey(val)}
                className="w-80"
              >
                <option value="brw-cartas-porte">brw-cartas-porte (Cartas Porte Emitidas)</option>
                <option value="brw-cartas-porte-advan">brw-cartas-porte-advan (Folio ADVAN)</option>
                <option value="brw-carta-porte">brw-carta-porte (Consulta General)</option>
                <option value="brw-carta-porte-impresion">brw-carta-porte-impresion (Impresión y QR)</option>
                <option value="brw-reporte-cartas-porte">brw-reporte-cartas-porte (Pedidos Anexados)</option>
                <option value="brw-timbrado-carta-porte">brw-timbrado-carta-porte (Timbrado SAT)</option>
                <option value="brw-reporte-timbrado-carta-porte">brw-reporte-timbrado-carta-porte (XML y PDF)</option>
                <option value="brw-reporte-timbrado-complemento-carta-porte">brw-reporte-timbrado-complemento-carta-porte (Código QR)</option>
                <option value="brw-reporte-timbrado-complemento-carta-porte-v2">brw-reporte-timbrado-complemento-carta-porte-v2 (Auditoría Importes)</option>
                <option value="brw-reporte-timbrado-complemento-carta-porte-descarga-masiva">brw-reporte-timbrado-complemento-carta-porte-descarga-masiva (Descarga Masiva)</option>
                <option value="brw-carta-porte-cancela">brw-carta-porte-cancela (Cancelaciones)</option>
                <option value="brw-danos">brw-danos (Bitácora de Daños)</option>
              </VortexSelect>
            </div>
          }
        >
          <div className="p-3">
            <DynamicBrowserGrid browserKey={selectedBrowserKey} />
          </div>
        </VortexBlockShell>
      )}

      {activeTab === 'lookups' && (
        <VortexBlockShell
          blockId="blk-carta-porte-lookups"
          title={t('Motor Universal de Selectores y Catálogos Carta Porte')}
          tokens={tokens}
        >
          <div className="p-5 space-y-6">
            <div className="max-w-md space-y-2">
              <label className="text-xs font-semibold" style={{ color: tokens.textSecondary }}>
                Seleccione el Catálogo / Selector a Probar:
              </label>
              <VortexSelect
                tokens={tokens}
                value={selectedLookupKey}
                onChange={(val) => {
                  setSelectedLookupKey(val);
                  setSelectedLookupItem(null);
                }}
              >
                <option value="pick-carta-porte">pick-carta-porte (Comprobantes Carta Porte)</option>
                <option value="pick-complementos-carta-porte-clientes-externos">pick-complementos-carta-porte-clientes-externos</option>
                <option value="pick-info-carta-instrucciones">pick-info-carta-instrucciones (Cartas de Instrucción)</option>
                <option value="pick-ayuda-danos">pick-ayuda-danos (Códigos de Daño VW/AIAG)</option>
                <option value="pick-figura-transporte-carta-porte">pick-figura-transporte-carta-porte (Figuras Transporte)</option>
                <option value="pick-seguros-carta-porte">pick-seguros-carta-porte (Pólizas de Seguro)</option>
                <option value="pick-mercancias-carta-porte">pick-mercancias-carta-porte (Bienes SAT)</option>
                <option value="pick-ubicaciones-carta-porte">pick-ubicaciones-carta-porte (Nodos de Ruta)</option>
              </VortexSelect>
            </div>

            <div className="max-w-md">
              <LookupPicker
                lookupKey={selectedLookupKey}
                label={`Selector: ${selectedLookupKey}`}
                value={selectedLookupItem?.id ? String(selectedLookupItem.id) : undefined}
                onSelect={(item) => item && setSelectedLookupItem({ id: item.id, description: item.description })}
              />
            </div>

            {selectedLookupItem && (
              <div
                className="p-3.5 rounded border text-xs font-mono max-w-md"
                style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}
              >
                <div className="font-bold text-[var(--vtx-semanticOkText)] mb-1">{t('Elemento Seleccionado:')}</div>
                <div>ID: {selectedLookupItem.id}</div>
                <div>{t('Descripción:')} {selectedLookupItem.description}</div>
              </div>
            )}
          </div>
        </VortexBlockShell>
      )}
    </>
  );
};
