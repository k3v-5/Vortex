import { useState, useMemo } from 'react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { RefreshCw, Building, CheckCircle } from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import type {
  EmployeeUniformViewProps,
  UniformTabType,
  UniformPpeItemDto,
} from './employeeUniformTypes';
import { useEmployeeUniformData } from './useEmployeeUniformData';
import { useEmployeeUniformOperations } from './useEmployeeUniformOperations';
import {
  getOrderColumns,
  getCatalogColumns,
  getProfileColumns,
  getInventoryColumns,
  getReturnColumns,
  getPayrollChargeColumns,
  getModalDetailColumns,
} from './employeeUniformColumns';
import { EmployeeUniformSummaryCards } from './EmployeeUniformSummaryCards';
import { EmployeeUniformTabs } from './EmployeeUniformTabs';
import { ItemModal, ProfileModal } from './EmployeeUniformItemAndProfileModals';
import { OrderCreateModal, OrderDetailModal } from './EmployeeUniformOrderModals';
import { EmployeeUniformReturnModal } from './EmployeeUniformReturnModal';

export function EmployeeUniformView({ companyId }: EmployeeUniformViewProps) {
  const { t } = useVortexI18n();
  const { user, availableCompanies } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(() => {
    if (companyId) return companyId;
    const active = getActiveCompanyId();
    if (active) return active;
    if (availableCompanies && availableCompanies.length > 0) return availableCompanies[0].id;
    return 1;
  });

  const [activeTab, setActiveTab] = useState<UniformTabType>('orders');
  const [searchTerm, setSearchTerm] = useState<string>('');
  const [categoryFilter, setCategoryFilter] = useState<string>('');

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const companySelectOptions = useMemo(() => {
    if (!availableCompanies || availableCompanies.length === 0) {
      return [{ value: String(selectedCompanyId), label: `Empresa ${selectedCompanyId}` }];
    }
    return availableCompanies.map((c) => ({
      value: String(c.id),
      label: `${c.id} - ${c.name || `Empresa ${c.id}`}`,
    }));
  }, [availableCompanies, selectedCompanyId]);

  const activeCompanyName = useMemo(() => {
    const match = companySelectOptions.find((c) => c.value === String(selectedCompanyId));
    return match ? match.label : `Empresa ${selectedCompanyId}`;
  }, [companySelectOptions, selectedCompanyId]);

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  const {
    loading,
    notification,
    showNotification,
    metrics,
    items,
    profiles,
    orders,
    returns,
    inventory,
    payrollCharges,
    loadData,
  } = useEmployeeUniformData(selectedCompanyId);

  const ops = useEmployeeUniformOperations({
    selectedCompanyId,
    items,
    loadData,
    showNotification,
  });

  const handleEditItem = (item: UniformPpeItemDto) => {
    ops.setEditingItem(item);
    ops.setItemForm({
      itemCode: item.itemCode,
      name: item.name,
      category: item.category,
      standardNorm: item.standardNorm,
      unitCost: item.unitCost,
      replacementCycleMonths: item.replacementCycleMonths,
      isMandatoryReturnOnSeparation: item.isMandatoryReturnOnSeparation,
      stockQuantity: item.stockQuantity,
      reorderPoint: item.reorderPoint,
      yardLocation: item.yardLocation,
      companyId: selectedCompanyId,
    });
    ops.setShowItemModal(true);
  };

  const handleOpenNewItem = () => {
    ops.setEditingItem(null);
    ops.setItemForm({
      itemCode: '',
      name: '',
      category: 'Camisa',
      standardNorm: 'NOM-017-STPS',
      unitCost: 0,
      replacementCycleMonths: 6,
      isMandatoryReturnOnSeparation: true,
      stockQuantity: 0,
      reorderPoint: 0,
      yardLocation: '',
      companyId: selectedCompanyId,
    });
    ops.setShowItemModal(true);
  };

  const orderColumns = useMemo(
    () => getOrderColumns((order) => ops.setSelectedOrderDetails(order)),
    [ops]
  );
  const catalogColumns = useMemo(() => getCatalogColumns(handleEditItem), [selectedCompanyId]);
  const profileColumns = useMemo(() => getProfileColumns(), []);
  const inventoryColumns = useMemo(() => getInventoryColumns(), []);
  const returnColumns = useMemo(() => getReturnColumns(), []);
  const payrollChargeColumns = useMemo(() => getPayrollChargeColumns(), []);
  const modalDetailColumns = useMemo(() => getModalDetailColumns(), []);

  const filteredOrders = useMemo(() => {
    return orders.filter(
      (o) =>
        o.employeeName.toLowerCase().includes(searchTerm.toLowerCase()) ||
        o.employeeNumber.toLowerCase().includes(searchTerm.toLowerCase()) ||
        o.folio.toLowerCase().includes(searchTerm.toLowerCase())
    );
  }, [orders, searchTerm]);

  const filteredItems = useMemo(() => {
    return items.filter((it) => {
      const matchesSearch =
        it.name.toLowerCase().includes(searchTerm.toLowerCase()) ||
        it.itemCode.toLowerCase().includes(searchTerm.toLowerCase()) ||
        it.standardNorm.toLowerCase().includes(searchTerm.toLowerCase());
      const matchesCat = categoryFilter ? it.category === categoryFilter : true;
      return matchesSearch && matchesCat;
    });
  }, [items, searchTerm, categoryFilter]);

  const filteredProfiles = useMemo(() => {
    return profiles.filter(
      (p) =>
        p.employeeName.toLowerCase().includes(searchTerm.toLowerCase()) ||
        p.employeeNumber.toLowerCase().includes(searchTerm.toLowerCase()) ||
        p.department.toLowerCase().includes(searchTerm.toLowerCase())
    );
  }, [profiles, searchTerm]);

  return (
    <PermissionGuard screenKey="Master.UniformissuanceorderManagement">
      <VortexBlockShell
        blockId="blk-employeeuniform"
        code="PAY-09"
        title={t('Dotación de Uniformes, EPP y Control Antropométrico')}
        subtitle="Nómina y Almacén · Registro de tallas, dotación de equipo, control de inventario y actas de devolución"
        businessRulesKey="Payroll.EmployeeUniform"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(selectedCompanyId)}
                  onChange={(val) => handleCompanyChange(Number(val))}
                  options={companySelectOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{activeCompanyName}</span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              onClick={loadData}
              loading={loading}
              icon={RefreshCw}
            >
              
              {t('Refrescar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {notification?.type === 'error' && (
            <VortexErrorState
              title={t('Error en Uniformes y EPP')}
              message={notification.message}
              onRetry={loadData}
            />
          )}

          {notification?.type === 'success' && (
            <div className="p-4 rounded-lg flex items-center gap-3 text-sm font-medium bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]">
              <CheckCircle className="h-5 w-5 text-[var(--vtx-semanticOkText)]" />
              <span>{notification.message}</span>
            </div>
          )}

          <EmployeeUniformSummaryCards
            metrics={metrics}
            items={items}
            profiles={profiles}
            orders={orders}
            inventory={inventory}
          />

          <EmployeeUniformTabs
            activeTab={activeTab}
            setActiveTab={setActiveTab}
            orders={orders}
            items={items}
            profiles={profiles}
            inventory={inventory}
            returns={returns}
            payrollCharges={payrollCharges}
            filteredOrders={filteredOrders}
            filteredItems={filteredItems}
            filteredProfiles={filteredProfiles}
            orderColumns={orderColumns}
            catalogColumns={catalogColumns}
            profileColumns={profileColumns}
            inventoryColumns={inventoryColumns}
            returnColumns={returnColumns}
            payrollChargeColumns={payrollChargeColumns}
            searchTerm={searchTerm}
            setSearchTerm={setSearchTerm}
            categoryFilter={categoryFilter}
            setCategoryFilter={setCategoryFilter}
            onOpenOrderModal={() => ops.setShowOrderModal(true)}
            onOpenItemModal={handleOpenNewItem}
            onOpenProfileModal={() => ops.setShowProfileModal(true)}
            onOpenReturnModal={() => ops.setShowReturnModal(true)}
          />

          <ItemModal
            isOpen={ops.showItemModal}
            editingItem={ops.editingItem}
            onClose={() => ops.setShowItemModal(false)}
            onSubmit={ops.handleSaveItem}
            form={ops.itemForm}
            setForm={ops.setItemForm}
          />

          <ProfileModal
            isOpen={ops.showProfileModal}
            onClose={() => ops.setShowProfileModal(false)}
            onSubmit={ops.handleSaveProfile}
            form={ops.profileForm}
            setForm={ops.setProfileForm}
          />

          <OrderCreateModal
            isOpen={ops.showOrderModal}
            onClose={() => ops.setShowOrderModal(false)}
            onSubmit={ops.handleCreateOrder}
            form={ops.orderForm}
            setForm={ops.setOrderForm}
            items={items}
            onAddItem={ops.addItemToOrder}
            onRemoveItem={ops.removeItemFromOrder}
          />

          <OrderDetailModal
            order={ops.selectedOrderDetails}
            onClose={() => ops.setSelectedOrderDetails(null)}
            detailColumns={modalDetailColumns}
          />

          <EmployeeUniformReturnModal
            isOpen={ops.showReturnModal}
            onClose={() => ops.setShowReturnModal(false)}
            onSubmit={ops.handleCreateReturn}
            form={ops.returnForm}
            setForm={ops.setReturnForm}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
}
