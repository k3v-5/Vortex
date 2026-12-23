import React from 'react';
import { api } from '../../api/client';
import { TravelExpenseVoucherAuditState } from './useTravelExpenseVoucherAuditState';
import {
  ExpenseVoucherAuditHeaderDto,
  FinalizeExpenseVerificationRequest,
} from '../../types/modular-engine';

export function useTravelExpenseVoucherAuditOperations(
  state: TravelExpenseVoucherAuditState,
  actorId: number,
  actorName: string
) {
  const loadAttachments = async (headerId: number) => {
    try {
      const attRes = await api.travelExpenseAudit.getAttachments(headerId);
      if (attRes) state.setSelectedHeaderAttachments(attRes);
    } catch (err: any) {
      state.setSelectedHeaderAttachments([]);
      state.setErrorMessage(err?.message || 'Error al cargar comprobantes digitales.');
    }
  };

  const loadData = async () => {
    state.setIsLoading(true);
    state.setErrorMessage(null);
    try {
      const [kpiRes, headerRes, batchRes, extraRes] = await Promise.all([
        api.travelExpenseAudit.getKpis(),
        api.travelExpenseAudit.getHeaders(),
        api.travelExpenseAudit.getBatches(),
        api.travelExpenseAudit.getExtraordinary(),
      ]);

      if (kpiRes) state.setKpis(kpiRes);
      if (headerRes && headerRes.length > 0) {
        state.setHeaders(headerRes);
        state.setSelectedHeader(headerRes[0]);
        loadAttachments(headerRes[0].id);
      } else {
        state.setHeaders([]);
        state.setSelectedHeader(null);
      }

      if (batchRes) state.setBatches(batchRes);
      if (extraRes) state.setExtraordinaryExpenses(extraRes);
    } catch (err: any) {
      state.setErrorMessage(err?.message || 'Error al conectar con la API de auditoría de viáticos.');
      state.setHeaders([]);
      state.setSelectedHeader(null);
    } finally {
      state.setIsLoading(false);
    }
  };

  const handleCreateVoucher = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const created = await api.travelExpenseAudit.createExpenseVoucher(state.newVoucherForm);
      if (created) {
        state.setHeaders([created, ...state.headers]);
        state.setSelectedHeader(created);
      }
      state.setIsNewVoucherModalOpen(false);
      await loadData();
    } catch (err: any) {
      state.setErrorMessage(err?.message || 'Error al registrar solicitud de viático.');
    }
  };

  const handleAuthorizeVoucher = async (header: ExpenseVoucherAuditHeaderDto) => {
    try {
      await api.travelExpenseAudit.authorizeExpenseVoucher(
        header.id,
        actorId,
        actorName,
        header.requestedAmount
      );
      await loadData();
    } catch (err: any) {
      state.setErrorMessage(err?.message || 'Error al autorizar solicitud de viático.');
    }
  };

  const handleAddDetail = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!state.selectedHeader) return;
    try {
      const created = await api.travelExpenseAudit.addDetail({
        ...state.newDetailForm,
        expenseHeaderId: state.selectedHeader.id,
      });
      if (created) {
        state.setDetails([...state.details, created]);
      }
      state.setIsAddDetailModalOpen(false);
      await loadData();
    } catch (err: any) {
      state.setErrorMessage(err?.message || 'Error al agregar comprobante de gasto.');
    }
  };

  const handleAuditDetailSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!state.selectedDetailForAudit) return;
    try {
      await api.travelExpenseAudit.auditDetail(state.selectedDetailForAudit.id, state.auditDetailForm);
      state.setIsAuditDetailModalOpen(false);
      await loadData();
    } catch (err: any) {
      state.setErrorMessage(err?.message || 'Error al auditar comprobante fiscal.');
    }
  };

  const handleUploadAttachment = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!state.selectedHeader) return;
    try {
      await api.travelExpenseAudit.uploadAttachment({
        ...state.attachmentForm,
        expenseHeaderId: state.selectedHeader.id,
        fileSizeBytes: state.attachmentForm.base64Content
          ? Math.ceil((state.attachmentForm.base64Content.length * 3) / 4)
          : 0,
      });
      state.setIsUploadAttachmentModalOpen(false);
      await loadAttachments(state.selectedHeader.id);
    } catch (err: any) {
      state.setErrorMessage(err?.message || 'Error al cargar comprobante digital.');
    }
  };

  const handleFinalizeVerification = async (header: ExpenseVoucherAuditHeaderDto) => {
    try {
      const payload: FinalizeExpenseVerificationRequest = {
        expenseHeaderId: header.id,
        closedBy: actorName || 'AUDITORIA_CONTABLE',
        finalNotes: '',
      };
      await api.travelExpenseAudit.finalizeVerification(payload);
      await loadData();
    } catch (err: any) {
      state.setErrorMessage(err?.message || 'Error al finiquitar comprobación de viáticos.');
    }
  };

  const handleConsolidateBatch = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.travelExpenseAudit.consolidateBatches(state.consolidationForm);
      state.setIsConsolidateModalOpen(false);
      await loadData();
    } catch (err: any) {
      state.setErrorMessage(err?.message || 'Error al consolidar lote de viáticos.');
    }
  };

  const handleCreateExtraordinary = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.travelExpenseAudit.createExtraordinary(state.extraordinaryForm);
      state.setIsExtraordinaryModalOpen(false);
      await loadData();
    } catch (err: any) {
      state.setErrorMessage(err?.message || 'Error al solicitar autorización extraordinaria.');
    }
  };

  const handleAuthorizeExtraordinarySubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!state.selectedExtraordinaryForAuth) return;
    try {
      await api.travelExpenseAudit.authorizeExtraordinary(
        state.selectedExtraordinaryForAuth.id,
        state.authExtraForm
      );
      state.setIsAuthorizeExtraModalOpen(false);
      await loadData();
    } catch (err: any) {
      state.setErrorMessage(err?.message || 'Error al resolver solicitud extraordinaria.');
    }
  };

  return {
    loadData,
    loadAttachments,
    handleCreateVoucher,
    handleAuthorizeVoucher,
    handleAddDetail,
    handleAuditDetailSubmit,
    handleUploadAttachment,
    handleFinalizeVerification,
    handleConsolidateBatch,
    handleCreateExtraordinary,
    handleAuthorizeExtraordinarySubmit,
  };
}
