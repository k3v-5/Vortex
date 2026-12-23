import {
  Shirt,
  Package,
  Scissors,
  Shield,
  RotateCcw,
  Plus,
} from 'lucide-react';
import {
  VortexTabs,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexDataTable,
  type VortexDataTableColumn,
 useVortexI18n, } from '../../components/vortex';
import type {
  UniformTabType,
  UniformIssuanceOrderDto,
  UniformPpeItemDto,
  EmployeeUniformProfileDto,
  UniformInventoryItemDto,
  UniformReturnRecordDto,
  UniformPayrollChargeReportDto,
} from './employeeUniformTypes';

interface EmployeeUniformTabsProps {
  activeTab: UniformTabType;
  setActiveTab: (tab: UniformTabType) => void;
  orders: UniformIssuanceOrderDto[];
  items: UniformPpeItemDto[];
  profiles: EmployeeUniformProfileDto[];
  inventory: UniformInventoryItemDto[];
  returns: UniformReturnRecordDto[];
  payrollCharges: UniformPayrollChargeReportDto[];
  filteredOrders: UniformIssuanceOrderDto[];
  filteredItems: UniformPpeItemDto[];
  filteredProfiles: EmployeeUniformProfileDto[];
  orderColumns: VortexDataTableColumn<UniformIssuanceOrderDto>[];
  catalogColumns: VortexDataTableColumn<UniformPpeItemDto>[];
  profileColumns: VortexDataTableColumn<EmployeeUniformProfileDto>[];
  inventoryColumns: VortexDataTableColumn<UniformInventoryItemDto>[];
  returnColumns: VortexDataTableColumn<UniformReturnRecordDto>[];
  payrollChargeColumns: VortexDataTableColumn<UniformPayrollChargeReportDto>[];
  searchTerm: string;
  setSearchTerm: (term: string) => void;
  categoryFilter: string;
  setCategoryFilter: (category: string) => void;
  onOpenOrderModal: () => void;
  onOpenItemModal: () => void;
  onOpenProfileModal: () => void;
  onOpenReturnModal: () => void;
}

export function EmployeeUniformTabs({
  activeTab,
  setActiveTab,
  orders,
  items,
  profiles,
  inventory,
  returns,
  payrollCharges,
  filteredOrders,
  filteredItems,
  filteredProfiles,
  orderColumns,
  catalogColumns,
  profileColumns,
  inventoryColumns,
  returnColumns,
  payrollChargeColumns,
  searchTerm,
  setSearchTerm,
  categoryFilter,
  setCategoryFilter,
  onOpenOrderModal,
  onOpenItemModal,
  onOpenProfileModal,
  onOpenReturnModal,
}: EmployeeUniformTabsProps) {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row items-stretch sm:items-center justify-between gap-4 border-b border-[var(--vtx-borderDefault)] pb-2">
        <VortexTabs
          activeTab={activeTab}
          onChangeTab={(id) => setActiveTab(id as UniformTabType)}
          tabs={[
            { id: 'orders', label: 'Bitácora de Dotaciones', icon: Shirt, badge: orders.length },
            { id: 'catalog', label: 'Catálogo EPP & Normas', icon: Package, badge: items.length },
            { id: 'profiles', label: 'Matriz de Tallas', icon: Scissors, badge: profiles.length },
            { id: 'inventory', label: 'Stock en Patios', icon: Shield, badge: inventory.length },
            { id: 'returns', label: 'Devoluciones & Finiquito', icon: RotateCcw, badge: returns.length },
          ]}
        />

        <div className="flex items-center gap-2">
          {activeTab === 'orders' && (
            <VortexButton
              variant="primary"
              onClick={onOpenOrderModal}
              icon={Plus}
            >
              Nueva Dotación
            </VortexButton>
          )}

          {activeTab === 'catalog' && (
            <VortexButton
              variant="primary"
              onClick={onOpenItemModal}
              icon={Plus}
            >
              Nueva Prenda / EPP
            </VortexButton>
          )}

          {activeTab === 'profiles' && (
            <VortexButton
              variant="primary"
              onClick={onOpenProfileModal}
              icon={Plus}
            >
              Registrar / Editar Talla
            </VortexButton>
          )}

          {activeTab === 'returns' && (
            <VortexButton
              variant="danger"
              onClick={onOpenReturnModal}
              icon={Plus}
            >
              Acta de Devolución
            </VortexButton>
          )}
        </div>
      </div>

      <div className="flex flex-col sm:flex-row items-center gap-4 bg-[var(--vtx-bgSurface)] p-3 rounded-lg border border-[var(--vtx-borderDefault)]">
        <div className="flex-1 w-full">
          <VortexInput
            placeholder={t('Buscar por colaborador, número de nómina, folio o código de prenda...')}
            value={searchTerm}
            onChange={(val) => setSearchTerm(val)}
          />
        </div>

        {activeTab === 'catalog' && (
          <div className="w-full sm:w-64">
            <VortexSelect
              value={categoryFilter}
              onChange={(val) => setCategoryFilter(val)}
              options={[
                { value: '', label: 'Todas las Categorías' },
                { value: 'Camisa', label: 'Camisa' },
                { value: 'Pantalon', label: 'Pantalón' },
                { value: 'Calzado', label: 'Calzado (NOM-113)' },
                { value: 'ChalecoReflejante', label: 'Chaleco Reflejante (Seguridad / SCT)' },
                { value: 'ChamarraTermica', label: 'Chamarra Térmica Reefer' },
                { value: 'CascoProteccion', label: 'Casco de Protección' },
                { value: 'LentesSeguridad', label: 'Lentes de Seguridad' },
                { value: 'GuantesCarnaza', label: 'Guantes de Carnaza' },
              ]}
            />
          </div>
        )}
      </div>

      {activeTab === 'orders' && (
        <VortexDataTable
          columns={orderColumns}
          data={filteredOrders}
          emptyText="No se encontraron registros de dotaciones."
        />
      )}

      {activeTab === 'catalog' && (
        <VortexDataTable
          columns={catalogColumns}
          data={filteredItems}
          emptyText="No se encontraron prendas registradas en el catálogo."
        />
      )}

      {activeTab === 'profiles' && (
        <VortexDataTable
          columns={profileColumns}
          data={filteredProfiles}
          emptyText="No se encontraron perfiles de tallas antropométricas registrados."
        />
      )}

      {activeTab === 'inventory' && (
        <VortexDataTable
          columns={inventoryColumns}
          data={inventory}
          emptyText="No se encontraron registros de inventario en patios."
        />
      )}

      {activeTab === 'returns' && (
        <div className="space-y-6">
          <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] overflow-hidden shadow-sm">
            <div className="p-4 border-b border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgElevated)] flex items-center justify-between">
              <div>
                <h3 className="text-base font-bold text-[var(--vtx-textPrimary)]">Actas de Devolución & Finiquito de Uniformes</h3>
                <p className="text-xs text-[var(--vtx-textMuted)]">Control de devolución física en bajas y aplicación de política de retención patrimonial Seguridad</p>
              </div>
            </div>
            <VortexDataTable
              columns={returnColumns}
              data={returns}
              emptyText="No se han registrado devoluciones de prendas."
            />
          </div>

          <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] overflow-hidden shadow-sm">
            <div className="p-4 border-b border-[var(--vtx-borderDefault)] bg-[var(--vtx-semanticCritBg)] flex items-center justify-between">
              <div>
                <h3 className="text-base font-bold text-[var(--vtx-semanticCritText)]">Reporte de Descuentos por Prendas No Devueltas o Dañadas</h3>
                <p className="text-xs text-[var(--vtx-semanticCritText)]">Deducciones aplicables al finiquito laboral o nómina corriente</p>
              </div>
            </div>
            <VortexDataTable
              columns={payrollChargeColumns}
              data={payrollCharges}
              emptyText="Cero deducciones pendientes en nómina."
            />
          </div>
        </div>
      )}
    </div>
  );
}
