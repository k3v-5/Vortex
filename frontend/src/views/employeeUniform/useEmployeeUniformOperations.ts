import { useState, useCallback, useEffect, FormEvent } from 'react';
import { api } from '../../api/client';
import type {
  UniformPpeItemDto,
  CreateUniformPpeItemRequest,
  UpdateUniformPpeItemRequest,
  SaveEmployeeUniformProfileRequest,
  CreateUniformIssuanceOrderRequest,
  CreateUniformReturnRecordRequest,
  UniformIssuanceOrderDto,
  OrderFormState,
  ReturnFormState,
} from './employeeUniformTypes';

interface UseEmployeeUniformOperationsProps {
  selectedCompanyId: number;
  items: UniformPpeItemDto[];
  loadData: () => Promise<void>;
  showNotification: (message: string, type: 'success' | 'error') => void;
}

export function useEmployeeUniformOperations({
  selectedCompanyId,
  items,
  loadData,
  showNotification,
}: UseEmployeeUniformOperationsProps) {
  const [showItemModal, setShowItemModal] = useState<boolean>(false);
  const [editingItem, setEditingItem] = useState<UniformPpeItemDto | null>(null);
  const [showProfileModal, setShowProfileModal] = useState<boolean>(false);
  const [showOrderModal, setShowOrderModal] = useState<boolean>(false);
  const [showReturnModal, setShowReturnModal] = useState<boolean>(false);
  const [selectedOrderDetails, setSelectedOrderDetails] = useState<UniformIssuanceOrderDto | null>(null);

  const [itemForm, setItemForm] = useState<CreateUniformPpeItemRequest>({
    itemCode: '',
    name: '',
    category: 'Camisa',
    standardNorm: '',
    unitCost: 0,
    replacementCycleMonths: 6,
    isMandatoryReturnOnSeparation: true,
    stockQuantity: 0,
    reorderPoint: 0,
    yardLocation: '',
    companyId: selectedCompanyId,
  });

  const [profileForm, setProfileForm] = useState<SaveEmployeeUniformProfileRequest>({
    employeeId: 0,
    employeeNumber: '',
    employeeName: '',
    department: '',
    shirtSize: 'M',
    pantsSize: '32',
    shoeSize: '27.5',
    reflectiveVestSize: 'G',
    jacketSize: 'L',
    remarks: '',
    companyId: selectedCompanyId,
  });

  const [orderForm, setOrderForm] = useState<OrderFormState>({
    employeeId: 0,
    employeeNumber: '',
    employeeName: '',
    issuanceType: 'PeriodicaProgramada',
    deliveryYard: 'Patio Matriz Monterrey',
    deliveredByUserId: '',
    remarks: '',
    items: [],
  });

  const [returnForm, setReturnForm] = useState<ReturnFormState>({
    employeeId: 0,
    employeeNumber: '',
    employeeName: '',
    reason: 'BajaLaboralFiniquito',
    totalItemsExpected: 0,
    totalItemsReturned: 0,
    totalItemsMissingOrDamaged: 0,
    missingItemsCost: 0,
    isPayrollDeductionAuthorized: true,
    inspectorUserId: '',
    securityDisposition: 'DestruccionInsignias',
    remarks: '',
  });

  useEffect(() => {
    setItemForm(prev => ({ ...prev, companyId: selectedCompanyId }));
    setProfileForm(prev => ({ ...prev, companyId: selectedCompanyId }));
  }, [selectedCompanyId]);

  const handleSaveItem = useCallback(async (e: FormEvent) => {
    e.preventDefault();
    try {
      if (editingItem) {
        const updatePayload: UpdateUniformPpeItemRequest = {
          id: editingItem.id,
          name: itemForm.name,
          category: itemForm.category,
          standardNorm: itemForm.standardNorm,
          unitCost: Number(itemForm.unitCost),
          replacementCycleMonths: Number(itemForm.replacementCycleMonths),
          isMandatoryReturnOnSeparation: itemForm.isMandatoryReturnOnSeparation,
          stockQuantity: Number(itemForm.stockQuantity),
          reorderPoint: Number(itemForm.reorderPoint),
          yardLocation: itemForm.yardLocation,
          isActive: true,
        };
        await api.updateUniformPpeItem(editingItem.id, updatePayload, selectedCompanyId);
        showNotification('Prenda / EPP actualizado con éxito', 'success');
      } else {
        await api.createUniformPpeItem({
          ...itemForm,
          companyId: selectedCompanyId,
          unitCost: Number(itemForm.unitCost),
          replacementCycleMonths: Number(itemForm.replacementCycleMonths),
          stockQuantity: Number(itemForm.stockQuantity),
          reorderPoint: Number(itemForm.reorderPoint),
        });
        showNotification('Prenda / EPP registrado en catálogo', 'success');
      }
      setShowItemModal(false);
      setEditingItem(null);
      await loadData();
    } catch (err: any) {
      showNotification(err?.message || 'Error al guardar prenda en catálogo', 'error');
    }
  }, [editingItem, itemForm, selectedCompanyId, loadData, showNotification]);

  const handleSaveProfile = useCallback(async (e: FormEvent) => {
    e.preventDefault();
    try {
      await api.saveEmployeeUniformProfile({
        ...profileForm,
        companyId: selectedCompanyId,
      });
      showNotification('Matriz de tallas guardada exitosamente', 'success');
      setShowProfileModal(false);
      await loadData();
    } catch (err: any) {
      showNotification(err?.message || 'Error al guardar perfil de tallas', 'error');
    }
  }, [profileForm, selectedCompanyId, loadData, showNotification]);

  const handleCreateOrder = useCallback(async (e: FormEvent) => {
    e.preventDefault();
    try {
      if (orderForm.items.length === 0) {
        showNotification('Debe agregar al menos una prenda o EPP a la dotación', 'error');
        return;
      }
      const issuanceTypeMapping: Record<string, number> = {
        'PeriodicaProgramada': 1,
        'IngresoNuevo': 2,
        'ReposicionDesgaste': 3,
        'ReposicionExtraordinariaDano': 4,
        'ReposicionPerdidaExtravio': 5,
      };

      const payload: CreateUniformIssuanceOrderRequest = {
        employeeId: orderForm.employeeId,
        employeeNumber: orderForm.employeeNumber,
        employeeName: orderForm.employeeName,
        issuanceType: issuanceTypeMapping[orderForm.issuanceType] ?? 1,
        deliveryYard: orderForm.deliveryYard,
        deliveredByUserId: orderForm.deliveredByUserId,
        remarks: orderForm.remarks,
        companyId: selectedCompanyId,
        items: orderForm.items.map(it => ({
          uniformPpeItemId: it.uniformPpeItemId,
          size: it.size,
          quantity: Number(it.quantity),
          serialOrLotNumber: it.serialOrLotNumber || null,
        })),
      };
      await api.createUniformIssuanceOrder(payload);
      showNotification('Orden de dotación registrada y deducida de stock en patio', 'success');
      setShowOrderModal(false);
      await loadData();
    } catch (err: any) {
      showNotification(err?.message || 'Error al registrar dotación', 'error');
    }
  }, [orderForm, selectedCompanyId, loadData, showNotification]);

  const handleCreateReturn = useCallback(async (e: FormEvent) => {
    e.preventDefault();
    try {
      const reasonMapping: Record<string, number> = {
        'BajaLaboralFiniquito': 1,
        'RenovacionCiclo': 2,
        'CambioTalla': 3,
        'BajaPorIncapacidad': 4,
      };

      const dispositionMapping: Record<string, number> = {
        'DestruccionInsignias': 1,
        'LavadoYReutilizacion': 2,
        'BajaTotalDesecho': 3,
      };

      const payload: CreateUniformReturnRecordRequest = {
        employeeId: returnForm.employeeId,
        employeeNumber: returnForm.employeeNumber,
        employeeName: returnForm.employeeName,
        reason: reasonMapping[returnForm.reason] ?? 1,
        totalItemsExpected: Number(returnForm.totalItemsExpected),
        totalItemsReturned: Number(returnForm.totalItemsReturned),
        totalItemsMissingOrDamaged: Number(returnForm.totalItemsMissingOrDamaged),
        missingItemsCost: Number(returnForm.missingItemsCost),
        isPayrollDeductionAuthorized: returnForm.isPayrollDeductionAuthorized,
        inspectorUserId: returnForm.inspectorUserId,
        securityDisposition: dispositionMapping[returnForm.securityDisposition] ?? 1,
        remarks: returnForm.remarks,
        companyId: selectedCompanyId,
      };
      await api.createUniformReturnRecord(payload);
      showNotification('Acta de devolución y liquidación patrimonial registrada', 'success');
      setShowReturnModal(false);
      await loadData();
    } catch (err: any) {
      showNotification(err?.message || 'Error al procesar devolución', 'error');
    }
  }, [returnForm, selectedCompanyId, loadData, showNotification]);

  const addItemToOrder = useCallback(() => {
    setOrderForm(prev => ({
      ...prev,
      items: [
        ...prev.items,
        { uniformPpeItemId: items[0]?.id || 0, size: '', quantity: 1, serialOrLotNumber: '' },
      ],
    }));
  }, [items]);

  const removeItemFromOrder = useCallback((index: number) => {
    setOrderForm(prev => ({
      ...prev,
      items: prev.items.filter((_, i) => i !== index),
    }));
  }, []);

  return {
    showItemModal,
    setShowItemModal,
    editingItem,
    setEditingItem,
    showProfileModal,
    setShowProfileModal,
    showOrderModal,
    setShowOrderModal,
    showReturnModal,
    setShowReturnModal,
    selectedOrderDetails,
    setSelectedOrderDetails,
    itemForm,
    setItemForm,
    profileForm,
    setProfileForm,
    orderForm,
    setOrderForm,
    returnForm,
    setReturnForm,
    handleSaveItem,
    handleSaveProfile,
    handleCreateOrder,
    handleCreateReturn,
    addItemToOrder,
    removeItemFromOrder,
  };
}
