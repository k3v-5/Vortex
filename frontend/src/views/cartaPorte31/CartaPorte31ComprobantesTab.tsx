import React from 'react';
import {
  VortexInput,
  VortexSelect,
  VortexButton,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { FileText as FileTextIcon } from 'lucide-react';
import { CartaPorte31ComprobanteDto } from './cartaPorte31Types';
import { getStatusBadge } from './cartaPorte31Columns';

interface CartaPorte31ComprobantesTabProps {
  filterText: string;
  setFilterText: (text: string) => void;
  statusFilter: string;
  setStatusFilter: (status: string) => void;
  handleSearch: () => void;
  comprobantes: CartaPorte31ComprobanteDto[];
  comprobantesColumns: any[];
  selectedComprobante: CartaPorte31ComprobanteDto | null;
  setSelectedComprobante: (c: CartaPorte31ComprobanteDto) => void;
}

export const CartaPorte31ComprobantesTab: React.FC<CartaPorte31ComprobantesTabProps> = ({
  filterText,
  setFilterText,
  statusFilter,
  setStatusFilter,
  handleSearch,
  comprobantes,
  comprobantesColumns,
  selectedComprobante,
  setSelectedComprobante,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-4">
      <div className="flex flex-wrap gap-3 items-center justify-between">
        <div className="flex items-center gap-3 flex-1 min-w-[280px]">
          <div className="flex-1">
            <VortexInput
              placeholder={t('Buscar por Folio, Cliente, Origen, Destino, Tractor o UUID...')}
              value={filterText}
              onChange={(val) => setFilterText(val)}
              size="sm"
            />
          </div>

          <div className="w-56">
            <VortexSelect
              value={statusFilter}
              onChange={(val) => setStatusFilter(val)}
              options={[
                { value: 'Todos', label: 'Todos los Estatus' },
                { value: 'Borrador', label: 'Borrador' },
                { value: 'ValidadoListoTimbrar', label: 'Validado / Por Timbrar' },
                { value: 'TimbradoSat', label: 'Timbrado SAT' },
                { value: 'ErrorTimbrado', label: 'Error PAC' },
                { value: 'Cancelado', label: 'Cancelado SAT' },
              ]}
              size="sm"
            />
          </div>

          <VortexButton
            size="sm"
            variant="secondary"
            onClick={() => handleSearch()}
          >
            
            {t('Filtrar')}
          </VortexButton>
        </div>
      </div>

      <VortexDataTable
        columns={comprobantesColumns}
        data={comprobantes}
        keyExtractor={(c) => c.id}
        onRowClick={(c) => setSelectedComprobante(c)}
        emptyMessage="No se encontraron comprobantes registrados en la empresa activa."
      />

      {selectedComprobante && (
        <div className="bg-[color:var(--vtx-bgElevated)] border border-[color:var(--vtx-borderDefault)] rounded-xl p-5 shadow-xs space-y-4 mt-6">
          <div className="flex items-center justify-between border-b border-[color:var(--vtx-borderDefault)] pb-3">
            <div className="flex items-center gap-3">
              <div className="p-2 bg-[color:var(--vtx-semanticCryoBg)] text-[color:var(--vtx-semanticCryoText)] rounded-lg">
                <FileTextIcon className="w-5 h-5" />
              </div>
              <div>
                <h3 className="text-base font-bold text-[color:var(--vtx-textPrimary)]">
                  Expediente Fiscal Carta Porte: {selectedComprobante.folio}
                </h3>
                <p className="text-xs text-[color:var(--vtx-textMuted)] font-mono">
                  IdCCP SAT: {selectedComprobante.idCCP} | UUID PAC: {selectedComprobante.pacUuid || 'NO TIMBRADO'}
                </p>
              </div>
            </div>

            <div className="flex items-center gap-2">
              {getStatusBadge(selectedComprobante.status)}
            </div>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-4 gap-4 text-xs">
            <div className="p-3 bg-[color:var(--vtx-bgSubtle)] rounded-lg">
              <span className="font-bold text-[color:var(--vtx-textMuted)] uppercase block mb-1">Operador / Chofer</span>
              <p className="font-semibold">{selectedComprobante.driverFullName}</p>
              <p className="text-[color:var(--vtx-textMuted)] font-mono">{t('RFC:')} {selectedComprobante.driverRfc}</p>
              <p className="text-[color:var(--vtx-textMuted)]">Licencia: {selectedComprobante.driverFederalLicense}</p>
            </div>

            <div className="p-3 bg-[color:var(--vtx-bgSubtle)] rounded-lg">
              <span className="font-bold text-[color:var(--vtx-textMuted)] uppercase block mb-1">Equipo / Remolques</span>
              <p className="font-semibold">Tractor: {selectedComprobante.tractorUnitCode} ({selectedComprobante.tractorLicensePlate})</p>
              <p className="text-[color:var(--vtx-textMuted)] font-mono">Permiso SCT: {selectedComprobante.sctPermitNumber}</p>
              <p className="text-[color:var(--vtx-textMuted)]">
                Config: {selectedComprobante.vehicleConfigurationSat}
                {selectedComprobante.trailer1Code && ` | R1: ${selectedComprobante.trailer1Code}`}
                {selectedComprobante.trailer2Code && ` | R2: ${selectedComprobante.trailer2Code}`}
              </p>
            </div>

            <div className="p-3 bg-[color:var(--vtx-bgSubtle)] rounded-lg">
              <span className="font-bold text-[color:var(--vtx-textMuted)] uppercase block mb-1">Pólizas de Seguros</span>
              <p className="font-semibold">RC: {selectedComprobante.civilLiabilityInsurer}</p>
              <p className="text-[color:var(--vtx-textMuted)]">Póliza RC: {selectedComprobante.civilLiabilityPolicyNumber}</p>
              {selectedComprobante.environmentalPolicyNumber && (
                <p className="text-[color:var(--vtx-semanticOkText)] font-medium">Amb.: {selectedComprobante.environmentalPolicyNumber}</p>
              )}
              {selectedComprobante.cargoPolicyNumber && (
                <p className="text-[color:var(--vtx-semanticCryoText)]">Carga: {selectedComprobante.cargoPolicyNumber}</p>
              )}
            </div>

            <div className="p-3 bg-[color:var(--vtx-bgSubtle)] rounded-lg">
              <span className="font-bold text-[color:var(--vtx-textMuted)] uppercase block mb-1">Desglose Impuestos LIVA</span>
              <p className="text-[color:var(--vtx-textSecondary)]">Subtotal: ${selectedComprobante.subtotal.toFixed(2)}</p>
              <p className="text-[color:var(--vtx-textSecondary)]">IVA 16%: +${selectedComprobante.vatAmount.toFixed(2)}</p>
              <p className="text-[color:var(--vtx-textSecondary)]">Ret. LIVA 1-A 4%: -${selectedComprobante.vatRetentionAmount.toFixed(2)}</p>
              <p className="font-bold text-[color:var(--vtx-semanticCryoText)] mt-0.5">Total: ${selectedComprobante.totalAmount.toFixed(2)} {selectedComprobante.currency}</p>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};
