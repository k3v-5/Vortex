import React from 'react';
import {
  Smartphone,
  Cpu,
  FileCheck2,
  Wifi,
  Headphones,
  Search,
  Plus,
} from 'lucide-react';
import {
  VortexTabs,
  VortexInput,
  VortexSelect,
  VortexButton,
  VortexDataTable,
  VortexDataTableColumn,
 useVortexI18n, } from '../../components/vortex';
import type {
  MobileTelephonyDeviceDto,
  MobileTelephonySimChipDto,
  MobileTelephonyAssignmentDto,
  MobileTelephonyDataPlanDto,
  MobileTelephonyCorporateAccountDto,
  MobileTelephonyAccessoryDto,
} from '../../types/modular-engine';
import type { MobileTelephonyTabId } from './types';

interface MobileTelephonyTabsProps {
  activeTab: MobileTelephonyTabId;
  setActiveTab: (tab: MobileTelephonyTabId) => void;
  devices: MobileTelephonyDeviceDto[];
  chips: MobileTelephonySimChipDto[];
  assignments: MobileTelephonyAssignmentDto[];
  plans: MobileTelephonyDataPlanDto[];
  accounts: MobileTelephonyCorporateAccountDto[];
  accessories: MobileTelephonyAccessoryDto[];

  deviceSearch: string;
  setDeviceSearch: (val: string) => void;
  deviceStatusFilter: string;
  setDeviceStatusFilter: (val: string) => void;
  deviceTypeFilter: string;
  setDeviceTypeFilter: (val: string) => void;
  filteredDevices: MobileTelephonyDeviceDto[];
  deviceColumns: VortexDataTableColumn<MobileTelephonyDeviceDto>[];
  setShowCreateDeviceModal: (show: boolean) => void;

  chipSearch: string;
  setChipSearch: (val: string) => void;
  chipCarrierFilter: string;
  setChipCarrierFilter: (val: string) => void;
  chipStatusFilter: string;
  setChipStatusFilter: (val: string) => void;
  filteredChips: MobileTelephonySimChipDto[];
  chipColumns: VortexDataTableColumn<MobileTelephonySimChipDto>[];
  setShowCreateChipModal: (show: boolean) => void;

  assignmentSearch: string;
  setAssignmentSearch: (val: string) => void;
  assignmentStatusFilter: string;
  setAssignmentStatusFilter: (val: string) => void;
  filteredAssignments: MobileTelephonyAssignmentDto[];
  assignmentColumns: VortexDataTableColumn<MobileTelephonyAssignmentDto>[];
  setShowCreateAssignmentModal: (show: boolean) => void;

  setShowCreatePlanModal: (show: boolean) => void;
  setShowCreateAccountModal: (show: boolean) => void;

  accessoryColumns: VortexDataTableColumn<MobileTelephonyAccessoryDto>[];
  setShowCreateAccessoryModal: (show: boolean) => void;
}

export const MobileTelephonyTabs: React.FC<MobileTelephonyTabsProps> = ({
  activeTab,
  setActiveTab,
  devices,
  chips,
  assignments,
  plans,
  accounts,
  accessories,
  deviceSearch,
  setDeviceSearch,
  deviceStatusFilter,
  setDeviceStatusFilter,
  deviceTypeFilter,
  setDeviceTypeFilter,
  filteredDevices,
  deviceColumns,
  setShowCreateDeviceModal,
  chipSearch,
  setChipSearch,
  chipCarrierFilter,
  setChipCarrierFilter,
  chipStatusFilter,
  setChipStatusFilter,
  filteredChips,
  chipColumns,
  setShowCreateChipModal,
  assignmentSearch,
  setAssignmentSearch,
  assignmentStatusFilter,
  setAssignmentStatusFilter,
  filteredAssignments,
  assignmentColumns,
  setShowCreateAssignmentModal,
  setShowCreatePlanModal,
  setShowCreateAccountModal,
  accessoryColumns,
  setShowCreateAccessoryModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="bg-[var(--vtx-bgSurface)] rounded-xl shadow-sm border border-[var(--vtx-borderDefault)] overflow-hidden">
      <div className="px-6 pt-3 bg-[var(--vtx-bgElevated)]">
        <VortexTabs
          activeTab={activeTab}
          onChange={(tabId) => setActiveTab(tabId as MobileTelephonyTabId)}
          tabs={[
            { id: 'devices', label: 'Dispositivos', icon: Smartphone, badge: devices.length },
            { id: 'chips', label: 'Chips SIM & Líneas', icon: Cpu, badge: chips.length },
            { id: 'assignments', label: 'Asignaciones & Resguardos', icon: FileCheck2, badge: assignments.length },
            { id: 'plans', label: 'Planes & Cuentas', icon: Wifi, badge: plans.length + accounts.length },
            { id: 'accessories', label: 'Accesorios', icon: Headphones, badge: accessories.length },
          ]}
        />
      </div>

      {activeTab === 'devices' && (
        <div className="p-6 space-y-4">
          <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
            <div className="flex items-center gap-3 flex-1 max-w-lg">
              <div className="flex-1">
                <VortexInput
                  placeholder={t('Buscar por marca, modelo, IMEI o serie...')}
                  value={deviceSearch}
                  onChange={setDeviceSearch}
                  leadingIcon={Search}
                />
              </div>
              <VortexSelect
                value={deviceStatusFilter}
                onChange={setDeviceStatusFilter}
                options={[
                  { value: '', label: 'Todos los Estatus' },
                  { value: 'DISPONIBLE', label: 'DISPONIBLE' },
                  { value: 'ASIGNADO', label: 'ASIGNADO' },
                  { value: 'EN_REPARACION', label: 'EN REPARACIÓN' },
                  { value: 'EXTRAVIO_ROBO', label: 'EXTRAVIADO/ROBO' },
                  { value: 'BAJA_SCRAP', label: 'BAJA SCRAP' },
                ]}
              />
              <VortexSelect
                value={deviceTypeFilter}
                onChange={setDeviceTypeFilter}
                options={[
                  { value: '', label: 'Todos los Tipos' },
                  { value: 'SMARTPHONE', label: 'Smartphone' },
                  { value: 'TABLET', label: 'Tablet' },
                  { value: 'RUGGED_TERMINAL', label: 'Terminal Rugerizada / Handheld' },
                  { value: 'GPS_DONGLE', label: 'Dongle GPS' },
                ]}
              />
            </div>

            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowCreateDeviceModal(true)}
            >
              Registrar Dispositivo
            </VortexButton>
          </div>

          <VortexDataTable
            data={filteredDevices}
            columns={deviceColumns}
            emptyMessage="No se encontraron dispositivos móviles registrados con los criterios seleccionados."
          />
        </div>
      )}

      {activeTab === 'chips' && (
        <div className="p-6 space-y-4">
          <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
            <div className="flex items-center gap-3 flex-1 max-w-lg">
              <div className="flex-1">
                <VortexInput
                  placeholder={t('Buscar por teléfono o ICCID...')}
                  value={chipSearch}
                  onChange={setChipSearch}
                  leadingIcon={Search}
                />
              </div>
              <VortexSelect
                value={chipCarrierFilter}
                onChange={setChipCarrierFilter}
                options={[
                  { value: '', label: 'Todos los Carriers' },
                  { value: 'TELCEL', label: 'TELCEL' },
                  { value: 'ATT', label: 'AT&T' },
                  { value: 'MOVISTAR', label: 'MOVISTAR' },
                  { value: 'VERIZON', label: 'VERIZON' },
                ]}
              />
              <VortexSelect
                value={chipStatusFilter}
                onChange={setChipStatusFilter}
                options={[
                  { value: '', label: 'Todos los Estatus' },
                  { value: 'DISPONIBLE', label: 'DISPONIBLE' },
                  { value: 'ASIGNADO', label: 'ASIGNADO' },
                  { value: 'SUSPENDIDO_TEMPORAL', label: 'SUSPENDIDO' },
                  { value: 'CANCELADO_BAJA', label: 'CANCELADO' },
                ]}
              />
            </div>

            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowCreateChipModal(true)}
            >
              Registrar Tarjeta SIM
            </VortexButton>
          </div>

          <VortexDataTable
            data={filteredChips}
            columns={chipColumns}
            emptyMessage="No se encontraron tarjetas SIM registradas."
          />
        </div>
      )}

      {activeTab === 'assignments' && (
        <div className="p-6 space-y-4">
          <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
            <div className="flex items-center gap-3 flex-1 max-w-lg">
              <div className="flex-1">
                <VortexInput
                  placeholder={t('Buscar por Folio, Operador, Unidad o Dispositivo...')}
                  value={assignmentSearch}
                  onChange={setAssignmentSearch}
                  leadingIcon={Search}
                />
              </div>
              <VortexSelect
                value={assignmentStatusFilter}
                onChange={setAssignmentStatusFilter}
                options={[
                  { value: '', label: 'Todos los Estatus' },
                  { value: 'ACTIVO', label: 'ACTIVO' },
                  { value: 'DEVUELTO', label: 'DEVUELTO' },
                  { value: 'EXTRAVIADO_ROBADO', label: 'EXTRAVIADO/ROBADO' },
                  { value: 'DANADO_REPARACION', label: 'DAÑADO' },
                ]}
              />
            </div>

            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowCreateAssignmentModal(true)}
            >
              Nueva Asignación de Telefonía
            </VortexButton>
          </div>

          <VortexDataTable
            data={filteredAssignments}
            columns={assignmentColumns}
            emptyMessage="No se encontraron registros de asignaciones de telefonía."
          />
        </div>
      )}

      {activeTab === 'plans' && (
        <div className="p-6 space-y-6">
          <div>
            <div className="flex items-center justify-between mb-4">
              <div>
                <h3 className="text-base font-bold text-[var(--vtx-textPrimary)]">Planes Tarifarios de Datos Móviles</h3>
                <p className="text-xs text-[var(--vtx-textMuted)]">Paquetes de navegación y voz contratados con carriers para operadores y terminales</p>
              </div>
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => setShowCreatePlanModal(true)}
              >
                Nuevo Plan
              </VortexButton>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
              {plans.map((p) => (
                <div key={p.id} className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 shadow-sm space-y-3">
                  <div className="flex items-center justify-between">
                    <span className="font-bold text-[var(--vtx-textPrimary)] text-sm">{p.planName}</span>
                    <span className="text-xs font-semibold px-2 py-0.5 rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">Tarifario</span>
                  </div>
                  <div className="text-2xl font-black text-[var(--vtx-textPrimary)]">
                    {p.includedDataGigabytes} <span className="text-xs font-normal text-[var(--vtx-textMuted)]">GB / Mes</span>
                  </div>
                  <div className="text-xs text-[var(--vtx-textSecondary)] space-y-1">
                    <div>Renta Mensual: <span className="font-semibold text-[var(--vtx-textPrimary)]">${p.monthlyRentPrice.toFixed(2)} MXN</span></div>
                    <div>Voz/Minutos: <span className="font-semibold">{p.includedMinutesAllCarriers}</span> | Redes: <span className="font-semibold">{p.isUnlimitedSocialMedia ? 'Ilimitadas' : 'Limitadas'}</span></div>
                    <div>SMS: <span className="font-semibold">{p.includedSms}</span></div>
                  </div>
                  <div className="pt-2 border-t border-[var(--vtx-borderDefault)] flex items-center justify-between text-xs text-[var(--vtx-textMuted)]">
                    <span>ID: #{p.id}</span>
                    <span className="text-[var(--vtx-semanticOkText)] font-semibold">{p.status}</span>
                  </div>
                </div>
              ))}
            </div>
          </div>

          <div className="pt-6 border-t border-[var(--vtx-borderDefault)]">
            <div className="flex items-center justify-between mb-4">
              <div>
                <h3 className="text-base font-bold text-[var(--vtx-textPrimary)]">Cuentas Corporativas & Carriers</h3>
                <p className="text-xs text-[var(--vtx-textMuted)]">Contratos maestros y subcuentas asignadas con carriers autorizados</p>
              </div>
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => setShowCreateAccountModal(true)}
              >
                
                {t('Nueva Cuenta')}
              </VortexButton>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              {accounts.map((ac) => (
                <div key={ac.id} className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 shadow-sm flex items-start justify-between">
                  <div className="space-y-1">
                    <div className="flex items-center gap-2">
                      <span className="text-xs font-mono font-bold bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] px-2 py-0.5 rounded">{ac.accountNumber}</span>
                      {ac.isParentAccount && (
                        <span className="text-[10px] font-bold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] px-1.5 py-0.5 rounded">Cuenta Maestra</span>
                      )}
                    </div>
                    <h4 className="font-bold text-[var(--vtx-textPrimary)] text-sm mt-1">{ac.accountDescription}</h4>
                    <div className="text-xs text-[var(--vtx-textMuted)]">Carrier: <span className="font-semibold text-[var(--vtx-textSecondary)]">{ac.carrierName}</span></div>
                    <div className="text-xs text-[var(--vtx-textMuted)]">Límite de Crédito: <span className="font-semibold text-[var(--vtx-textPrimary)]">${ac.creditLimitAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN</span></div>
                  </div>
                  <span className="text-xs font-semibold px-2 py-0.5 rounded bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">{ac.status}</span>
                </div>
              ))}
            </div>
          </div>
        </div>
      )}

      {activeTab === 'accessories' && (
        <div className="p-6 space-y-4">
          <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
            <div>
              <h3 className="text-base font-bold text-[var(--vtx-textPrimary)]">Accesorios & Consumibles de Telefonía</h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">Cargadores 12V de tractocamión, fundas de uso rudo anti-impacto y soportes antivibración</p>
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowCreateAccessoryModal(true)}
            >
              Registrar Accesorio
            </VortexButton>
          </div>

          <VortexDataTable
            data={accessories}
            columns={accessoryColumns}
            emptyMessage="No hay accesorios registrados en inventario."
          />
        </div>
      )}
    </div>
  );
};
