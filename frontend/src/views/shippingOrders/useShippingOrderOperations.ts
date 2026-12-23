import React from 'react';
import { api } from '../../api/client';
import { vortexConfirm } from '../../components/vortex';
import { CreateShippingOrderRequest } from '../../types/modular-engine';
import { ShippingOrderState } from './useShippingOrderState';

export function useShippingOrderOperations(state: ShippingOrderState) {
  const {
    searchTerm,
    statusFilter,
    selectedOrder,
    setSelectedOrder,
    setKpis,
    setOrders,
    setPendingOrders,
    setLoading,
    setError,
    setSuccessMsg,
    setShowCreateModal,
    setShowAssignModal,
    setShowItemModal,
    setShowMachineryModal,
    setShowDocumentModal,
    setShowEdiModal,
    newOrderForm,
    cargoItemForm,
    assignForm,
    machineryForm,
    uploadDocForm,
    setUploadDocForm,
    ediForm,
  } = state;

  const loadData = async () => {
    setLoading(true);
    setError(null);
    try {
      const [kpiRes, ordersRes, pendingRes] = await Promise.all([
        api.shippingOrders.getKpis(),
        api.shippingOrders.getPaged(1, 20, searchTerm, statusFilter),
        api.shippingOrders.getPendingAssignment(),
      ]);

      setKpis(kpiRes);
      setOrders(ordersRes.items || []);
      setPendingOrders(pendingRes || []);

      if (ordersRes.items && ordersRes.items.length > 0 && !selectedOrder) {
        loadOrderDetail(ordersRes.items[0].id);
      }
    } catch (err: any) {
      setError(err?.message || 'Error al conectar con el servicio de Pedidos de Carga.');
    } finally {
      setLoading(false);
    }
  };

  const loadOrderDetail = async (id: number) => {
    try {
      const detail = await api.shippingOrders.getById(id);
      setSelectedOrder(detail);
    } catch (err: any) {
      setError(err?.message || 'Error al cargar detalle del pedido.');
    }
  };

  const handleCreateOrder = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    try {
      const payload: CreateShippingOrderRequest = {
        ...newOrderForm,
        initialCargoItems: [cargoItemForm],
      };

      const created = await api.shippingOrders.create(payload);
      setSuccessMsg(`Pedido de Carga ${created.folio} generado con éxito.`);
      setShowCreateModal(false);
      await loadData();
      setSelectedOrder(created);
    } catch (err: any) {
      setError(err?.message || 'Error al generar el pedido.');
    } finally {
      setLoading(false);
    }
  };

  const handleAssignVehicle = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedOrder) return;
    setLoading(true);
    setError(null);
    try {
      const updated = await api.shippingOrders.assignVehicle(selectedOrder.id, assignForm);
      setSuccessMsg(`Equipo vehicular asignado y sellado para el pedido ${updated.folio}.`);
      setShowAssignModal(false);
      setSelectedOrder(updated);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Fallo de validación de asignación vehicular.');
    } finally {
      setLoading(false);
    }
  };

  const handleReleaseAssignment = async () => {
    if (!selectedOrder) return;
    if (!(await vortexConfirm(`¿Desea liberar la asignación vehicular del pedido ${selectedOrder.folio}?`))) return;
    setLoading(true);
    try {
      const updated = await api.shippingOrders.releaseAssignment(selectedOrder.id);
      setSuccessMsg(`Asignación liberada. El pedido regresa a estatus Pendiente.`);
      setSelectedOrder(updated);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al liberar asignación.');
    } finally {
      setLoading(false);
    }
  };

  const handleAddCargoItem = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedOrder) return;
    setLoading(true);
    try {
      const updated = await api.shippingOrders.addCargoItem(selectedOrder.id, cargoItemForm);
      setSuccessMsg('Partida de mercancía agregada al pedido.');
      setShowItemModal(false);
      setSelectedOrder(updated);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al agregar partida.');
    } finally {
      setLoading(false);
    }
  };

  const handleRemoveCargoItem = async (itemId: number) => {
    if (!selectedOrder) return;
    setLoading(true);
    try {
      const updated = await api.shippingOrders.removeCargoItem(selectedOrder.id, itemId);
      setSuccessMsg('Partida removida.');
      setSelectedOrder(updated);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al remover partida.');
    } finally {
      setLoading(false);
    }
  };

  const handleUpsertMachinery = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedOrder) return;
    setLoading(true);
    try {
      const updated = await api.shippingOrders.upsertMachinery(selectedOrder.id, machineryForm);
      setSuccessMsg('Ficha técnica de maquinaria pesada registrada.');
      setShowMachineryModal(false);
      setSelectedOrder(updated);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar maquinaria.');
    } finally {
      setLoading(false);
    }
  };

  const handleUploadDocument = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedOrder) return;
    setLoading(true);
    try {
      if (!uploadDocForm.fileContentBase64) {
        setError('Seleccione el archivo que desea adjuntar.');
        return;
      }
      await api.shippingOrders.uploadDocument(selectedOrder.id, {
        documentCategory: uploadDocForm.category,
        originalFileName: uploadDocForm.fileName,
        fileContentBase64: uploadDocForm.fileContentBase64,
        contentType: uploadDocForm.contentType,
        description: uploadDocForm.description,
      });

      setSuccessMsg(`Documento ${uploadDocForm.fileName} adjuntado con firma digital Control.`);
      setShowDocumentModal(false);
      setUploadDocForm({ ...uploadDocForm, fileName: '', description: '', fileContentBase64: '', contentType: '' });
      await loadOrderDetail(selectedOrder.id);
    } catch (err: any) {
      setError(err?.message || 'Error al adjuntar archivo.');
    } finally {
      setLoading(false);
    }
  };

  const handleIngestEdi = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      const tenderOrder = await api.shippingOrders.ingestEdi204(ediForm);
      setSuccessMsg(`Tender EDI 204 procesado exitosamente. Generado Pedido ${tenderOrder.folio}.`);
      setShowEdiModal(false);
      setSelectedOrder(tenderOrder);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al procesar tender EDI 204.');
    } finally {
      setLoading(false);
    }
  };

  const handleEdi990 = async (code: 'A' | 'D') => {
    if (!selectedOrder) return;
    setLoading(true);
    try {
      const updated = await api.shippingOrders.respondEdi990(selectedOrder.id, {
        acknowledgementCode: code,
        reasonNotes: code === 'A' ? 'Aceptado por capacidad de equipo disponible' : 'Declinado por falta de tractores Seguridad',
      });
      setSuccessMsg(`Respuesta EDI 990 (${code === 'A' ? 'Aceptado' : 'Rechazado'}) transmitida al cliente.`);
      setSelectedOrder(updated);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al responder EDI 990.');
    } finally {
      setLoading(false);
    }
  };

  return {
    loadData,
    loadOrderDetail,
    handleCreateOrder,
    handleAssignVehicle,
    handleReleaseAssignment,
    handleAddCargoItem,
    handleRemoveCargoItem,
    handleUpsertMachinery,
    handleUploadDocument,
    handleIngestEdi,
    handleEdi990,
  };
}
