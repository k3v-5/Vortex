import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import type {
  ToolEquipmentSummaryKpisDto,
  ToolEquipmentAssignmentDto,
  ToolEquipmentItemDto,
  ToolEquipmentCategoryDto,
  VehicleAccessoryAuditRecordDto,
  StatusNotification,
} from './employeeToolAssignmentTypes';

export function useEmployeeToolAssignmentData(selectedCompanyId: number, searchTerm: string = '') {
  const [loading, setLoading] = useState<boolean>(false);
  const [statusMessage, setStatusMessage] = useState<StatusNotification | null>(null);

  const [kpis, setKpis] = useState<ToolEquipmentSummaryKpisDto>({
    totalCategories: 0,
    totalRegisteredItems: 0,
    totalAvailableItems: 0,
    totalActiveAssignments: 0,
    totalMissingItems: 0,
    totalPendingAudits: 0,
    totalPayrollDeductionsAmount: 0,
  });

  const [assignments, setAssignments] = useState<ToolEquipmentAssignmentDto[]>([]);
  const [items, setItems] = useState<ToolEquipmentItemDto[]>([]);
  const [categories, setCategories] = useState<ToolEquipmentCategoryDto[]>([]);
  const [audits, setAudits] = useState<VehicleAccessoryAuditRecordDto[]>([]);

  const loadAllData = useCallback(async () => {
    if (!selectedCompanyId) return;
    setLoading(true);
    setStatusMessage(null);
    try {
      const [kpisRes, assignRes, itemsRes, catsRes, auditsRes] = await Promise.all([
        api.getToolEquipmentSummaryKpis(selectedCompanyId),
        api.getToolEquipmentAssignments(selectedCompanyId, undefined, undefined, undefined, searchTerm, 1, 50),
        api.getToolEquipmentItems(selectedCompanyId, undefined, undefined, searchTerm, 1, 50),
        api.getToolEquipmentCategories(selectedCompanyId),
        api.getVehicleAccessoryAudits(selectedCompanyId, undefined, undefined, undefined, 1, 50),
      ]);

      setKpis(kpisRes);
      setAssignments(assignRes.items || []);
      setItems(itemsRes.items || []);
      setCategories(catsRes || []);
      setAudits(auditsRes.items || []);
    } catch (err: any) {
      setStatusMessage({ type: 'error', text: `Error al cargar datos: ${err.message || 'Error de conexión'}` });
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId, searchTerm]);

  useEffect(() => {
    loadAllData();
  }, [loadAllData]);

  return {
    loading,
    statusMessage,
    setStatusMessage,
    kpis,
    assignments,
    items,
    categories,
    audits,
    loadAllData,
  };
}
