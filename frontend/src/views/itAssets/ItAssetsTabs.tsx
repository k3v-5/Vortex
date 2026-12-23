import React from 'react';
import {
  VortexButton,
  VortexBlockShell,
  VortexStatusBadge,
  VortexInput,
  VortexDataTable,
  VortexCopyChip,
 useVortexI18n, } from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import {
  ComputerAssetDto,
  ComputerAccessoryDto,
  ComputerAssignmentDto,
  VehicleTechAccessoryDto,
  AssetInvoiceRecordDto,
  DigitalFileVaultItemDto,
  SystemSecurityTokenDto,
} from '../../types/modular-engine';
import { ItAssetsTabId } from './types';
import {
  Monitor,
  Truck,
  PlusCircle,
  Search,
  CheckCircle2,
  AlertTriangle,
  UserCheck,
  UploadCloud,
  ShieldCheck,
  Key,
} from 'lucide-react';

interface ItAssetsTabsProps {
  activeTab: ItAssetsTabId;
  // Computers
  computerSearch: string;
  setComputerSearch: (val: string) => void;
  filteredComputers: ComputerAssetDto[];
  computerColumns: VortexDataTableColumn<ComputerAssetDto>[];
  onOpenComputerModal: () => void;

  // Accessories
  accessoryTypeFilter: string;
  setAccessoryTypeFilter: (val: string) => void;
  filteredAccessories: ComputerAccessoryDto[];
  onOpenAccessoryModal: () => void;

  // Assignments
  assignments: ComputerAssignmentDto[];
  assignmentColumns: VortexDataTableColumn<ComputerAssignmentDto>[];
  onOpenAssignModal: () => void;

  // Vehicle Tech
  vehicleTech: VehicleTechAccessoryDto[];
  onOpenVehicleTechModal: () => void;

  // Invoices
  invoices: AssetInvoiceRecordDto[];
  invoiceColumns: VortexDataTableColumn<AssetInvoiceRecordDto>[];
  onOpenInvoiceModal: () => void;

  // Vault & Tokens
  vaultFiles: DigitalFileVaultItemDto[];
  vaultColumns: VortexDataTableColumn<DigitalFileVaultItemDto>[];
  onOpenVaultModal: () => void;
  onOpenTokenModal: () => void;
  tokenValidateKey: string;
  setTokenValidateKey: (val: string) => void;
  tokenValidationStatus: string | null;
  securityTokenResult: SystemSecurityTokenDto | null;
  handleValidateSecurityToken: () => void;
}

export const ItAssetsTabs: React.FC<ItAssetsTabsProps> = ({
  activeTab,
  computerSearch,
  setComputerSearch,
  filteredComputers,
  computerColumns,
  onOpenComputerModal,
  accessoryTypeFilter,
  setAccessoryTypeFilter,
  filteredAccessories,
  onOpenAccessoryModal,
  assignments,
  assignmentColumns,
  onOpenAssignModal,
  vehicleTech,
  onOpenVehicleTechModal,
  invoices,
  invoiceColumns,
  onOpenInvoiceModal,
  vaultFiles,
  vaultColumns,
  onOpenVaultModal,
  onOpenTokenModal,
  tokenValidateKey,
  setTokenValidateKey,
  tokenValidationStatus,
  securityTokenResult,
  handleValidateSecurityToken,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {activeTab === 'equipos_computo' && (
        <VortexBlockShell
          title={t('Inventario Maestro de Equipos Informáticos, Laptops y Servidores')}
          headerExtra={
            <VortexButton
              variant="primary"
              icon={PlusCircle}
              onClick={onOpenComputerModal}
            >
              Nuevo Equipo
            </VortexButton>
          }
        >
          <div className="flex flex-col md:flex-row gap-4 mb-4 justify-between">
            <div className="flex-1 max-w-md">
              <VortexInput
                placeholder={t('Filtrar por serie, marca, modelo o hostname...')}
                value={computerSearch}
                onChange={(val) => setComputerSearch(val)}
                leadingIcon={Search}
              />
            </div>
            <span className="text-xs text-[var(--vtx-textSecondary)] self-center">
              
              {t('Mostrando')} {filteredComputers.length} equipos
            </span>
          </div>

          <VortexDataTable
            columns={computerColumns}
            data={filteredComputers}
            emptyText="No hay registros que coincidan con el criterio de búsqueda o el inventario está vacío."
          />
        </VortexBlockShell>
      )}

      {activeTab === 'perifericos_accesorios' && (
        <VortexBlockShell
          title={t('Catálogo de Periféricos, Monitores y Accesorios de Estación')}
          headerExtra={
            <VortexButton
              variant="primary"
              icon={PlusCircle}
              onClick={onOpenAccessoryModal}
            >
              Nuevo Accesorio
            </VortexButton>
          }
        >
          <div className="flex gap-2 mb-4 overflow-x-auto pb-2">
            {['', 'MONITOR', 'DOCKING_STATION', 'DIADEMA', 'TECLADO_MOUSE', 'IMPRESORA_ETIQUETAS'].map((cat) => (
              <VortexButton
                key={cat}
                size="xs"
                variant={accessoryTypeFilter === cat ? 'primary' : 'ghost'}
                onClick={() => setAccessoryTypeFilter(cat)}
              >
                {cat === '' ? 'Todos los tipos' : cat}
              </VortexButton>
            ))}
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {filteredAccessories.map((acc) => (
              <div
                key={acc.id}
                className="p-4 border border-[var(--vtx-borderDefault)] rounded bg-[var(--vtx-bgSubtle)] space-y-2"
              >
                <div className="flex items-start justify-between">
                  <div className="flex items-center gap-2">
                    <Monitor className="w-5 h-5 text-[var(--vtx-accentPrimary)]" />
                    <div>
                      <div className="font-semibold text-sm">
                        {acc.brand} {acc.model}
                      </div>
                      <div className="text-xs text-[var(--vtx-textSecondary)]">{acc.accessoryType}</div>
                    </div>
                  </div>
                  <VortexStatusBadge status={acc.status} />
                </div>
                <div className="text-xs space-y-1 pt-2 border-t border-[var(--vtx-borderDefault)]">
                  <div className="flex justify-between">
                    <span className="text-[var(--vtx-textSecondary)]">{t('Serie:')}</span>
                    <span className="font-mono">{acc.serialNumber || 'N/A'}</span>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-[var(--vtx-textSecondary)]">Valor Comercial:</span>
                    <span className="font-semibold">
                      ${acc.commercialValue.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN
                    </span>
                  </div>
                </div>
              </div>
            ))}
          </div>
        </VortexBlockShell>
      )}

      {activeTab === 'responsivas_asignaciones' && (
        <VortexBlockShell
          title={t('Historial de Asignaciones y Responsivas de TI a Colaboradores')}
          headerExtra={
            <VortexButton
              variant="primary"
              icon={UserCheck}
              onClick={onOpenAssignModal}
            >
              Nueva Asignación
            </VortexButton>
          }
        >
          <VortexDataTable
            columns={assignmentColumns}
            data={assignments}
            emptyText="No hay asignaciones registradas."
          />
        </VortexBlockShell>
      )}

      {activeTab === 'accesorios_vehiculares' && (
        <VortexBlockShell
          title={t('Equipamiento Tecnológico y Telemetría Instalada en Flota Vehicular')}
          headerExtra={
            <VortexButton
              variant="primary"
              icon={PlusCircle}
              onClick={onOpenVehicleTechModal}
            >
              Instalar en Unidad
            </VortexButton>
          }
        >
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {vehicleTech.map((vt) => (
              <div
                key={vt.id}
                className="p-4 border border-[var(--vtx-borderDefault)] rounded bg-[var(--vtx-bgSubtle)] space-y-2"
              >
                <div className="flex justify-between items-start">
                  <div className="flex items-center gap-2">
                    <Truck className="w-5 h-5 text-[var(--vtx-accentPrimary)]" />
                    <div>
                      <div className="font-semibold text-sm">{t('Unidad')} {vt.unitCode}</div>
                      <div className="text-xs text-[var(--vtx-textSecondary)]">{vt.accessoryType}</div>
                    </div>
                  </div>
                  <VortexStatusBadge status={vt.status} />
                </div>
                <div className="text-xs space-y-1 pt-2 border-t border-[var(--vtx-borderDefault)]">
                  <div className="flex justify-between">
                    <span className="text-[var(--vtx-textSecondary)]">No. Serie:</span>
                    <span className="font-mono font-medium">{vt.serialNumber}</span>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-[var(--vtx-textSecondary)]">IMEI / MAC:</span>
                    <span className="font-mono">{vt.imeiOrMacAddress}</span>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-[var(--vtx-textSecondary)]">Instalación:</span>
                    <span>{new Date(vt.installationDate).toLocaleDateString('es-MX')}</span>
                  </div>
                </div>
              </div>
            ))}
          </div>
        </VortexBlockShell>
      )}

      {activeTab === 'facturacion_activos' && (
        <VortexBlockShell
          title="Pólizas y Facturas de Compra de Activos y Equipamiento Informático"
          headerExtra={
            <VortexButton
              variant="primary"
              icon={PlusCircle}
              onClick={onOpenInvoiceModal}
            >
              
              {t('Registrar Factura')}
            </VortexButton>
          }
        >
          <VortexDataTable
            columns={invoiceColumns}
            data={invoices}
            emptyText="No hay facturas registradas."
          />
        </VortexBlockShell>
      )}

      {activeTab === 'boveda_tokens' && (
        <div className="space-y-6">
          <VortexBlockShell
            title={t('Generación y Validación de Tokens Criptográficos de Seguridad (Auditoría / HMAC)')}
            headerExtra={
              <VortexButton
                variant="primary"
                icon={Key}
                onClick={onOpenTokenModal}
              >
                Generar Token
              </VortexButton>
            }
          >
            <div className="p-4 bg-[var(--vtx-bgSubtle)] border border-[var(--vtx-borderDefault)] rounded space-y-4">
              <div className="flex flex-col md:flex-row gap-4 items-end">
                <div className="flex-1">
                  <VortexInput
                    label="Validar Clave Token Criptográfica"
                    value={tokenValidateKey}
                    onChange={(val) => setTokenValidateKey(val)}
                    placeholder="VTX-SEC-..."
                  />
                </div>
                <VortexButton variant="secondary" icon={ShieldCheck} onClick={handleValidateSecurityToken}>
                  Verificar Validez
                </VortexButton>
              </div>

              {tokenValidationStatus === 'VALID' && (
                <div className="p-3 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)] rounded text-xs flex items-center gap-2">
                  <CheckCircle2 className="w-4 h-4" />
                  El token es 100% válido, no ha sido revocado y cumple con las políticas de seguridad criptográfica.
                </div>
              )}
              {tokenValidationStatus === 'INVALID' && (
                <div className="p-3 bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)] rounded text-xs flex items-center gap-2">
                  <AlertTriangle className="w-4 h-4" />
                  El token es inválido, ha expirado o el propósito solicitado no coincide.
                </div>
              )}

              {securityTokenResult && (
                <div className="p-3 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded text-xs space-y-1">
                  <div className="flex justify-between items-center">
                    <span className="font-semibold text-[var(--vtx-semanticOkText)]">Token Generado Recientemente:</span>
                    <VortexCopyChip value={securityTokenResult.tokenKey} />
                  </div>
                  <div className="font-mono text-xs">{securityTokenResult.tokenKey}</div>
                  <div className="text-[var(--vtx-textSecondary)]">
                    Expira: {new Date(securityTokenResult.expiresAtUtc).toLocaleString('es-MX')}
                  </div>
                </div>
              )}
            </div>
          </VortexBlockShell>

          <VortexBlockShell
            title={t('Bóveda Digital de Archivos y Metadatos de Activos')}
            headerExtra={
              <VortexButton
                variant="secondary"
                icon={UploadCloud}
                onClick={onOpenVaultModal}
              >
                Cargar Archivo a Bóveda
              </VortexButton>
            }
          >
            <VortexDataTable
              columns={vaultColumns}
              data={vaultFiles}
              emptyText="No hay archivos en la bóveda digital."
            />
          </VortexBlockShell>
        </div>
      )}
    </>
  );
};
